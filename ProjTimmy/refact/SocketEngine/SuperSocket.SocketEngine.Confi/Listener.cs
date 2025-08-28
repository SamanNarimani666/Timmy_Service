using System.Configuration;
using SuperSocket.SocketBase.Config;

namespace SuperSocket.SocketEngine.Configuration;

public class Listener : ConfigurationElement, IListenerConfig
{
	[ConfigurationProperty("ip", IsRequired = true)]
	public string Ip => base["ip"] as string;

	[ConfigurationProperty("port", IsRequired = true)]
	public int Port => (int)base["port"];

	[ConfigurationProperty("backlog", IsRequired = false, DefaultValue = 100)]
	public int Backlog => (int)base["backlog"];

	[ConfigurationProperty("security", IsRequired = false, DefaultValue = "None")]
	public string Security => (string)base["security"];
}
