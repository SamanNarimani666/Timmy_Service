using System;
using SuperSocket.SocketBase;
using SuperSocket.SocketBase.Config;
using SuperSocket.SocketBase.Protocol;

namespace SuperSocket.SocketEngine;

public class SocketServerFactory : ISocketServerFactory
{
	public ISocketServer CreateSocketServer<TRequestInfo>(IAppServer appServer, ListenerInfo[] listeners, IServerConfig config) where TRequestInfo : IRequestInfo
	{
		if (appServer == null)
		{
			throw new ArgumentNullException("appServer");
		}
		if (listeners == null)
		{
			throw new ArgumentNullException("listeners");
		}
		if (config == null)
		{
			throw new ArgumentNullException("config");
		}
		return config.Mode switch
		{
			SocketMode.Tcp => new AsyncSocketServer(appServer, listeners), 
			SocketMode.Udp => new UdpSocketServer<TRequestInfo>(appServer, listeners), 
			_ => throw new NotSupportedException("Unsupported SocketMode:" + config.Mode), 
		};
	}
}
