using SuperSocket.SocketBase.Config;
using SuperSocket.SocketBase.Provider;

namespace SuperSocket.SocketBase;

public interface IWorkItem
{
	string Name { get; }

	ServerState State { get; }

	int SessionCount { get; }

	ServerSummary Summary { get; }

	bool Setup(IBootstrap bootstrap, IServerConfig config, ProviderFactoryInfo[] factories);

	bool Start();

	void Stop();

	ServerSummary CollectServerSummary(NodeSummary nodeSummary);
}
