using System;
using System.Collections.Specialized;
using System.Configuration;
using System.Xml;

namespace SuperSocket.Common;

[Serializable]
public class ConfigurationElementBase : ConfigurationElement
{
	private bool m_NameRequired;

	[ConfigurationProperty("name")]
	public string Name => base["name"] as string;

	public NameValueCollection Options { get; private set; }

	public NameValueCollection OptionElements { get; private set; }

	public ConfigurationElementBase()
		: this(nameRequired: true)
	{
	}

	public ConfigurationElementBase(bool nameRequired)
	{
		m_NameRequired = nameRequired;
		Options = new NameValueCollection();
	}

	protected override void DeserializeElement(XmlReader reader, bool serializeCollectionKey)
	{
		base.DeserializeElement(reader, serializeCollectionKey);
		if (m_NameRequired && string.IsNullOrEmpty(Name))
		{
			throw new ConfigurationErrorsException("Required attribute 'name' not found.");
		}
	}

	protected override bool OnDeserializeUnrecognizedAttribute(string name, string value)
	{
		Options.Add(name, value);
		return true;
	}

	protected override bool OnDeserializeUnrecognizedElement(string elementName, XmlReader reader)
	{
		if (OptionElements == null)
		{
			OptionElements = new NameValueCollection();
		}
		OptionElements.Add(elementName, reader.ReadOuterXml());
		return true;
	}
}
