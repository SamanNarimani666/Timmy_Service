using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Linq;
using SuperSocket.Common;

namespace SuperSocket.SocketBase.Config;

[Serializable]
public class ServerConfig : IServerConfig
{
	public const int DefaultReceiveBufferSize = 4096;

	public const int DefaultMaxConnectionNumber = 100;

	public const int DefaultSendingQueueSize = 5;

	public const int DefaultMaxRequestLength = 1024;

	public string ServerTypeName { get; set; }

	public string ServerType { get; set; }

	public string ReceiveFilterFactory { get; set; }

	public string Ip { get; set; }

	public int Port { get; set; }

	public NameValueCollection Options { get; set; }

	public NameValueCollection OptionElements { get; set; }

	public bool Disabled { get; set; }

	public string Name { get; set; }

	public SocketMode Mode { get; set; }

	public int SendTimeOut { get; set; }

	public int MaxConnectionNumber { get; set; }

	public int ReceiveBufferSize { get; set; }

	public int SendBufferSize { get; set; }

	public bool SyncSend { get; set; }

	public bool LogCommand { get; set; }

	public bool ClearIdleSession { get; set; }

	public int ClearIdleSessionInterval { get; set; }

	public int IdleSessionTimeOut { get; set; }

	public ICertificateConfig Certificate { get; set; }

	public string Security { get; set; }

	public int MaxRequestLength { get; set; }

	public bool DisableSessionSnapshot { get; set; }

	public int SessionSnapshotInterval { get; set; }

	public string ConnectionFilter { get; set; }

	public string CommandLoader { get; set; }

	public int KeepAliveTime { get; set; }

	public int KeepAliveInterval { get; set; }

	public int ListenBacklog { get; set; }

	public int StartupOrder { get; set; }

	public IEnumerable<IListenerConfig> Listeners { get; set; }

	public string LogFactory { get; set; }

	public int SendingQueueSize { get; set; }

	public bool LogBasicSessionActivity { get; set; }

	public bool LogAllSocketException { get; set; }

	public IEnumerable<ICommandAssemblyConfig> CommandAssemblies { get; set; }

	public ServerConfig(IServerConfig serverConfig)
	{
		serverConfig.CopyPropertiesTo(this);
		Options = serverConfig.Options;
		OptionElements = serverConfig.OptionElements;
		if (serverConfig.Certificate != null)
		{
			Certificate = serverConfig.Certificate.CopyPropertiesTo(new CertificateConfig());
		}
		if (serverConfig.Listeners != null && serverConfig.Listeners.Any())
		{
			Listeners = serverConfig.Listeners.Select((IListenerConfig l) => l.CopyPropertiesTo(new ListenerConfig()));
		}
		if (serverConfig.CommandAssemblies != null && serverConfig.CommandAssemblies.Any())
		{
			CommandAssemblies = serverConfig.CommandAssemblies.Select((ICommandAssemblyConfig c) => c.CopyPropertiesTo(new CommandAssemblyConfig()));
		}
	}

	public ServerConfig()
	{
		Security = "None";
		MaxConnectionNumber = 100;
		Mode = SocketMode.Tcp;
		MaxRequestLength = 1024;
		KeepAliveTime = 600;
		KeepAliveInterval = 60;
		ListenBacklog = 100;
		ReceiveBufferSize = 4096;
		SendingQueueSize = 5;
	}

	public virtual TConfig GetChildConfig<TConfig>(string childConfigName) where TConfig : ConfigurationElement, new()
	{
		return OptionElements.GetChildConfig<TConfig>(childConfigName);
	}
}
