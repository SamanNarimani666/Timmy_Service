using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Runtime.CompilerServices;
using SuperSocket.Common;
using SuperSocket.SocketBase;
using SuperSocket.SocketBase.Config;

namespace SuperSocket.SocketEngine.Configuration;

public class Server : ConfigurationElementBase, IServerConfig
{
	[ConfigurationProperty("serverTypeName", IsRequired = false)]
	public string ServerTypeName => base["serverTypeName"] as string;

	[ConfigurationProperty("serverType", IsRequired = false)]
	public string ServerType => base["serverType"] as string;

	[ConfigurationProperty("receiveFilterFactory", IsRequired = false)]
	public string ReceiveFilterFactory => base["receiveFilterFactory"] as string;

	[ConfigurationProperty("ip", IsRequired = false)]
	public string Ip => base["ip"] as string;

	[ConfigurationProperty("port", IsRequired = false)]
	public int Port => (int)base["port"];

	[ConfigurationProperty("mode", IsRequired = false, DefaultValue = "Tcp")]
	public SocketMode Mode => (SocketMode)base["mode"];

	[ConfigurationProperty("disabled", DefaultValue = "false")]
	public bool Disabled => (bool)base["disabled"];

	[ConfigurationProperty("sendTimeOut", IsRequired = false, DefaultValue = 0)]
	public int SendTimeOut => (int)base["sendTimeOut"];

	[ConfigurationProperty("maxConnectionNumber", IsRequired = false, DefaultValue = 100)]
	public int MaxConnectionNumber => (int)base["maxConnectionNumber"];

	[ConfigurationProperty("receiveBufferSize", IsRequired = false, DefaultValue = 4096)]
	public int ReceiveBufferSize => (int)base["receiveBufferSize"];

	[ConfigurationProperty("sendBufferSize", IsRequired = false, DefaultValue = 2048)]
	public int SendBufferSize => (int)base["sendBufferSize"];

	[ConfigurationProperty("syncSend", IsRequired = false, DefaultValue = false)]
	public bool SyncSend => (bool)base["syncSend"];

	[ConfigurationProperty("logCommand", IsRequired = false, DefaultValue = false)]
	public bool LogCommand => (bool)base["logCommand"];

	[ConfigurationProperty("logBasicSessionActivity", IsRequired = false, DefaultValue = true)]
	public bool LogBasicSessionActivity => (bool)base["logBasicSessionActivity"];

	[ConfigurationProperty("logAllSocketException", IsRequired = false, DefaultValue = false)]
	public bool LogAllSocketException => (bool)base["logAllSocketException"];

	[ConfigurationProperty("clearIdleSession", IsRequired = false, DefaultValue = false)]
	public bool ClearIdleSession => (bool)base["clearIdleSession"];

	[ConfigurationProperty("clearIdleSessionInterval", IsRequired = false, DefaultValue = 120)]
	public int ClearIdleSessionInterval => (int)base["clearIdleSessionInterval"];

	[ConfigurationProperty("idleSessionTimeOut", IsRequired = false, DefaultValue = 300)]
	public int IdleSessionTimeOut => (int)base["idleSessionTimeOut"];

	[ConfigurationProperty("certificate", IsRequired = false)]
	public CertificateConfig CertificateConfig => (CertificateConfig)base["certificate"];

	public ICertificateConfig Certificate => CertificateConfig;

	[ConfigurationProperty("security", IsRequired = false, DefaultValue = "None")]
	public string Security => (string)base["security"];

	[ConfigurationProperty("maxRequestLength", IsRequired = false, DefaultValue = 1024)]
	public int MaxRequestLength => (int)base["maxRequestLength"];

	[ConfigurationProperty("disableSessionSnapshot", IsRequired = false, DefaultValue = false)]
	public bool DisableSessionSnapshot => (bool)base["disableSessionSnapshot"];

	[ConfigurationProperty("sessionSnapshotInterval", IsRequired = false, DefaultValue = 5)]
	public int SessionSnapshotInterval => (int)base["sessionSnapshotInterval"];

	[ConfigurationProperty("connectionFilter", IsRequired = false)]
	public string ConnectionFilter => (string)base["connectionFilter"];

	[ConfigurationProperty("commandLoader", IsRequired = false)]
	public string CommandLoader => (string)base["commandLoader"];

	[ConfigurationProperty("keepAliveTime", IsRequired = false, DefaultValue = 600)]
	public int KeepAliveTime => (int)base["keepAliveTime"];

	[ConfigurationProperty("keepAliveInterval", IsRequired = false, DefaultValue = 60)]
	public int KeepAliveInterval => (int)base["keepAliveInterval"];

	[ConfigurationProperty("listenBacklog", IsRequired = false, DefaultValue = 100)]
	public int ListenBacklog => (int)base["listenBacklog"];

	[ConfigurationProperty("startupOrder", IsRequired = false, DefaultValue = 0)]
	public int StartupOrder => (int)base["startupOrder"];

	[ConfigurationProperty("sendingQueueSize", IsRequired = false, DefaultValue = 5)]
	public int SendingQueueSize => (int)base["sendingQueueSize"];

	[ConfigurationProperty("logFactory", IsRequired = false, DefaultValue = "")]
	public string LogFactory => (string)base["logFactory"];

	[ConfigurationProperty("listeners", IsRequired = false)]
	public ListenerConfigCollection Listeners => base["listeners"] as ListenerConfigCollection;

	IEnumerable<IListenerConfig> IServerConfig.Listeners => Listeners;

	[ConfigurationProperty("commandAssemblies", IsRequired = false)]
	public CommandAssemblyCollection CommandAssemblies => base["commandAssemblies"] as CommandAssemblyCollection;

	IEnumerable<ICommandAssemblyConfig> IServerConfig.CommandAssemblies => CommandAssemblies;

	public TConfig GetChildConfig<TConfig>(string childConfigName) where TConfig : ConfigurationElement, new()
	{
		return base.OptionElements.GetChildConfig<TConfig>(childConfigName);
	}

	protected override bool OnDeserializeUnrecognizedAttribute(string name, string value)
	{
		if (!"serviceName".Equals(name, StringComparison.OrdinalIgnoreCase))
		{
			return base.OnDeserializeUnrecognizedAttribute(name, value);
		}
		base["serverTypeName"] = value;
		return true;
	}

	[SpecialName]
	NameValueCollection IServerConfig.Options
	{
		get { return base.Options; }
	}

	[SpecialName]
	NameValueCollection IServerConfig.OptionElements
	{
		get { return base.OptionElements; }
		
	}

	[SpecialName]
	string IServerConfig.Name
	{
		get { return base.Name; }
		
	}
}
