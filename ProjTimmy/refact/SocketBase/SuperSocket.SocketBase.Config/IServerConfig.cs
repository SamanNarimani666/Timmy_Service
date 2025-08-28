using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;

namespace SuperSocket.SocketBase.Config;

public interface IServerConfig
{
	string ServerTypeName { get; }

	string ServerType { get; }

	string ReceiveFilterFactory { get; }

	string Ip { get; }

	int Port { get; }

	NameValueCollection Options { get; }

	NameValueCollection OptionElements { get; }

	bool Disabled { get; }

	string Name { get; }

	SocketMode Mode { get; }

	int SendTimeOut { get; }

	int MaxConnectionNumber { get; }

	int ReceiveBufferSize { get; }

	int SendBufferSize { get; }

	bool SyncSend { get; }

	bool LogCommand { get; }

	bool ClearIdleSession { get; }

	int ClearIdleSessionInterval { get; }

	int IdleSessionTimeOut { get; }

	ICertificateConfig Certificate { get; }

	string Security { get; }

	int MaxRequestLength { get; }

	bool DisableSessionSnapshot { get; }

	int SessionSnapshotInterval { get; }

	string ConnectionFilter { get; }

	string CommandLoader { get; }

	int KeepAliveTime { get; }

	int KeepAliveInterval { get; }

	int ListenBacklog { get; }

	int StartupOrder { get; }

	IEnumerable<IListenerConfig> Listeners { get; }

	string LogFactory { get; }

	int SendingQueueSize { get; }

	bool LogBasicSessionActivity { get; }

	bool LogAllSocketException { get; }

	IEnumerable<ICommandAssemblyConfig> CommandAssemblies { get; }

	TConfig GetChildConfig<TConfig>(string childConfigName) where TConfig : ConfigurationElement, new();
}
