using System;

namespace SuperSocket.SocketBase.Provider;

[Serializable]
public class ProviderFactoryInfo
{
	public ProviderKey Key { get; set; }

	public string Name { get; set; }

	public ExportFactory ExportFactory { get; set; }

	public ProviderFactoryInfo()
	{
	}

	public ProviderFactoryInfo(ProviderKey key, string name, object instance)
	{
		Key = key;
		Name = name;
		ExportFactory = new ExportFactory(instance);
	}

	public ProviderFactoryInfo(ProviderKey key, string name, string typeName)
	{
		Key = key;
		Name = name;
		ExportFactory = new ExportFactory(typeName);
	}

	public ProviderFactoryInfo(ProviderKey key, string name, Type type)
		: this(key, name, type.AssemblyQualifiedName)
	{
	}
}
