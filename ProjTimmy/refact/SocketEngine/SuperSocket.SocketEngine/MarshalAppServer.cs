using System;
using SuperSocket.SocketBase;
using SuperSocket.SocketBase.Config;
using SuperSocket.SocketBase.Provider;

namespace SuperSocket.SocketEngine;

internal class MarshalAppServer : MarshalByRefObject, IWorkItem
{
	private IWorkItem m_AppServer;

	public string Name => m_AppServer.Name;

	public ServerState State => m_AppServer.State;

	public int SessionCount => m_AppServer.SessionCount;

	public ServerSummary Summary => m_AppServer.Summary;

	public MarshalAppServer(string serviceTypeName)
	{
		Type type = Type.GetType(serviceTypeName);
		m_AppServer = (IWorkItem)Activator.CreateInstance(type);
	}

	public bool Setup(IBootstrap bootstrap, IServerConfig config, ProviderFactoryInfo[] factories)
	{
		return m_AppServer.Setup(bootstrap, config, factories);
	}

	public bool Start()
	{
		return m_AppServer.Start();
	}

	public void Stop()
	{
		m_AppServer.Stop();
	}

	ServerSummary IWorkItem.CollectServerSummary(NodeSummary nodeSummary)
	{
		return m_AppServer.CollectServerSummary(nodeSummary);
	}
}
