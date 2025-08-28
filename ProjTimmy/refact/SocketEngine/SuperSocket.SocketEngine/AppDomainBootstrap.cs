using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using SuperSocket.Common;
using SuperSocket.SocketBase;
using SuperSocket.SocketBase.Config;
using SuperSocket.SocketBase.Logging;

namespace SuperSocket.SocketEngine;

public sealed class AppDomainBootstrap : MarshalByRefObject, IBootstrap
{
	private class AppDomainWorkItemFactoryInfoLoader : WorkItemFactoryInfoLoader
	{
		private class TypeValidator : MarshalByRefObject
		{
			public bool ValidateTypeName(string typeName)
			{
				Type type = null;
				try
				{
					type = Type.GetType(typeName, throwOnError: false);
				}
				catch
				{
				}
				return type != null;
			}
		}

		private AppDomain m_ValidationAppDomain;

		private TypeValidator m_Validator;

		public AppDomainWorkItemFactoryInfoLoader(IConfigurationSource config, ILogFactory passedInLogFactory)
			: base(config, passedInLogFactory)
		{
			InitliazeValidationAppDomain();
		}

		public AppDomainWorkItemFactoryInfoLoader(IConfigurationSource config)
			: base(config)
		{
			InitliazeValidationAppDomain();
		}

		private void InitliazeValidationAppDomain()
		{
			m_ValidationAppDomain = AppDomain.CreateDomain("ValidationDomain");//, AppDomain.CurrentDomain.Evidence, AppDomain.CurrentDomain.BaseDirectory, string.Empty, shadowCopyFiles: false);
			Type typeFromHandle = typeof(TypeValidator);
			m_Validator = (TypeValidator)m_ValidationAppDomain.CreateInstanceAndUnwrap(typeFromHandle.Assembly.FullName, typeFromHandle.FullName);
		}

		protected override string ValidateProviderType(string typeName)
		{
			if (!m_Validator.ValidateTypeName(typeName))
			{
				throw new Exception($"Failed to load type {typeName}!");
			}
			return typeName;
		}

		public override void Dispose()
		{
			if (m_ValidationAppDomain != null)
			{
				AppDomain.Unload(m_ValidationAppDomain);
				m_ValidationAppDomain = null;
			}
			base.Dispose();
		}
	}

	private class DefaultBootstrapAppDomainWrap : DefaultBootstrap
	{
		private AppDomainBootstrap m_AppDomainBootstrap;

		public DefaultBootstrapAppDomainWrap(AppDomainBootstrap appDomainBootstrap, IConfigurationSource config, string startupConfigFile)
			: base(config, startupConfigFile)
		{
			m_AppDomainBootstrap = appDomainBootstrap;
		}

		protected override IWorkItem CreateWorkItemInstance(string serviceTypeName)
		{
			return new AppDomainAppServer(serviceTypeName);
		}

		internal override bool SetupWorkItemInstance(IWorkItem workItem, WorkItemFactoryInfo factoryInfo)
		{
			return workItem.Setup(m_AppDomainBootstrap, factoryInfo.Config, factoryInfo.ProviderFactories.ToArray());
		}

		internal override WorkItemFactoryInfoLoader GetWorkItemFactoryInfoLoader(IConfigurationSource config, ILogFactory logFactory)
		{
			return new AppDomainWorkItemFactoryInfoLoader(config, logFactory);
		}
	}

	private IBootstrap m_InnerBootstrap;

	public IEnumerable<IWorkItem> AppServers => m_InnerBootstrap.AppServers;

	public IRootConfig Config => m_InnerBootstrap.Config;

	public string StartupConfigFile => m_InnerBootstrap.StartupConfigFile;

	public AppDomainBootstrap(IConfigurationSource config)
	{
		string startupConfigFile = string.Empty;
		if (config == null)
		{
			throw new ArgumentNullException("config");
		}
		if (config is ConfigurationSection config2)
		{
			startupConfigFile = config2.GetConfigSource();
		}
		if (!config.GetType().IsSerializable)
		{
			config = new ConfigurationSource(config);
		}
		m_InnerBootstrap = new DefaultBootstrapAppDomainWrap(this, config, startupConfigFile);
	}

	public bool Initialize()
	{
		return m_InnerBootstrap.Initialize();
	}

	public bool Initialize(Func<IServerConfig, IServerConfig> serverConfigResolver)
	{
		return m_InnerBootstrap.Initialize(serverConfigResolver);
	}

	public bool Initialize(ILogFactory logFactory)
	{
		return m_InnerBootstrap.Initialize(logFactory);
	}

	public bool Initialize(IDictionary<string, IPEndPoint> listenEndPointReplacement)
	{
		return m_InnerBootstrap.Initialize(listenEndPointReplacement);
	}

	public bool Initialize(Func<IServerConfig, IServerConfig> serverConfigResolver, ILogFactory logFactory)
	{
		if (logFactory != null)
		{
			throw new Exception("You cannot pass in logFactory, if your isolation level is AppDomain!");
		}
		return m_InnerBootstrap.Initialize(serverConfigResolver, logFactory);
	}

	public StartResult Start()
	{
		return m_InnerBootstrap.Start();
	}

	public void Stop()
	{
		m_InnerBootstrap.Stop();
	}
}
