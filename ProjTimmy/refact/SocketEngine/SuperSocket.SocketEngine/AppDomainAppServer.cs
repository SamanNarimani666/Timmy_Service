using System;
using System.IO;
using System.Reflection;
using SuperSocket.SocketBase;
using SuperSocket.SocketBase.Config;
using SuperSocket.SocketBase.Provider;

namespace SuperSocket.SocketEngine;

public class AppDomainAppServer : MarshalByRefObject, IWorkItem
{
	private const string m_WorkingDir = "InstancesRoot";

	private IWorkItem m_AppServer;

	private string m_ServiceTypeName;

	private IBootstrap m_Bootstrap;

	private IServerConfig m_ServerConfig;

	private ProviderFactoryInfo[] m_Factories;

	private AppDomain m_HostDomain;

	private ServerSummary m_PrevSummary;

	private ServerSummary m_StoppedSummary;

	public string Name => m_ServerConfig.Name;

	public ServerState State
	{
		get
		{
			if (m_AppServer == null)
			{
				return ServerState.NotStarted;
			}
			return m_AppServer.State;
		}
	}

	public int SessionCount
	{
		get
		{
			if (m_AppServer == null)
			{
				return 0;
			}
			return m_AppServer.SessionCount;
		}
	}

	public ServerSummary Summary
	{
		get
		{
			if (m_AppServer == null)
			{
				return GetStoppedSummary();
			}
			return m_AppServer.Summary;
		}
	}

	public AppDomainAppServer(string serviceTypeName)
	{
		m_ServiceTypeName = serviceTypeName;
	}

	public AppDomainAppServer(Type serviceType)
	{
		m_ServiceTypeName = serviceType.AssemblyQualifiedName;
	}

	public bool Setup(IBootstrap bootstrap, IServerConfig config, ProviderFactoryInfo[] factories)
	{
		m_Bootstrap = bootstrap;
		m_ServerConfig = config;
		m_Factories = factories;
		return true;
	}

	public bool Start()
	{
		try
		{
			AppDomain currentDomain = AppDomain.CurrentDomain;
			Type typeFromHandle = typeof(MarshalAppServer);
			string text = Path.Combine(Path.Combine(currentDomain.BaseDirectory, "InstancesRoot"), Name);
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			string text2 = m_Bootstrap.StartupConfigFile;
			if (!string.IsNullOrEmpty(text2) && !Path.IsPathRooted(text2))
			{
				text2 = Path.Combine(currentDomain.BaseDirectory, text2);
			}
            /*
			 , currentDomain.Evidence, new AppDomainSetup
			{
				ApplicationName = m_ServerConfig.Name,
				ApplicationBase = text,
				ConfigurationFile = text2
			}
			 
			 */
            m_HostDomain = AppDomain.CreateDomain(m_ServerConfig.Name);
			Type typeFromHandle2 = typeof(AssemblyImport);
			m_HostDomain.CreateInstanceFrom(typeFromHandle2.Assembly.CodeBase, typeFromHandle2.FullName, ignoreCase: true, BindingFlags.CreateInstance, null, new object[1] { currentDomain.BaseDirectory }, null, new object[0]);
			m_HostDomain.SetData(typeof(IsolationMode).Name, IsolationMode.AppDomain);
			m_AppServer = (IWorkItem)m_HostDomain.CreateInstanceAndUnwrap(typeFromHandle.Assembly.FullName, typeFromHandle.FullName, ignoreCase: true, BindingFlags.CreateInstance, null, new object[1] { m_ServiceTypeName }, null, new object[0]);
			if (!m_AppServer.Setup(m_Bootstrap, m_ServerConfig, m_Factories))
			{
				throw new Exception("Failed tp setup MarshalAppServer");
			}
		}
		catch (Exception)
		{
			if (m_HostDomain != null)
			{
				AppDomain.Unload(m_HostDomain);
				m_HostDomain = null;
			}
			if (m_AppServer != null)
			{
				m_AppServer = null;
			}
			return false;
		}
		return m_AppServer.Start();
	}

	public void Stop()
	{
		try
		{
			m_AppServer.Stop();
			m_AppServer = null;
		}
		finally
		{
			try
			{
				AppDomain.Unload(m_HostDomain);
			}
			finally
			{
				m_HostDomain = null;
			}
		}
	}

	private ServerSummary GetStoppedSummary()
	{
		if (m_StoppedSummary != null)
		{
			m_StoppedSummary = new ServerSummary
			{
				Name = Name,
				IsRunning = false
			};
			if (m_PrevSummary != null)
			{
				m_StoppedSummary.Listeners = m_PrevSummary.Listeners;
			}
		}
		return m_StoppedSummary;
	}

	ServerSummary IWorkItem.CollectServerSummary(NodeSummary nodeSummary)
	{
		if (m_AppServer == null)
		{
			ServerSummary stoppedSummary = GetStoppedSummary();
			stoppedSummary.CollectedTime = DateTime.Now;
			return stoppedSummary;
		}
		return m_PrevSummary = m_AppServer.CollectServerSummary(nodeSummary);
	}
}
