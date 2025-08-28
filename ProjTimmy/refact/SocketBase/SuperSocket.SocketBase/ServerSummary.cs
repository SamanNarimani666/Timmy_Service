using System;

namespace SuperSocket.SocketBase;

[Serializable]
public class ServerSummary
{
	public string Name { get; set; }

	public DateTime CollectedTime { get; set; }

	[Display("Started Time", Order = 0)]
	public DateTime? StartedTime { get; set; }

	[Display("Is Running", Order = 1)]
	public bool IsRunning { get; set; }

	[Display("Total Connections", Order = 2)]
	public int TotalConnections { get; set; }

	[Display("Maximum Allowed Connection Number", ShortName = "Max Allowed Connections", Order = 3)]
	public int MaxConnectionNumber { get; set; }

	[Display("Total Handled Requests", Format = "{0:N0}", Order = 4)]
	public long TotalHandledRequests { get; set; }

	[Display("Request Handling Speed (#/second)", Format = "{0:f0}", Order = 5)]
	public double RequestHandlingSpeed { get; set; }

	[Display("Listeners", Order = 6, OutputInPerfLog = false)]
	public ListenerInfo[] Listeners { get; set; }

	[Display("Avialable Sending Queue Items", Format = "{0:N0}", Order = 7)]
	public int AvialableSendingQueueItems { get; set; }

	[Display("Total Sending Queue Items", Format = "{0:N0}", Order = 8)]
	public int TotalSendingQueueItems { get; set; }
}
