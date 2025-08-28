using System.Collections.Generic;
using System.Configuration;

namespace SuperWebSocket.Config;

[ConfigurationCollection(typeof(SubProtocolConfig))]
public class SubProtocolConfigCollection : ConfigurationElementCollection
{
	public override ConfigurationElementCollectionType CollectionType => ConfigurationElementCollectionType.BasicMap;

	protected override string ElementName => "protocol";

	protected override ConfigurationElement CreateNewElement()
	{
		return new SubProtocolConfig();
	}

	protected override object GetElementKey(ConfigurationElement element)
	{
		return ((SubProtocolConfig)element).Name;
	}

	public new IEnumerator<SubProtocolConfig> GetEnumerator()
	{
		int count = base.Count;
		for (int i = 0; i < count; i++)
		{
			yield return (SubProtocolConfig)BaseGet(i);
		}
	}
}
