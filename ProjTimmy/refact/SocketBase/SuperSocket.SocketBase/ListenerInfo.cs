using System;
using System.Net;
using System.Security.Authentication;

namespace SuperSocket.SocketBase;

[Serializable]
public class ListenerInfo
{
	public IPEndPoint EndPoint { get; set; }

	public int BackLog { get; set; }

	public SslProtocols Security { get; set; }
}
