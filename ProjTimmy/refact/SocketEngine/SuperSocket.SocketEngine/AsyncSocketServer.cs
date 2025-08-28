using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Security.Authentication;
using SuperSocket.Common;
using SuperSocket.SocketBase;
using SuperSocket.SocketEngine.AsyncSocket;

namespace SuperSocket.SocketEngine;

internal class AsyncSocketServer : TcpSocketServerBase
{
	private BufferManager m_BufferManager;

	private ConcurrentStack<SocketAsyncEventArgsProxy> m_ReadWritePool;

	public AsyncSocketServer(IAppServer appServer, ListenerInfo[] listeners)
		: base(appServer, listeners)
	{
	}

	public override bool Start()
	{
		try
		{
			int num = base.AppServer.Config.ReceiveBufferSize;
			if (num <= 0)
			{
				num = 4096;
			}
			m_BufferManager = new BufferManager(num * base.AppServer.Config.MaxConnectionNumber, num);
			try
			{
				m_BufferManager.InitBuffer();
			}
			catch (Exception exception)
			{
				base.AppServer.Logger.Error("Failed to allocate buffer for async socket communication, may because there is no enough memory, please decrease maxConnectionNumber in configuration!", exception);
				return false;
			}
			List<SocketAsyncEventArgsProxy> list = new List<SocketAsyncEventArgsProxy>(base.AppServer.Config.MaxConnectionNumber);
			for (int i = 0; i < base.AppServer.Config.MaxConnectionNumber; i++)
			{
				SocketAsyncEventArgs socketAsyncEventArgs = new SocketAsyncEventArgs();
				m_BufferManager.SetBuffer(socketAsyncEventArgs);
				list.Add(new SocketAsyncEventArgsProxy(socketAsyncEventArgs));
			}
			m_ReadWritePool = new ConcurrentStack<SocketAsyncEventArgsProxy>(list);
			if (!base.Start())
			{
				return false;
			}
			base.IsRunning = true;
			return true;
		}
		catch (Exception message)
		{
			base.AppServer.Logger.Error(message);
			return false;
		}
	}

	protected override void OnNewClientAccepted(ISocketListener listener, Socket client, object state)
	{
		if (base.IsStopped)
		{
			return;
		}
		if (!m_ReadWritePool.TryPop(out var result))
		{
			((ILoggerProvider)base.AppServer).AsyncRun((Action)client.SafeClose);
			if (base.AppServer.Logger.IsErrorEnabled)
			{
				base.AppServer.Logger.ErrorFormat("Max connection number {0} was reached!", base.AppServer.Config.MaxConnectionNumber);
			}
			return;
		}
		SslProtocols security = listener.Info.Security;
		ISocketSession session;
		if (security == SslProtocols.None)
		{
			session = RegisterSession(client, new AsyncSocketSession(client, result));
		}
		else
		{
			session = RegisterSession(client, new AsyncStreamSocketSession(client, security, result));
		}
		if (session == null)
		{
			result.Reset();
			m_ReadWritePool.Push(result);
			((ILoggerProvider)base.AppServer).AsyncRun((Action)client.SafeClose);
			return;
		}
		ISocketSession socketSession = session;
		socketSession.Closed = (Action<ISocketSession, CloseReason>)Delegate.Combine(socketSession.Closed, new Action<ISocketSession, CloseReason>(SessionClosed));
		base.AppServer.AsyncRun(delegate
		{
			session.Start();
		});
	}

	public override void ResetSessionSecurity(IAppSession session, SslProtocols security)
	{
		SocketAsyncEventArgsProxy socketAsyncProxy = ((IAsyncSocketSessionBase)session.SocketSession).SocketAsyncProxy;
		ISocketSession socketSession = ((security != 0) ? ((ISocketSession)new AsyncStreamSocketSession(session.SocketSession.Client, security, socketAsyncProxy, isReset: true)) : ((ISocketSession)new AsyncSocketSession(session.SocketSession.Client, socketAsyncProxy, isReset: true)));
		socketSession.Initialize(session);
		socketSession.Start();
	}

	private void SessionClosed(ISocketSession session, CloseReason reason)
	{
		if (session is IAsyncSocketSessionBase asyncSocketSessionBase && m_ReadWritePool != null)
		{
			SocketAsyncEventArgsProxy socketAsyncProxy = asyncSocketSessionBase.SocketAsyncProxy;
			socketAsyncProxy.Reset();
			if (socketAsyncProxy.OrigOffset != socketAsyncProxy.SocketEventArgs.Offset)
			{
				socketAsyncProxy.SocketEventArgs.SetBuffer(socketAsyncProxy.OrigOffset, base.AppServer.Config.ReceiveBufferSize);
			}
			if (m_ReadWritePool != null)
			{
				m_ReadWritePool.Push(socketAsyncProxy);
			}
		}
	}

	public override void Stop()
	{
		if (base.IsStopped)
		{
			return;
		}
		lock (SyncRoot)
		{
			if (!base.IsStopped)
			{
				base.Stop();
				m_ReadWritePool = null;
				m_BufferManager = null;
				base.IsRunning = false;
			}
		}
	}
}
