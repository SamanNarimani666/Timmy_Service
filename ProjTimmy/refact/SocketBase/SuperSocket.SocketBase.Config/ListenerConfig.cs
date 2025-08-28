using System;

namespace SuperSocket.SocketBase.Config;

[Serializable]
public class ListenerConfig : IListenerConfig
{
	public string Ip { get; set; }

	public int Port { get; set; }

	public int Backlog { get; set; }

	public string Security { get; set; }

	public ListenerConfig()
	{
		Backlog = 100;
	}
}
