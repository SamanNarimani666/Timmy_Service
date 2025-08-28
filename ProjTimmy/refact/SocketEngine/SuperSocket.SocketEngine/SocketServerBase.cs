using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Security.Authentication;
using SuperSocket.Common;
using SuperSocket.SocketBase;
using SuperSocket.SocketBase.Config;
using SuperSocket.SocketBase.Logging;

namespace SuperSocket.SocketEngine;

internal abstract class SocketServerBase : ISocketServer, IDisposable
{
	protected object SyncRoot = new object();

	public IAppServer AppServer { get; private set; }

	public bool IsRunning { get; protected set; }

	protected ListenerInfo[] ListenerInfos { get; private set; }

	protected List<ISocketListener> Listeners { get; private set; }

	protected bool IsStopped { get; set; }

	internal ISmartPool<SendingQueue> SendingQueuePool { get; private set; }

	IPoolInfo ISocketServer.SendingQueuePool => SendingQueuePool;

	public SocketServerBase(IAppServer appServer, ListenerInfo[] listeners)
	{
		AppServer = appServer;
		IsRunning = false;
		ListenerInfos = listeners;
		Listeners = new List<ISocketListener>(listeners.Length);
	}

	public abstract void ResetSessionSecurity(IAppSession session, SslProtocols security);

	public virtual bool Start()
	{
		IsStopped = false;
		ILog logger = AppServer.Logger;
		IServerConfig config = AppServer.Config;
		SmartPool<SendingQueue> smartPool = new SmartPool<SendingQueue>();
		smartPool.Initialize(Math.Max(config.MaxConnectionNumber / 6, 256), Math.Max(config.MaxConnectionNumber * 2, 256), new SendingQueueSourceCreator(config.SendingQueueSize));
		SendingQueuePool = smartPool;
		for (int i = 0; i < ListenerInfos.Length; i++)
		{
			ISocketListener socketListener = CreateListener(ListenerInfos[i]);
			socketListener.Error += OnListenerError;
			socketListener.Stopped += OnListenerStopped;
			socketListener.NewClientAccepted += OnNewClientAccepted;
			if (socketListener.Start(AppServer.Config))
			{
				Listeners.Add(socketListener);
				if (logger.IsDebugEnabled)
				{
					logger.DebugFormat("Listener ({0}) was started", socketListener.EndPoint);
				}
				continue;
			}
			if (logger.IsDebugEnabled)
			{
				logger.DebugFormat("Listener ({0}) failed to start", socketListener.EndPoint);
			}
			for (int j = 0; j < Listeners.Count; j++)
			{
				Listeners[j].Stop();
			}
			Listeners.Clear();
			return false;
		}
		IsRunning = true;
		return true;
	}

	protected abstract void OnNewClientAccepted(ISocketListener listener, Socket client, object state);

	private void OnListenerError(ISocketListener listener, Exception e)
	{
		ILog logger = AppServer.Logger;
		if (logger.IsErrorEnabled)
		{
			logger.Error($"Listener ({listener.EndPoint}) error: {e.Message}", e);
		}
	}

	private void OnListenerStopped(object sender, EventArgs e)
	{
		ISocketListener socketListener = sender as ISocketListener;
		ILog logger = AppServer.Logger;
		if (logger.IsDebugEnabled)
		{
			logger.DebugFormat("Listener ({0}) was stoppped", socketListener.EndPoint);
		}
	}

	protected abstract ISocketListener CreateListener(ListenerInfo listenerInfo);

	public virtual void Stop()
	{
		IsStopped = true;
		for (int i = 0; i < Listeners.Count; i++)
		{
			ISocketListener socketListener = Listeners[i];
			socketListener.Stop();
		}
		Listeners.Clear();
		IsRunning = false;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing && IsRunning)
		{
			Stop();
		}
	}
}
