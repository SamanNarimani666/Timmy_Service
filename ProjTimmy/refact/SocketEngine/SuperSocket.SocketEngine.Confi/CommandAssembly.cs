using System.Configuration;
using SuperSocket.SocketBase.Config;

namespace SuperSocket.SocketEngine.Configuration;

public class CommandAssembly : ConfigurationElement, ICommandAssemblyConfig
{
	[ConfigurationProperty("assembly", IsRequired = false)]
	public string Assembly => base["assembly"] as string;
}
