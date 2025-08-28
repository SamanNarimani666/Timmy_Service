using System;
using System.Net;
using System.Net.Sockets;
using SuperSocket.Common;
using SuperSocket.SocketBase;
using SuperSocket.SocketBase.Logging;

namespace SuperSocket.SocketEngine;

internal class UdpSocketSession : SocketSession
{
	private Socket m_ServerSocket;

	public override IPEndPoint LocalEndPoint => (IPEndPoint)m_ServerSocket.LocalEndPoint;

	public override int OrigReceiveOffset => 0;

	public UdpSocketSession(Socket serverSocket, IPEndPoint remoteEndPoint)
		: base(remoteEndPoint.ToString())
	{
		m_ServerSocket = serverSocket;
		RemoteEndPoint = remoteEndPoint;
	}

	public UdpSocketSession(Socket serverSocket, IPEndPoint remoteEndPoint, string sessionID)
		: base(sessionID)
	{
		m_ServerSocket = serverSocket;
		RemoteEndPoint = remoteEndPoint;
	}

	internal void UpdateRemoteEndPoint(IPEndPoint remoteEndPoint)
	{
		RemoteEndPoint = remoteEndPoint;
	}

	public override void Start()
	{
		StartSession();
	}

	protected override void SendAsync(SendingQueue queue)
	{
		SocketAsyncEventArgs socketAsyncEventArgs = new SocketAsyncEventArgs();
		socketAsyncEventArgs.Completed += SendingCompleted;
		socketAsyncEventArgs.RemoteEndPoint = RemoteEndPoint;
		socketAsyncEventArgs.UserToken = queue;
		ArraySegment<byte> arraySegment = queue[queue.Position];
		socketAsyncEventArgs.SetBuffer(arraySegment.Array, arraySegment.Offset, arraySegment.Count);
		m_ServerSocket.SendToAsync(socketAsyncEventArgs);
	}

	private void SendingCompleted(object sender, SocketAsyncEventArgs e)
	{
		SendingQueue sendingQueue = e.UserToken as SendingQueue;
		if (e.SocketError != 0)
		{
			ILog logger = base.AppSession.Logger;
			if (logger.IsErrorEnabled)
			{
				logger.Error(new SocketException((int)e.SocketError));
			}
			e.UserToken = null;
			OnSendError(sendingQueue, CloseReason.SocketError);
		}
		else
		{
			int num = sendingQueue.Position + 1;
			if (num >= sendingQueue.Count)
			{
				e.UserToken = null;
				OnSendingCompleted(sendingQueue);
			}
			else
			{
				sendingQueue.Position = num;
				SendAsync(sendingQueue);
			}
		}
	}

	protected override void SendSync(SendingQueue queue)
	{
		for (int i = 0; i < queue.Count; i++)
		{
			ArraySegment<byte> arraySegment = queue[i];
			m_ServerSocket.SendTo(arraySegment.Array, arraySegment.Offset, arraySegment.Count, SocketFlags.None, RemoteEndPoint);
		}
		OnSendingCompleted(queue);
	}

	public override void ApplySecureProtocol()
	{
		throw new NotSupportedException();
	}

	public override void Close(CloseReason reason)
	{
		if (!base.IsClosed)
		{
			OnClosed(reason);
		}
	}
}
