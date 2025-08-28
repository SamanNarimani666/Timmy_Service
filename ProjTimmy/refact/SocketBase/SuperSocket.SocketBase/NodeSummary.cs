using System;

namespace SuperSocket.SocketBase;

[Serializable]
public class NodeSummary
{
	[Display(Name = "CPU Usage", Format = "{0:0.00}%", Order = 0)]
	public double CpuUsage { get; set; }

	[Display(Name = "Physical Memory Usage", Format = "{0:N}", Order = 1)]
	public long WorkingSet { get; set; }

	[Display(Name = "Total Thread Count", Order = 2)]
	public int TotalThreadCount { get; set; }

	[Display(Name = "Available Working Threads", Order = 3)]
	public int AvailableWorkingThreads { get; set; }

	[Display(Name = "Available Completion Port Threads", Order = 4)]
	public int AvailableCompletionPortThreads { get; set; }

	[Display(Name = "Maximum Working Threads", Order = 5)]
	public int MaxWorkingThreads { get; set; }

	[Display(Name = "Maximum Completion Port Threads", Order = 6)]
	public int MaxCompletionPortThreads { get; set; }
}
