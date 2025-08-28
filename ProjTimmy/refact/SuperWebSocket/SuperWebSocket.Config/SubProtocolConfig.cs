using System.Configuration;
using SuperSocket.Common;

namespace SuperWebSocket.Config;

public class SubProtocolConfig : ConfigurationElementBase
{
	[ConfigurationProperty("type", IsRequired = false)]
	public string Type => (string)base["type"];

	[ConfigurationProperty("commands")]
	public CommandConfigCollection Commands => base["commands"] as CommandConfigCollection;

	public SubProtocolConfig()
		: base(nameRequired: false)
	{
	}
}
