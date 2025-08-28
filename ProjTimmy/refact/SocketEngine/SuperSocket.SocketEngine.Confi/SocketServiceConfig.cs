using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Xml;
using SuperSocket.Common;
using SuperSocket.SocketBase;
using SuperSocket.SocketBase.Config;

namespace SuperSocket.SocketEngine.Configuration;

public class SocketServiceConfig : ConfigurationSection, IConfigurationSource, IRootConfig
{
	[ConfigurationProperty("servers")]
	public ServerCollection Servers => base["servers"] as ServerCollection;

	[ConfigurationProperty("serverTypes")]
	public TypeProviderCollection ServerTypes => base["serverTypes"] as TypeProviderCollection;

	[ConfigurationProperty("connectionFilters", IsRequired = false)]
	public TypeProviderCollection ConnectionFilters => base["connectionFilters"] as TypeProviderCollection;

	[ConfigurationProperty("logFactories", IsRequired = false)]
	public TypeProviderCollection LogFactories => base["logFactories"] as TypeProviderCollection;

	[ConfigurationProperty("receiveFilterFactories", IsRequired = false)]
	public TypeProviderCollection ReceiveFilterFactories => base["receiveFilterFactories"] as TypeProviderCollection;

	[ConfigurationProperty("commandLoaders", IsRequired = false)]
	public TypeProviderCollection CommandLoaders => base["commandLoaders"] as TypeProviderCollection;

	[ConfigurationProperty("maxWorkingThreads", IsRequired = false, DefaultValue = -1)]
	public int MaxWorkingThreads => (int)base["maxWorkingThreads"];

	[ConfigurationProperty("minWorkingThreads", IsRequired = false, DefaultValue = -1)]
	public int MinWorkingThreads => (int)base["minWorkingThreads"];

	[ConfigurationProperty("maxCompletionPortThreads", IsRequired = false, DefaultValue = -1)]
	public int MaxCompletionPortThreads => (int)base["maxCompletionPortThreads"];

	[ConfigurationProperty("minCompletionPortThreads", IsRequired = false, DefaultValue = -1)]
	public int MinCompletionPortThreads => (int)base["minCompletionPortThreads"];

	[ConfigurationProperty("performanceDataCollectInterval", IsRequired = false, DefaultValue = 60)]
	public int PerformanceDataCollectInterval => (int)base["performanceDataCollectInterval"];

	[ConfigurationProperty("disablePerformanceDataCollector", IsRequired = false, DefaultValue = false)]
	public bool DisablePerformanceDataCollector => (bool)base["disablePerformanceDataCollector"];

	[ConfigurationProperty("isolation", IsRequired = false, DefaultValue = IsolationMode.None)]
	public IsolationMode Isolation => (IsolationMode)base["isolation"];

	[ConfigurationProperty("logFactory", IsRequired = false, DefaultValue = "")]
	public string LogFactory => (string)base["logFactory"];

	public NameValueCollection OptionElements { get; private set; }

	IEnumerable<IServerConfig> IConfigurationSource.Servers => Servers;

	IEnumerable<ITypeProvider> IConfigurationSource.ServerTypes => ServerTypes;

	IEnumerable<ITypeProvider> IConfigurationSource.ConnectionFilters => ConnectionFilters;

	IEnumerable<ITypeProvider> IConfigurationSource.LogFactories => LogFactories;

	IEnumerable<ITypeProvider> IConfigurationSource.ReceiveFilterFactories => ReceiveFilterFactories;

	IEnumerable<ITypeProvider> IConfigurationSource.CommandLoaders => CommandLoaders;

	protected override bool OnDeserializeUnrecognizedElement(string elementName, XmlReader reader)
	{
		if (!"services".Equals(elementName, StringComparison.OrdinalIgnoreCase))
		{
			if (OptionElements == null)
			{
				OptionElements = new NameValueCollection();
			}
			OptionElements.Add(elementName, reader.ReadOuterXml());
			return true;
		}
		TypeProviderCollection typeProviderCollection = new TypeProviderCollection();
		reader.Read();
		typeProviderCollection.Deserialize(reader);
		base["serverTypes"] = typeProviderCollection;
		return true;
	}

	public TConfig GetChildConfig<TConfig>(string childConfigName) where TConfig : ConfigurationElement, new()
	{
		return OptionElements.GetChildConfig<TConfig>(childConfigName);
	}
}
