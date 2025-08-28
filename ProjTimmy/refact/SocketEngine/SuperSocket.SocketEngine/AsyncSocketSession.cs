using System;
using System.Net.Sockets;
using SuperSocket.Common;
using SuperSocket.SocketBase;
using SuperSocket.SocketBase.Logging;
using SuperSocket.SocketEngine.AsyncSocket;

namespace SuperSocket.SocketEngine;

internal class AsyncSocketSession : SocketSession, IAsyncSocketSession, IAsyncSocketSessionBase, ILoggerProvider
{
	private bool m_IsReset;

	private SocketAsyncEventArgs m_SocketEventArgSend;

	ILog ILoggerProvider.Logger => base.AppSession.Logger;

	public SocketAsyncEventArgsProxy SocketAsyncProxy { get; private set; }

	public override int OrigReceiveOffset => SocketAsyncProxy.OrigOffset;

	public AsyncSocketSession(Socket client, SocketAsyncEventArgsProxy socketAsyncProxy)
		: this(client, socketAsyncProxy, isReset: false)
	{
	}

	public AsyncSocketSession(Socket client, SocketAsyncEventArgsProxy socketAsyncProxy, bool isReset)
		: base(client)
	{
		SocketAsyncProxy = socketAsyncProxy;
		m_IsReset = isReset;
	}

	public override void Start()
	{
		SocketAsyncProxy.Initialize(this);
		if (!base.SyncSend)
		{
			m_SocketEventArgSend = new SocketAsyncEventArgs();
			m_SocketEventArgSend.Completed += OnSendingCompleted;
		}
		StartReceive(SocketAsyncProxy.SocketEventArgs);
		if (!m_IsReset)
		{
			StartSession();
		}
	}

	private bool ProcessCompleted(SocketAsyncEventArgs e)
	{
		if (e.SocketError == SocketError.Success)
		{
			if (e.BytesTransferred > 0)
			{
				return true;
			}
		}
		else
		{
			LogError((int)e.SocketError);
		}
		return false;
	}

	private void OnSendingCompleted(object sender, SocketAsyncEventArgs e)
	{
		SendingQueue queue = e.UserToken as SendingQueue;
		if (!ProcessCompleted(e))
		{
			ClearPrevSendState(e);
			OnSendError(queue, CloseReason.SocketError);
		}
		else
		{
			ClearPrevSendState(e);
			base.OnSendingCompleted(queue);
		}
	}

	private void ClearPrevSendState(SocketAsyncEventArgs e)
	{
		e.UserToken = null;
		if (e.Buffer != null)
		{
			e.SetBuffer(null, 0, 0);
		}
		else if (e.BufferList != null)
		{
			e.BufferList = null;
		}
	}

	private void StartReceive(SocketAsyncEventArgs e)
	{
		StartReceive(e, 0);
	}

	private void StartReceive(SocketAsyncEventArgs e, int offsetDelta)
	{
		bool flag = false;
		try
		{
			if (offsetDelta < 0 || offsetDelta >= base.Config.ReceiveBufferSize)
			{
				throw new ArgumentException($"Illigal offsetDelta: {offsetDelta}", "offsetDelta");
			}
			int num = SocketAsyncProxy.OrigOffset + offsetDelta;
			if (e.Offset != num)
			{
				e.SetBuffer(num, base.Config.ReceiveBufferSize - offsetDelta);
			}
			if (base.IsInClosingOrClosed)
			{
				return;
			}
			OnReceiveStarted();
			flag = base.Client.ReceiveAsync(e);
		}
		catch (Exception exception)
		{
			LogError(exception);
			OnReceiveError(CloseReason.SocketError);
			return;
		}
		if (!flag)
		{
			ProcessReceive(e);
		}
	}

	protected override void SendSync(SendingQueue queue)
	{
		try
		{
			for (int i = 0; i < queue.Count; i++)
			{
				ArraySegment<byte> arraySegment = queue[i];
				Socket client = base.Client;
				if (client == null)
				{
					return;
				}
				client.Send(arraySegment.Array, arraySegment.Offset, arraySegment.Count, SocketFlags.None);
			}
			OnSendingCompleted(queue);
		}
		catch (Exception exception)
		{
			LogError(exception);
			OnSendError(queue, CloseReason.SocketError);
		}
	}

	protected override void SendAsync(SendingQueue queue)
	{
		try
		{
			m_SocketEventArgSend.UserToken = queue;
			if (queue.Count > 1)
			{
				m_SocketEventArgSend.BufferList = queue;
			}
			else
			{
				ArraySegment<byte> arraySegment = queue[0];
				m_SocketEventArgSend.SetBuffer(arraySegment.Array, arraySegment.Offset, arraySegment.Count);
			}
			Socket client = base.Client;
			if (client == null)
			{
				OnSendError(queue, CloseReason.SocketError);
			}
			else if (!client.SendAsync(m_SocketEventArgSend))
			{
				OnSendingCompleted(client, m_SocketEventArgSend);
			}
		}
		catch (Exception exception)
		{
			LogError(exception);
			ClearPrevSendState(m_SocketEventArgSend);
			OnSendError(queue, CloseReason.SocketError);
		}
	}

	public void ProcessReceive(SocketAsyncEventArgs e)
	{
		if (!ProcessCompleted(e))
		{
			OnReceiveError(CloseReason.ClientClosing);
			return;
		}
		OnReceiveEnded();
		int offsetDelta;
		try
		{
			offsetDelta = base.AppSession.ProcessRequest(e.Buffer, e.Offset, e.BytesTransferred, toBeCopied: true);
		}
		catch (Exception exception)
		{
			LogError("Protocol error", exception);
			Close(CloseReason.ProtocolError);
			return;
		}
		StartReceive(e, offsetDelta);
	}

	public override void ApplySecureProtocol()
	{
	}
}
