using System;
using System.IO;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Authentication;
using SuperSocket.Common;
using SuperSocket.SocketBase;
using SuperSocket.SocketBase.Logging;
using SuperSocket.SocketEngine.AsyncSocket;

namespace SuperSocket.SocketEngine;

internal class AsyncStreamSocketSession : SocketSession, IAsyncSocketSessionBase, ILoggerProvider
{
	private byte[] m_ReadBuffer;

	private int m_Offset;

	private int m_Length;

	private bool m_IsReset;

	private Stream m_Stream;

	public SocketAsyncEventArgsProxy SocketAsyncProxy { get; private set; }

	ILog ILoggerProvider.Logger => base.AppSession.Logger;

	public override int OrigReceiveOffset => SocketAsyncProxy.OrigOffset;

	public AsyncStreamSocketSession(Socket client, SslProtocols security, SocketAsyncEventArgsProxy socketAsyncProxy)
		: this(client, security, socketAsyncProxy, isReset: false)
	{
	}

	public AsyncStreamSocketSession(Socket client, SslProtocols security, SocketAsyncEventArgsProxy socketAsyncProxy, bool isReset)
		: base(client)
	{
		base.SecureProtocol = security;
		SocketAsyncProxy = socketAsyncProxy;
		SocketAsyncEventArgs socketEventArgs = socketAsyncProxy.SocketEventArgs;
		m_ReadBuffer = socketEventArgs.Buffer;
		m_Offset = socketEventArgs.Offset;
		m_Length = socketEventArgs.Count;
		m_IsReset = isReset;
	}

	public override void Start()
	{
		if (base.IsClosed)
		{
			return;
		}
		try
		{
			IAsyncResult asyncResult = BeginInitStream(OnBeginInitStreamOnSessionStarted);
			if (asyncResult == null)
			{
				OnSessionStarting();
			}
		}
		catch (Exception exception)
		{
			LogError(exception);
			Close(CloseReason.SocketError);
		}
	}

	private void OnSessionStarting()
	{
		try
		{
			OnReceiveStarted();
			m_Stream.BeginRead(m_ReadBuffer, m_Offset, m_Length, OnStreamEndRead, m_Stream);
		}
		catch (Exception exception)
		{
			LogError(exception);
			OnReceiveError(CloseReason.SocketError);
			return;
		}
		if (!m_IsReset)
		{
			StartSession();
		}
	}

	private void OnStreamEndRead(IAsyncResult result)
	{
		Stream stream = result.AsyncState as Stream;
		int num = 0;
		try
		{
			num = stream.EndRead(result);
		}
		catch (Exception exception)
		{
			LogError(exception);
			OnReceiveError(CloseReason.SocketError);
			return;
		}
		if (num <= 0)
		{
			OnReceiveError(CloseReason.ClientClosing);
			return;
		}
		OnReceiveEnded();
		int num2;
		try
		{
			num2 = base.AppSession.ProcessRequest(m_ReadBuffer, m_Offset, num, toBeCopied: true);
		}
		catch (Exception exception2)
		{
			LogError("protocol error", exception2);
			Close(CloseReason.ProtocolError);
			return;
		}
		try
		{
			if (num2 < 0 || num2 >= base.Config.ReceiveBufferSize)
			{
				throw new ArgumentException($"Illigal offsetDelta: {num2}", "offsetDelta");
			}
			m_Offset = SocketAsyncProxy.OrigOffset + num2;
			m_Length = base.Config.ReceiveBufferSize - num2;
			OnReceiveStarted();
			m_Stream.BeginRead(m_ReadBuffer, m_Offset, m_Length, OnStreamEndRead, m_Stream);
		}
		catch (Exception exception3)
		{
			LogError(exception3);
			OnReceiveError(CloseReason.SocketError);
		}
	}

	private IAsyncResult BeginInitStream(AsyncCallback asyncCallback)
	{
		IAsyncResult result = null;
		switch (base.SecureProtocol)
		{
		case SslProtocols.Ssl3:
		case SslProtocols.Tls:
		case SslProtocols.Default:
		{
			SslStream sslStream2 = new SslStream(new NetworkStream(base.Client), leaveInnerStreamOpen: false);
			result = sslStream2.BeginAuthenticateAsServer(base.AppSession.AppServer.Certificate, clientCertificateRequired: false, SslProtocols.Default, checkCertificateRevocation: false, asyncCallback, sslStream2);
			break;
		}
		case SslProtocols.Ssl2:
		{
			SslStream sslStream = new SslStream(new NetworkStream(base.Client), leaveInnerStreamOpen: false);
			result = sslStream.BeginAuthenticateAsServer(base.AppSession.AppServer.Certificate, clientCertificateRequired: false, SslProtocols.Ssl2, checkCertificateRevocation: false, asyncCallback, sslStream);
			break;
		}
		default:
			m_Stream = new NetworkStream(base.Client);
			break;
		}
		return result;
	}

	private void OnBeginInitStreamOnSessionStarted(IAsyncResult result)
	{
		OnBeginInitStream(result);
		if (m_Stream != null)
		{
			OnSessionStarting();
		}
	}

	private void OnBeginInitStream(IAsyncResult result)
	{
		SslStream sslStream = result.AsyncState as SslStream;
		try
		{
			sslStream.EndAuthenticateAsServer(result);
		}
		catch (IOException)
		{
			Close(CloseReason.SocketError);
			return;
		}
		catch (Exception exception)
		{
			LogError(exception);
			Close(CloseReason.SocketError);
			return;
		}
		m_Stream = sslStream;
	}

	protected override void SendSync(SendingQueue queue)
	{
		try
		{
			for (int i = 0; i < queue.Count; i++)
			{
				ArraySegment<byte> arraySegment = queue[i];
				m_Stream.Write(arraySegment.Array, arraySegment.Offset, arraySegment.Count);
			}
			OnSendingCompleted(queue);
		}
		catch (Exception exception)
		{
			LogError(exception);
			OnSendError(queue, CloseReason.SocketError);
		}
	}

	protected override void OnSendingCompleted(SendingQueue queue)
	{
		try
		{
			m_Stream.Flush();
		}
		catch (Exception exception)
		{
			LogError(exception);
			OnSendError(queue, CloseReason.SocketError);
			return;
		}
		base.OnSendingCompleted(queue);
	}

	protected override void SendAsync(SendingQueue queue)
	{
		try
		{
			ArraySegment<byte> arraySegment = queue[queue.Position];
			m_Stream.BeginWrite(arraySegment.Array, arraySegment.Offset, arraySegment.Count, OnEndWrite, queue);
		}
		catch (Exception exception)
		{
			LogError(exception);
			OnSendError(queue, CloseReason.SocketError);
		}
	}

	private void OnEndWrite(IAsyncResult result)
	{
		SendingQueue sendingQueue = result.AsyncState as SendingQueue;
		try
		{
			m_Stream.EndWrite(result);
		}
		catch (Exception exception)
		{
			LogError(exception);
			OnSendError(sendingQueue, CloseReason.SocketError);
			return;
		}
		int num = sendingQueue.Position + 1;
		if (num < sendingQueue.Count)
		{
			sendingQueue.Position = num;
			SendAsync(sendingQueue);
		}
		else
		{
			OnSendingCompleted(sendingQueue);
		}
	}

	public override void ApplySecureProtocol()
	{
		BeginInitStream(OnBeginInitStream)?.AsyncWaitHandle.WaitOne();
	}
}
