using System;
using System.Net;
using System.Net.Sockets;
using SuperSocket.SocketBase;
using SuperSocket.SocketBase.Config;

namespace SuperSocket.SocketEngine;

internal abstract class SocketListenerBase : ISocketListener
{
	public ListenerInfo Info { get; private set; }

	public IPEndPoint EndPoint => Info.EndPoint;

	public event NewClientAcceptHandler NewClientAccepted;

	public event ErrorHandler Error;

	public event EventHandler Stopped;

	protected SocketListenerBase(ListenerInfo info)
	{
		Info = info;
	}

	public abstract bool Start(IServerConfig config);

	public abstract void Stop();

	protected void OnError(Exception e)
	{
		this.Error?.Invoke(this, e);
	}

	protected void OnError(string errorMessage)
	{
		OnError(new Exception(errorMessage));
	}

	protected virtual void OnNewClientAccepted(Socket socket, object state)
	{
		this.NewClientAccepted?.Invoke(this, socket, state);
	}

	protected void OnNewClientAcceptedAsync(Socket socket, object state)
	{
		this.NewClientAccepted?.BeginInvoke(this, socket, state, null, null);
	}

	protected void OnStopped()
	{
		this.Stopped?.Invoke(this, EventArgs.Empty);
	}
}
