using System;
using System.Collections.Generic;
using System.Linq;
using SuperSocket.SocketBase.Config;
using SuperSocket.SocketBase.Logging;
using SuperSocket.SocketBase.Provider;

namespace SuperSocket.SocketEngine;

internal class WorkItemFactoryInfoLoader : IDisposable
{
	private ProviderFactoryInfo m_DefaultLogFactory;

	private IConfigurationSource m_Config;

	public WorkItemFactoryInfoLoader(IConfigurationSource config, ILogFactory passedInLogFactory)
		: this(config)
	{
		if (passedInLogFactory != null)
		{
			m_DefaultLogFactory = new ProviderFactoryInfo(ProviderKey.LogFactory, string.Empty, passedInLogFactory);
		}
	}

	public WorkItemFactoryInfoLoader(IConfigurationSource config)
	{
		m_Config = config;
	}

	public ProviderFactoryInfo GetBootstrapLogFactory()
	{
		if (m_DefaultLogFactory != null)
		{
			return m_DefaultLogFactory;
		}
		if (string.IsNullOrEmpty(m_Config.LogFactory))
		{
			m_DefaultLogFactory = new ProviderFactoryInfo(ProviderKey.LogFactory, string.Empty, typeof(Log4NetLogFactory));
			return m_DefaultLogFactory;
		}
		ProviderFactoryInfo providerFactoryInfo = null;
		if (m_Config.LogFactories != null && m_Config.LogFactories.Count() > 0)
		{
			ITypeProvider typeProvider = m_Config.LogFactories.FirstOrDefault((ITypeProvider f) => f.Name.Equals(m_Config.LogFactory, StringComparison.OrdinalIgnoreCase));
			if (typeProvider != null)
			{
				providerFactoryInfo = new ProviderFactoryInfo(ProviderKey.LogFactory, m_Config.LogFactory, ValidateProviderType(typeProvider.Type));
			}
		}
		if (providerFactoryInfo == null)
		{
			throw new Exception($"the specific log factory '{m_Config.LogFactory}' cannot be found!");
		}
		m_DefaultLogFactory = providerFactoryInfo;
		return providerFactoryInfo;
	}

	public List<WorkItemFactoryInfo> LoadResult(Func<IServerConfig, IServerConfig> serverConfigResolver)
	{
		List<WorkItemFactoryInfo> list = new List<WorkItemFactoryInfo>(m_Config.Servers.Count());
		List<ProviderFactoryInfo> source = InitializeProviderFactories(ProviderKey.ServerType, m_Config.ServerTypes);
		List<ProviderFactoryInfo> source2 = InitializeProviderFactories(ProviderKey.ConnectionFilter, m_Config.ConnectionFilters);
		List<ProviderFactoryInfo> source3 = InitializeProviderFactories(ProviderKey.LogFactory, m_Config.LogFactories, m_DefaultLogFactory);
		List<ProviderFactoryInfo> source4 = InitializeProviderFactories(ProviderKey.ReceiveFilterFactory, m_Config.ReceiveFilterFactories);
		List<ProviderFactoryInfo> source5 = InitializeProviderFactories(ProviderKey.CommandLoader, m_Config.CommandLoaders);
		foreach (IServerConfig item in m_Config.Servers.OrderBy((IServerConfig s) => s.StartupOrder))
		{
			IServerConfig serverConfig = serverConfigResolver(item);
			if (string.IsNullOrEmpty(serverConfig.Name))
			{
				throw new Exception("The name attribute of server node is required!");
			}
			string serverType;
			if (string.IsNullOrEmpty(serverConfig.ServerTypeName))
			{
				if (string.IsNullOrEmpty(serverConfig.ServerType))
				{
					throw new Exception("Either serverTypeName or serverType attribute of the server node is required!");
				}
				serverType = ValidateProviderType(serverConfig.ServerType);
			}
			else
			{
				ProviderFactoryInfo providerFactoryInfo = source.FirstOrDefault((ProviderFactoryInfo p) => p.Name.Equals(serverConfig.ServerTypeName, StringComparison.OrdinalIgnoreCase));
				if (providerFactoryInfo == null)
				{
					throw new Exception($"Failed to find a service for server {serverConfig.Name}!");
				}
				serverType = providerFactoryInfo.ExportFactory.TypeName;
			}
			WorkItemFactoryInfo workItemFactoryInfo = new WorkItemFactoryInfo();
			workItemFactoryInfo.Config = serverConfig;
			workItemFactoryInfo.ServerType = serverType;
			List<ProviderFactoryInfo> list2 = new List<ProviderFactoryInfo>();
			workItemFactoryInfo.SocketServerFactory = new ProviderFactoryInfo(ProviderKey.SocketServerFactory, string.Empty, typeof(SocketServerFactory));
			list2.Add(workItemFactoryInfo.SocketServerFactory);
			if (!string.IsNullOrEmpty(serverConfig.ConnectionFilter))
			{
				IEnumerable<ProviderFactoryInfo> selectedFactories = GetSelectedFactories(source2, serverConfig.ConnectionFilter);
				if (selectedFactories.Any())
				{
					list2.AddRange(selectedFactories);
				}
			}
			if (!string.IsNullOrEmpty(serverConfig.CommandLoader))
			{
				IEnumerable<ProviderFactoryInfo> selectedFactories2 = GetSelectedFactories(source5, serverConfig.CommandLoader);
				if (selectedFactories2.Any())
				{
					list2.AddRange(selectedFactories2);
				}
			}
			string logFactoryName = serverConfig.LogFactory;
			if (!string.IsNullOrEmpty(logFactoryName))
			{
				logFactoryName = logFactoryName.Trim();
				ProviderFactoryInfo providerFactoryInfo2 = source3.FirstOrDefault((ProviderFactoryInfo p) => p.Name.Equals(logFactoryName, StringComparison.OrdinalIgnoreCase));
				if (providerFactoryInfo2 == null)
				{
					throw new Exception($"the specific log factory '{logFactoryName}' cannot be found!");
				}
				workItemFactoryInfo.LogFactory = providerFactoryInfo2;
			}
			else
			{
				workItemFactoryInfo.LogFactory = m_DefaultLogFactory;
			}
			list2.Add(workItemFactoryInfo.LogFactory);
			if (!string.IsNullOrEmpty(serverConfig.ReceiveFilterFactory))
			{
				ProviderFactoryInfo providerFactoryInfo3 = source4.FirstOrDefault((ProviderFactoryInfo p) => p.Name.Equals(serverConfig.ReceiveFilterFactory, StringComparison.OrdinalIgnoreCase));
				if (providerFactoryInfo3 == null)
				{
					throw new Exception($"the specific Receive filter factory '{serverConfig.ReceiveFilterFactory}' cannot be found!");
				}
				list2.Add(providerFactoryInfo3);
			}
			workItemFactoryInfo.ProviderFactories = list2;
			list.Add(workItemFactoryInfo);
		}
		return list;
	}

	private IEnumerable<ProviderFactoryInfo> GetSelectedFactories(List<ProviderFactoryInfo> source, string selectedItems)
	{
		string[] items = selectedItems.Split(',', ';');
		if (items == null && !items.Any())
		{
			return null;
		}
		items = items.Select((string f) => f.Trim()).ToArray();
		return source.Where((ProviderFactoryInfo p) => items.Contains(p.Name, StringComparer.OrdinalIgnoreCase));
	}

	private List<ProviderFactoryInfo> InitializeProviderFactories(ProviderKey key, IEnumerable<ITypeProvider> providerCollection)
	{
		return InitializeProviderFactories(key, providerCollection, null);
	}

	private List<ProviderFactoryInfo> InitializeProviderFactories(ProviderKey key, IEnumerable<ITypeProvider> providerCollection, ProviderFactoryInfo loadedFactory)
	{
		bool flag = false;
		if (loadedFactory != null && !string.IsNullOrEmpty(loadedFactory.Name))
		{
			flag = true;
		}
		List<ProviderFactoryInfo> list = new List<ProviderFactoryInfo>();
		if (providerCollection == null || !providerCollection.Any())
		{
			return list;
		}
		foreach (ITypeProvider item in providerCollection)
		{
			if (flag && loadedFactory.Name.Equals(item.Name, StringComparison.OrdinalIgnoreCase))
			{
				list.Add(loadedFactory);
			}
			else
			{
				list.Add(new ProviderFactoryInfo(key, item.Name, ValidateProviderType(item.Type)));
			}
		}
		return list;
	}

	protected virtual string ValidateProviderType(string typeName)
	{
		return typeName;
	}

	public virtual void Dispose()
	{
	}
}
