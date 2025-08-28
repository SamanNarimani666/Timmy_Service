using System.Collections.Generic;
using SuperSocket.SocketBase.Config;
using SuperSocket.SocketBase.Provider;

namespace SuperSocket.SocketEngine;

internal class WorkItemFactoryInfo
{
	public string ServerType { get; set; }

	public IServerConfig Config { get; set; }

	public IEnumerable<ProviderFactoryInfo> ProviderFactories { get; set; }

	public ProviderFactoryInfo LogFactory { get; set; }

	public ProviderFactoryInfo SocketServerFactory { get; set; }
}
