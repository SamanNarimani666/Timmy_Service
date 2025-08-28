using System;

namespace SuperSocket.SocketBase.Provider;

[Serializable]
public class ExportFactory
{
	private Type m_LoadedType;

	[NonSerialized]
	private object m_Instance;

	public string TypeName { get; set; }

	public ExportFactory()
	{
	}

	public ExportFactory(object instance)
	{
		m_Instance = instance;
	}

	public ExportFactory(string typeName)
	{
		TypeName = typeName;
	}

	public void EnsureInstance()
	{
		if (m_Instance == null)
		{
			m_Instance = CreateInstance();
		}
	}

	private object CreateInstance()
	{
		if (m_LoadedType == null)
		{
			m_LoadedType = Type.GetType(TypeName, throwOnError: true);
		}
		return Activator.CreateInstance(m_LoadedType);
	}

	public T CreateExport<T>()
	{
		if (m_Instance != null)
		{
			return (T)m_Instance;
		}
		return (T)CreateInstance();
	}
}
