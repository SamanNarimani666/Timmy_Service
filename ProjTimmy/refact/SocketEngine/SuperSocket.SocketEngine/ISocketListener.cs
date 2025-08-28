using System;
using System.Net;
using SuperSocket.SocketBase;
using SuperSocket.SocketBase.Config;

namespace SuperSocket.SocketEngine;

internal interface ISocketListener
{
	ListenerInfo Info { get; }

	IPEndPoint EndPoint { get; }

	event NewClientAcceptHandler NewClientAccepted;

	event ErrorHandler Error;

	event EventHandler Stopped;

	bool Start(IServerConfig config);

	void Stop();
}
