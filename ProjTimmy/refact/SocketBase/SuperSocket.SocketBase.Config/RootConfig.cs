using System;
using System.Collections.Specialized;
using System.Configuration;
using System.Threading;
using SuperSocket.Common;

namespace SuperSocket.SocketBase.Config;

[Serializable]
public class RootConfig : IRootConfig
{
	public int MaxWorkingThreads { get; set; }

	public int MinWorkingThreads { get; set; }

	public int MaxCompletionPortThreads { get; set; }

	public int MinCompletionPortThreads { get; set; }

	public int PerformanceDataCollectInterval { get; set; }

	public bool DisablePerformanceDataCollector { get; set; }

	public IsolationMode Isolation { get; set; }

	public string LogFactory { get; set; }

	public NameValueCollection OptionElements { get; set; }

	public RootConfig(IRootConfig rootConfig)
	{
		rootConfig.CopyPropertiesTo(this);
		OptionElements = rootConfig.OptionElements;
	}

	public RootConfig()
	{
		ThreadPool.GetMaxThreads(out var workerThreads, out var completionPortThreads);
		MaxWorkingThreads = workerThreads;
		MaxCompletionPortThreads = completionPortThreads;
		ThreadPool.GetMinThreads(out var workerThreads2, out var completionPortThreads2);
		MinWorkingThreads = workerThreads2;
		MinCompletionPortThreads = completionPortThreads2;
		PerformanceDataCollectInterval = 60;
		Isolation = IsolationMode.None;
	}

	public virtual TConfig GetChildConfig<TConfig>(string childConfigName) where TConfig : ConfigurationElement, new()
	{
		return OptionElements.GetChildConfig<TConfig>(childConfigName);
	}
}
