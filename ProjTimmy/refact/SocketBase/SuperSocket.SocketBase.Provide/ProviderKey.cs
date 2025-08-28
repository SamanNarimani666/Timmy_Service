using System;
using SuperSocket.SocketBase.Command;
using SuperSocket.SocketBase.Logging;
using SuperSocket.SocketBase.Protocol;

namespace SuperSocket.SocketBase.Provider;

[Serializable]
public class ProviderKey
{
	public string Name { get; private set; }

	public Type Type { get; private set; }

	public static ProviderKey ServerType { get; private set; }

	public static ProviderKey SocketServerFactory { get; private set; }

	public static ProviderKey ConnectionFilter { get; private set; }

	public static ProviderKey LogFactory { get; private set; }

	public static ProviderKey ReceiveFilterFactory { get; private set; }

	public static ProviderKey CommandLoader { get; private set; }

	private ProviderKey()
	{
	}

	static ProviderKey()
	{
		ServerType = new ProviderKey
		{
			Name = "ServerType",
			Type = typeof(IAppServer)
		};
		SocketServerFactory = new ProviderKey
		{
			Name = "SocketServerFactory",
			Type = typeof(ISocketServerFactory)
		};
		ConnectionFilter = new ProviderKey
		{
			Name = "ConnectionFilter",
			Type = typeof(IConnectionFilter)
		};
		LogFactory = new ProviderKey
		{
			Name = "LogFactory",
			Type = typeof(ILogFactory)
		};
		ReceiveFilterFactory = new ProviderKey
		{
			Name = "ReceiveFilterFactory",
			Type = typeof(IReceiveFilterFactory)
		};
		CommandLoader = new ProviderKey
		{
			Name = "CommandLoader",
			Type = typeof(ICommandLoader)
		};
	}
}
