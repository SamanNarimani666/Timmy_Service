using System;
using SuperSocket.SocketBase;

namespace SuperWebSocket.SubProtocol;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
public abstract class SubCommandFilterAttribute : CommandFilterAttribute
{
	public string SubProtocol { get; set; }
}
