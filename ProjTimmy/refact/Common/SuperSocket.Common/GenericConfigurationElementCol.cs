using System.Collections;
using System.Collections.Generic;
using System.Configuration;

namespace SuperSocket.Common;

public class GenericConfigurationElementCollectionBase<TConfigElement, TConfigInterface> : ConfigurationElementCollection, IEnumerable<TConfigInterface>, IEnumerable where TConfigElement : ConfigurationElement, TConfigInterface, new()
{
	public TConfigElement this[int index]
	{
		get
		{
			return (TConfigElement)BaseGet(index);
		}
		set
		{
			if (BaseGet(index) != null)
			{
				BaseRemoveAt(index);
			}
			BaseAdd(index, value);
		}
	}

	protected override ConfigurationElement CreateNewElement()
	{
		return new TConfigElement();
	}

	protected override object GetElementKey(ConfigurationElement element)
	{
		return element;
	}

	public new IEnumerator<TConfigInterface> GetEnumerator()
	{
		int count = base.Count;
		for (int i = 0; i < count; i++)
		{
			yield return (TConfigInterface)(TConfigElement)BaseGet(i);
		}
	}
}
public class GenericConfigurationElementCollection<TConfigElement, TConfigInterface> : GenericConfigurationElementCollectionBase<TConfigElement, TConfigInterface>, IEnumerable<TConfigInterface>, IEnumerable where TConfigElement : ConfigurationElementBase, TConfigInterface, new()
{
	protected override object GetElementKey(ConfigurationElement element)
	{
		TConfigElement val = (TConfigElement)element;
		return val.Name;
	}
}
