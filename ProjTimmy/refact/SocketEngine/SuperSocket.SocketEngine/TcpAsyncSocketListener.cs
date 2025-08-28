using System;
using System.Net.Sockets;
using SuperSocket.SocketBase;
using SuperSocket.SocketBase.Config;

namespace SuperSocket.SocketEngine;

internal class TcpAsyncSocketListener : SocketListenerBase
{
	private int m_ListenBackLog;

	private Socket m_ListenSocket;

	public TcpAsyncSocketListener(ListenerInfo info)
		: base(info)
	{
		m_ListenBackLog = info.BackLog;
	}

	public override bool Start(IServerConfig config)
	{
		m_ListenSocket = new Socket(base.Info.EndPoint.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
		try
		{
			m_ListenSocket.Bind(base.Info.EndPoint);
			m_ListenSocket.Listen(m_ListenBackLog);
			m_ListenSocket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.KeepAlive, optionValue: true);
			m_ListenSocket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.DontLinger, optionValue: true);
			SocketAsyncEventArgs socketAsyncEventArgs = new SocketAsyncEventArgs();
			socketAsyncEventArgs.Completed += acceptEventArg_Completed;
			if (!m_ListenSocket.AcceptAsync(socketAsyncEventArgs))
			{
				ProcessAccept(socketAsyncEventArgs);
			}
			return true;
		}
		catch (Exception e)
		{
			OnError(e);
			return false;
		}
	}

	private void acceptEventArg_Completed(object sender, SocketAsyncEventArgs e)
	{
		ProcessAccept(e);
	}

	private void ProcessAccept(SocketAsyncEventArgs e)
	{
		Socket socket = null;
		if (e.SocketError != 0)
		{
			int socketError = (int)e.SocketError;
			if (socketError == 995 || socketError == 10004 || socketError == 10038)
			{
				return;
			}
			OnError(new SocketException(socketError));
		}
		else
		{
			socket = e.AcceptSocket;
		}
		e.AcceptSocket = null;
		bool flag = false;
		try
		{
			flag = m_ListenSocket.AcceptAsync(e);
		}
		catch (ObjectDisposedException)
		{
			flag = true;
		}
		catch (NullReferenceException)
		{
			flag = true;
		}
		catch (Exception e2)
		{
			OnError(e2);
			flag = true;
		}
		if (socket != null)
		{
			OnNewClientAccepted(socket, null);
		}
		if (!flag)
		{
			ProcessAccept(e);
		}
	}

	public override void Stop()
	{
		if (m_ListenSocket == null)
		{
			return;
		}
		lock (this)
		{
			if (m_ListenSocket == null)
			{
				return;
			}
			try
			{
				m_ListenSocket.Close();
			}
			finally
			{
				m_ListenSocket = null;
			}
		}
		OnStopped();
	}
}
