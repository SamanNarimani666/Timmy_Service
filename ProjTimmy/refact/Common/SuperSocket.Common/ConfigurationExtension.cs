using System;
using System.Collections.Specialized;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Xml;

namespace SuperSocket.Common;

public static class ConfigurationExtension
{
	public static string GetValue(this NameValueCollection collection, string key)
	{
		return collection.GetValue(key, string.Empty);
	}

	public static string GetValue(this NameValueCollection collection, string key, string defaultValue)
	{
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentNullException("key");
		}
		if (collection == null)
		{
			return defaultValue;
		}
		string text = collection[key];
		if (text == null)
		{
			return defaultValue;
		}
		return text;
	}

	public static void Deserialize<TElement>(this TElement section, XmlReader reader) where TElement : ConfigurationElement
	{
		if (section is ConfigurationElementCollection)
		{
			Type type = section.GetType();
			if (type.GetCustomAttributes(typeof(ConfigurationCollectionAttribute), inherit: true).FirstOrDefault() is ConfigurationCollectionAttribute configurationCollectionAttribute)
			{
				PropertyInfo property = type.GetProperty("AddElementName", BindingFlags.Instance | BindingFlags.NonPublic);
				property.SetValue(section, configurationCollectionAttribute.AddItemName, null);
				property = type.GetProperty("RemoveElementName", BindingFlags.Instance | BindingFlags.NonPublic);
				property.SetValue(section, configurationCollectionAttribute.RemoveItemName, null);
				property = type.GetProperty("ClearElementName", BindingFlags.Instance | BindingFlags.NonPublic);
				property.SetValue(section, configurationCollectionAttribute.ClearItemsName, null);
			}
		}
		MethodInfo method = typeof(TElement).GetMethod("DeserializeElement", BindingFlags.Instance | BindingFlags.NonPublic);
		method.Invoke(section, new object[2] { reader, false });
	}

	public static TConfig GetChildConfig<TConfig>(this NameValueCollection childElements, string childConfigName) where TConfig : ConfigurationElement, new()
	{
		string value = childElements.GetValue(childConfigName, string.Empty);
		if (string.IsNullOrEmpty(value))
		{
			return null;
		}
		XmlReader xmlReader = new XmlTextReader(new StringReader(value));
		TConfig val = new TConfig();
		xmlReader.Read();
		val.Deserialize(xmlReader);
		return val;
	}

	public static string GetConfigSource(this ConfigurationElement config)
	{
		string source = config.ElementInformation.Source;
		if (!string.IsNullOrEmpty(source) || !Platform.IsMono)
		{
			return source;
		}
		PropertyInfo property = typeof(ConfigurationElement).GetProperty("Configuration", BindingFlags.Instance | BindingFlags.NonPublic);
		if (property == null)
		{
			return string.Empty;
		}
		Configuration configuration = (Configuration)property.GetValue(config, new object[0]);
		return configuration.FilePath;
	}
}
