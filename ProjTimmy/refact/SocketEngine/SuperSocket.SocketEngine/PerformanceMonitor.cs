using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using SuperSocket.Common;
using SuperSocket.SocketBase;
using SuperSocket.SocketBase.Config;
using SuperSocket.SocketBase.Logging;

namespace SuperSocket.SocketEngine;

internal class PerformanceMonitor : IDisposable
{
	private Timer m_PerformanceTimer;

	private int m_TimerInterval;

	private ILog m_PerfLog;

	private PerformanceCounter m_CpuUsagePC;

	private PerformanceCounter m_ThreadCountPC;

	private PerformanceCounter m_WorkingSetPC;

	private int m_CpuCores = 1;

	private IWorkItem[] m_AppServers;

	private Dictionary<Type, List<KeyValuePair<PropertyInfo, DisplayAttribute>>> m_SummaryMetadataDict = new Dictionary<Type, List<KeyValuePair<PropertyInfo, DisplayAttribute>>>();

	private static readonly object[] m_ParaArray = new object[0];

	public PerformanceMonitor(IRootConfig config, IEnumerable<IWorkItem> appServers, ILogFactory logFactory)
	{
		m_PerfLog = logFactory.GetLog("Performance");
		m_AppServers = appServers.ToArray();
		Process currentProcess = Process.GetCurrentProcess();
		m_CpuCores = Environment.ProcessorCount;
		string instanceName = ((Environment.OSVersion.Platform == PlatformID.Unix || Environment.OSVersion.Platform == PlatformID.MacOSX || Platform.IsMono) ? $"{currentProcess.Id}/{currentProcess.ProcessName}" : GetPerformanceCounterInstanceName(currentProcess));
		SetupPerformanceCounters(instanceName);
		m_TimerInterval = config.PerformanceDataCollectInterval * 1000;
		m_PerformanceTimer = new Timer(OnPerformanceTimerCallback);
	}

	private void SetupPerformanceCounters(string instanceName)
	{
		m_CpuUsagePC = new PerformanceCounter("Process", "% Processor Time", instanceName);
		m_ThreadCountPC = new PerformanceCounter("Process", "Thread Count", instanceName);
		m_WorkingSetPC = new PerformanceCounter("Process", "Working Set", instanceName);
	}

	private static string GetPerformanceCounterInstanceName(Process process)
	{
		int id = process.Id;
		PerformanceCounterCategory performanceCounterCategory = new PerformanceCounterCategory("Process");
		string[] instanceNames = performanceCounterCategory.GetInstanceNames();
		string[] array = instanceNames;
		foreach (string text in array)
		{
			if (!text.StartsWith(process.ProcessName, StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			using PerformanceCounter performanceCounter = new PerformanceCounter("Process", "ID Process", text, readOnly: true);
			if ((int)performanceCounter.RawValue == id)
			{
				return text;
			}
		}
		return process.ProcessName;
	}

	public void Start()
	{
		m_PerformanceTimer.Change(0, m_TimerInterval);
	}

	public void Stop()
	{
		m_PerformanceTimer.Change(-1, -1);
	}

	private List<KeyValuePair<PropertyInfo, DisplayAttribute>> GetSummaryTypeMetatdata(Type summaryType)
	{
		if (m_SummaryMetadataDict.TryGetValue(summaryType, out var value))
		{
			return value;
		}
		value = new List<KeyValuePair<PropertyInfo, DisplayAttribute>>();
		PropertyInfo[] properties = summaryType.GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (propertyInfo.GetCustomAttributes(inherit: false).FirstOrDefault() is DisplayAttribute displayAttribute && displayAttribute.OutputInPerfLog)
			{
				value.Add(new KeyValuePair<PropertyInfo, DisplayAttribute>(propertyInfo, displayAttribute));
			}
		}
		m_SummaryMetadataDict.Add(summaryType, value.OrderBy((KeyValuePair<PropertyInfo, DisplayAttribute> s) => s.Value.Order).ToList());
		return value;
	}

	private void OnPerformanceTimerCallback(object state)
	{
		ThreadPool.GetAvailableThreads(out var workerThreads, out var completionPortThreads);
		ThreadPool.GetMaxThreads(out var workerThreads2, out var completionPortThreads2);
		NodeSummary nodeSummary = null;
		bool flag = false;
		while (true)
		{
			try
			{
				NodeSummary nodeSummary2 = new NodeSummary();
				nodeSummary2.AvailableWorkingThreads = workerThreads;
				nodeSummary2.AvailableCompletionPortThreads = completionPortThreads;
				nodeSummary2.MaxCompletionPortThreads = completionPortThreads2;
				nodeSummary2.MaxWorkingThreads = workerThreads2;
				nodeSummary2.CpuUsage = m_CpuUsagePC.NextValue() / (float)m_CpuCores;
				nodeSummary2.TotalThreadCount = (int)m_ThreadCountPC.NextValue();
				nodeSummary2.WorkingSet = (long)m_WorkingSetPC.NextValue();
				nodeSummary = nodeSummary2;
			}
			catch (InvalidOperationException ex)
			{
				if (flag)
				{
					throw ex;
				}
				if (Environment.OSVersion.Platform == PlatformID.Unix || Environment.OSVersion.Platform == PlatformID.MacOSX || Platform.IsMono)
				{
					throw ex;
				}
				string performanceCounterInstanceName = GetPerformanceCounterInstanceName(Process.GetCurrentProcess());
				SetupPerformanceCounters(performanceCounterInstanceName);
				flag = true;
				continue;
			}
			break;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("---------------------------------------------------");
		stringBuilder.AppendLine(string.Format("CPU Usage: {0}%, Physical Memory Usage: {1:N}, Total Thread Count: {2}", nodeSummary.CpuUsage.ToString("0.00"), nodeSummary.WorkingSet, nodeSummary.TotalThreadCount));
		stringBuilder.AppendLine($"AvailableWorkingThreads: {nodeSummary.AvailableWorkingThreads}, AvailableCompletionPortThreads: {nodeSummary.AvailableCompletionPortThreads}");
		stringBuilder.AppendLine($"MaxWorkingThreads: {nodeSummary.MaxWorkingThreads}, MaxCompletionPortThreads: {nodeSummary.MaxCompletionPortThreads}");
		for (int i = 0; i < m_AppServers.Length; i++)
		{
			IWorkItem workItem = m_AppServers[i];
			ServerSummary serverSummary = workItem.CollectServerSummary(nodeSummary);
			List<KeyValuePair<PropertyInfo, DisplayAttribute>> summaryTypeMetatdata = GetSummaryTypeMetatdata(serverSummary.GetType());
			stringBuilder.AppendLine($"{workItem.Name} ----------------------------------");
			for (int j = 0; j < summaryTypeMetatdata.Count; j++)
			{
				KeyValuePair<PropertyInfo, DisplayAttribute> keyValuePair = summaryTypeMetatdata[j];
				if (!string.IsNullOrEmpty(keyValuePair.Value.Format))
				{
					stringBuilder.AppendLine($"{keyValuePair.Value.Name}: {string.Format(keyValuePair.Value.Format, keyValuePair.Key.GetValue(serverSummary, m_ParaArray))}");
				}
				else
				{
					stringBuilder.AppendLine($"{keyValuePair.Value.Name}: {keyValuePair.Key.GetValue(serverSummary, m_ParaArray)}");
				}
			}
		}
		m_PerfLog.Info(stringBuilder.ToString());
	}

	public void Dispose()
	{
		if (m_PerformanceTimer != null)
		{
			m_PerformanceTimer.Dispose();
			m_PerformanceTimer = null;
		}
		if (m_CpuUsagePC != null)
		{
			m_CpuUsagePC.Close();
			m_CpuUsagePC = null;
		}
		if (m_ThreadCountPC != null)
		{
			m_ThreadCountPC.Close();
			m_ThreadCountPC = null;
		}
		if (m_WorkingSetPC != null)
		{
			m_WorkingSetPC.Close();
			m_WorkingSetPC = null;
		}
	}
}
