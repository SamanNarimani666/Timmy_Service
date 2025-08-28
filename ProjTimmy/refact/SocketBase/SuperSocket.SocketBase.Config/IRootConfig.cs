using System.Collections.Specialized;
using System.Configuration;

namespace SuperSocket.SocketBase.Config;

public interface IRootConfig
{
	int MaxWorkingThreads { get; }

	int MinWorkingThreads { get; }

	int MaxCompletionPortThreads { get; }

	int MinCompletionPortThreads { get; }

	bool DisablePerformanceDataCollector { get; }

	int PerformanceDataCollectInterval { get; }

	string LogFactory { get; }

	IsolationMode Isolation { get; }

	NameValueCollection OptionElements { get; }

	TConfig GetChildConfig<TConfig>(string childConfigName) where TConfig : ConfigurationElement, new();
}
