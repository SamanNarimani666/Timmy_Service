using System;
using System.Collections.Generic;
using System.Net;
using SuperSocket.SocketBase.Config;
using SuperSocket.SocketBase.Logging;

namespace SuperSocket.SocketBase;

public interface IBootstrap
{
	IEnumerable<IWorkItem> AppServers { get; }

	IRootConfig Config { get; }

	string StartupConfigFile { get; }

	bool Initialize();

	bool Initialize(IDictionary<string, IPEndPoint> listenEndPointReplacement);

	bool Initialize(Func<IServerConfig, IServerConfig> serverConfigResolver);

	bool Initialize(ILogFactory logFactory);

	bool Initialize(Func<IServerConfig, IServerConfig> serverConfigResolver, ILogFactory logFactory);

	StartResult Start();

	void Stop();
}
