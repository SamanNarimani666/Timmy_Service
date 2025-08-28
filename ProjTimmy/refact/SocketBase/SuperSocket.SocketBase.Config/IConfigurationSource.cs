using System.Collections.Generic;

namespace SuperSocket.SocketBase.Config;

public interface IConfigurationSource : IRootConfig
{
	IEnumerable<IServerConfig> Servers { get; }

	IEnumerable<ITypeProvider> ServerTypes { get; }

	IEnumerable<ITypeProvider> ConnectionFilters { get; }

	IEnumerable<ITypeProvider> LogFactories { get; }

	IEnumerable<ITypeProvider> ReceiveFilterFactories { get; }

	IEnumerable<ITypeProvider> CommandLoaders { get; }
}
