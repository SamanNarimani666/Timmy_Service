using System.Configuration;

namespace SuperSocket.SocketBase.Config;

public class TypeProvider : ConfigurationElement, ITypeProvider
{
	[ConfigurationProperty("name", IsRequired = true)]
	public string Name { get; set; }
    

	[ConfigurationProperty("type", IsRequired = true)]
	public string Type { get; set; }
}
