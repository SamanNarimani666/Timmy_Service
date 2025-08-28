using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using SuperSocket.Common;
using SuperSocket.SocketBase;
using SuperSocket.SocketBase.Config;
using SuperSocket.SocketBase.Logging;
using SuperSocket.SocketBase.Provider;

namespace SuperSocket.SocketEngine;

public class DefaultBootstrap : IBootstrap
{
	private List<IWorkItem> m_AppServers;

	private bool m_Initialized;

	private IConfigurationSource m_Config;

	private ILog m_GlobalLog;

	private readonly IRootConfig m_RootConfig;

	private PerformanceMonitor m_PerfMonitor;

	protected ILogFactory LogFactory { get; private set; }

	public IEnumerable<IWorkItem> AppServers => m_AppServers;

	public IRootConfig Config
	{
		get
		{
			if (m_Config != null)
			{
				return m_Config;
			}
			return m_RootConfig;
		}
	}

	public string StartupConfigFile { get; private set; }

	public DefaultBootstrap(IEnumerable<IWorkItem> appServers)
		: this(new RootConfig(), appServers, new Log4NetLogFactory())
	{
	}

	public DefaultBootstrap(IRootConfig rootConfig, IEnumerable<IWorkItem> appServers)
		: this(rootConfig, appServers, new Log4NetLogFactory())
	{
	}

	public DefaultBootstrap(IRootConfig rootConfig, IEnumerable<IWorkItem> appServers, ILogFactory logFactory)
	{
		if (rootConfig == null)
		{
			throw new ArgumentNullException("rootConfig");
		}
		if (appServers == null)
		{
			throw new ArgumentNullException("appServers");
		}
		if (!appServers.Any())
		{
			throw new ArgumentException("appServers must have one item at least", "appServers");
		}
		if (logFactory == null)
		{
			throw new ArgumentNullException("logFactory");
		}
		m_RootConfig = rootConfig;
		m_AppServers = appServers.ToList();
		m_GlobalLog = logFactory.GetLog(GetType().Name);
		if (!rootConfig.DisablePerformanceDataCollector)
		{
			m_PerfMonitor = new PerformanceMonitor(rootConfig, m_AppServers, logFactory);
			if (m_GlobalLog.IsDebugEnabled)
			{
				m_GlobalLog.Debug("The PerformanceMonitor has been initialized!");
			}
		}
		if (m_GlobalLog.IsDebugEnabled)
		{
			m_GlobalLog.Debug("The Bootstrap has been initialized!");
		}
		m_Initialized = true;
	}

	public DefaultBootstrap(IConfigurationSource config)
	{
		if (config == null)
		{
			throw new ArgumentNullException("config");
		}
		if (config is ConfigurationSection config2)
		{
			StartupConfigFile = config2.GetConfigSource();
		}
		m_Config = config;
	}

	public DefaultBootstrap(IConfigurationSource config, string startupConfigFile)
	{
		if (config == null)
		{
			throw new ArgumentNullException("config");
		}
		if (!string.IsNullOrEmpty(startupConfigFile))
		{
			StartupConfigFile = startupConfigFile;
		}
		m_Config = config;
	}

	protected virtual IWorkItem CreateWorkItemInstance(string serviceTypeName)
	{
		//Type type = Type.GetType(serviceTypeName, throwOnError: true);
		//SuperWebSocket.WebSocketServer, SuperWebSocket

		SuperWebSocket.WebSocketServer wss = new SuperWebSocket.WebSocketServer();
        return wss;
       // return Activator.CreateInstance(type) as IWorkItem;
    }

    internal virtual bool SetupWorkItemInstance(IWorkItem workItem, WorkItemFactoryInfo factoryInfo)
	{
		try
		{
			factoryInfo.SocketServerFactory.ExportFactory.EnsureInstance();
			factoryInfo.LogFactory.ExportFactory.EnsureInstance();
		}
		catch (Exception message)
		{
			if (m_GlobalLog.IsErrorEnabled)
			{
				m_GlobalLog.Error(message);
			}
			return false;
		}
		return workItem.Setup(this, factoryInfo.Config, factoryInfo.ProviderFactories.ToArray());
	}

	internal virtual WorkItemFactoryInfoLoader GetWorkItemFactoryInfoLoader(IConfigurationSource config, ILogFactory logFactory)
	{
		return new WorkItemFactoryInfoLoader(config, logFactory);
	}

	public virtual bool Initialize(IDictionary<string, IPEndPoint> listenEndPointReplacement)
	{
		return Initialize((IServerConfig c) => ReplaceListenEndPoint(c, listenEndPointReplacement));
	}

	private IServerConfig ReplaceListenEndPoint(IServerConfig serverConfig, IDictionary<string, IPEndPoint> listenEndPointReplacement)
	{
		ServerConfig serverConfig2 = new ServerConfig(serverConfig);
		if (serverConfig.Port > 0)
		{
			string text = serverConfig.Name + "_" + serverConfig.Port;
			if (!listenEndPointReplacement.TryGetValue(text, out var value))
			{
				throw new Exception($"Failed to find Input Endpoint configuration {text}!");
			}
			serverConfig2.Ip = value.Address.ToString();
			serverConfig2.Port = value.Port;
		}
		if (serverConfig2.Listeners != null && serverConfig2.Listeners.Any())
		{
			IListenerConfig[] array = serverConfig2.Listeners.ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				ListenerConfig listenerConfig = (ListenerConfig)array[i];
				string text2 = serverConfig.Name + "_" + listenerConfig.Port;
				if (!listenEndPointReplacement.TryGetValue(text2, out var value2))
				{
					throw new Exception($"Failed to find Input Endpoint configuration {text2}!");
				}
				listenerConfig.Ip = value2.Address.ToString();
				listenerConfig.Port = value2.Port;
			}
			serverConfig2.Listeners = array;
		}
		return serverConfig2;
	}

	public virtual bool Initialize(Func<IServerConfig, IServerConfig> serverConfigResolver, ILogFactory logFactory)
	{
		if (m_Initialized)
		{
			throw new Exception("The server had been initialized already, you cannot initialize it again!");
		}
		if (logFactory != null && !string.IsNullOrEmpty(m_Config.LogFactory))
		{
			throw new ArgumentException("You cannot pass in a logFactory parameter, if you have configured a root log factory.", "logFactory");
		}
		IEnumerable<WorkItemFactoryInfo> enumerable;
		using (WorkItemFactoryInfoLoader workItemFactoryInfoLoader = GetWorkItemFactoryInfoLoader(m_Config, logFactory))
		{
			ProviderFactoryInfo bootstrapLogFactory = workItemFactoryInfoLoader.GetBootstrapLogFactory();
			logFactory = bootstrapLogFactory.ExportFactory.CreateExport<ILogFactory>();
			LogFactory = logFactory;
			m_GlobalLog = logFactory.GetLog(GetType().Name);
			AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
			try
			{
				enumerable = workItemFactoryInfoLoader.LoadResult(serverConfigResolver);
			}
			catch (Exception message)
			{
				if (m_GlobalLog.IsErrorEnabled)
				{
					m_GlobalLog.Error(message);
				}
				return false;
			}
		}
		m_AppServers = new List<IWorkItem>(m_Config.Servers.Count());
		foreach (WorkItemFactoryInfo item in enumerable)
		{
			IWorkItem workItem;
			try
			{
				workItem = CreateWorkItemInstance(item.ServerType);
				if (m_GlobalLog.IsDebugEnabled)
				{
					m_GlobalLog.DebugFormat("The server instance {0} has been created!", item.Config.Name);
				}
			}
			catch (Exception exception)
			{
				if (m_GlobalLog.IsErrorEnabled)
				{
					m_GlobalLog.Error($"Failed to create server instance {item.Config.Name}!", exception);
				}
				return false;
			}
			bool flag = false;
			try
			{
				flag = SetupWorkItemInstance(workItem, item);
				if (m_GlobalLog.IsDebugEnabled)
				{
					m_GlobalLog.DebugFormat("The server instance {0} has been initialized!", workItem.Name);
				}
			}
			catch (Exception message2)
			{
				m_GlobalLog.Error(message2);
				flag = false;
			}
			if (!flag)
			{
				if (m_GlobalLog.IsErrorEnabled)
				{
					m_GlobalLog.Error("Failed to setup server instance!");
				}
				return false;
			}
			m_AppServers.Add(workItem);
		}
		if (!m_Config.DisablePerformanceDataCollector)
		{
			m_PerfMonitor = new PerformanceMonitor(m_Config, m_AppServers, logFactory);
			if (m_GlobalLog.IsDebugEnabled)
			{
				m_GlobalLog.Debug("The PerformanceMonitor has been initialized!");
			}
		}
		if (m_GlobalLog.IsDebugEnabled)
		{
			m_GlobalLog.Debug("The Bootstrap has been initialized!");
		}
		m_Initialized = true;
		return true;
	}

	private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
	{
		m_GlobalLog.Error("The process crashed for an unhandled exception!", (Exception)e.ExceptionObject);
	}

	public virtual bool Initialize(Func<IServerConfig, IServerConfig> serverConfigResolver)
	{
		return Initialize(serverConfigResolver, null);
	}

	public virtual bool Initialize(ILogFactory logFactory)
	{
		return Initialize((IServerConfig c) => c, logFactory);
	}

	public virtual bool Initialize()
	{
		return Initialize((IServerConfig c) => c);
	}

	public StartResult Start()
	{
		if (!m_Initialized)
		{
			if (m_GlobalLog.IsErrorEnabled)
			{
				m_GlobalLog.Error("You cannot invoke method Start() before initializing!");
			}
			return StartResult.Failed;
		}
		StartResult result = StartResult.None;
		int num = 0;
		foreach (IWorkItem appServer in m_AppServers)
		{
			if (!appServer.Start())
			{
				if (m_GlobalLog.IsErrorEnabled)
				{
					m_GlobalLog.InfoFormat("The server instance {0} has failed to be started!", appServer.Name);
				}
				continue;
			}
			num++;
			if (Config.Isolation != 0 && m_GlobalLog.IsInfoEnabled)
			{
				m_GlobalLog.InfoFormat("The server instance {0} has been started!", appServer.Name);
			}
		}
		if (m_AppServers.Any())
		{
			result = ((m_AppServers.Count == num) ? StartResult.Success : ((num != 0) ? StartResult.PartialSuccess : StartResult.Failed));
		}
		if (m_PerfMonitor != null)
		{
			m_PerfMonitor.Start();
			if (m_GlobalLog.IsDebugEnabled)
			{
				m_GlobalLog.Debug("The PerformanceMonitor has been started!");
			}
		}
		return result;
	}

	public void Stop()
	{
		foreach (IWorkItem appServer in m_AppServers)
		{
			if (appServer.State == ServerState.Running)
			{
				appServer.Stop();
				if (Config.Isolation != 0 && m_GlobalLog.IsInfoEnabled)
				{
					m_GlobalLog.InfoFormat("The server instance {0} has been stopped!", appServer.Name);
				}
			}
		}
		if (m_PerfMonitor != null)
		{
			m_PerfMonitor.Stop();
			if (m_GlobalLog.IsDebugEnabled)
			{
				m_GlobalLog.Debug("The PerformanceMonitor has been stoppped!");
			}
		}
	}
}
