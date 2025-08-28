using System.Collections;
using System.Collections.Generic;
using System.Configuration;

namespace SuperSocket.SocketBase.Config;

[ConfigurationCollection(typeof(TypeProvider))]
public class TypeProviderCollection : ConfigurationElementCollection, IEnumerable<ITypeProvider>, IEnumerable
{
	protected override ConfigurationElement CreateNewElement()
	{
		return new TypeProvider();
	}

	protected override object GetElementKey(ConfigurationElement element)
	{
		if (!(element is TypeProvider typeProvider))
		{
			return null;
		}
		return typeProvider.Name;
	}

	public new IEnumerator<ITypeProvider> GetEnumerator()
	{
		int count = base.Count;
		for (int i = 0; i < count; i++)
		{
			yield return (ITypeProvider)BaseGet(i);
		}
	}
}
