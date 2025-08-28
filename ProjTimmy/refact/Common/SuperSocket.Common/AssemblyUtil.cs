using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization.Formatters.Binary;

namespace SuperSocket.Common;

public static class AssemblyUtil
{
	private static object[] m_EmptyObjectArray = new object[0];

	public static T CreateInstance<T>(string type)
	{
		return CreateInstance<T>(type, new object[0]);
	}

	public static T CreateInstance<T>(string type, object[] parameters)
	{
		Type type2 = null;
		T val = default(T);
		type2 = Type.GetType(type, throwOnError: true);
		if (type2 == null)
		{
			throw new Exception($"The type '{type}' was not found!");
		}
		object obj = Activator.CreateInstance(type2, parameters);
		return (T)obj;
	}

	public static IEnumerable<Type> GetImplementTypes<TBaseType>(this Assembly assembly)
	{
		return from t in assembly.GetExportedTypes()
			where t.IsSubclassOf(typeof(TBaseType)) && t.IsClass && !t.IsAbstract
			select t;
	}

	public static IEnumerable<TBaseInterface> GetImplementedObjectsByInterface<TBaseInterface>(this Assembly assembly) where TBaseInterface : class
	{
		return assembly.GetImplementedObjectsByInterface<TBaseInterface>(typeof(TBaseInterface));
	}

	public static IEnumerable<TBaseInterface> GetImplementedObjectsByInterface<TBaseInterface>(this Assembly assembly, Type targetType) where TBaseInterface : class
	{
		Type[] exportedTypes = assembly.GetExportedTypes();
		List<TBaseInterface> list = new List<TBaseInterface>();
		foreach (Type type in exportedTypes)
		{
			if (!type.IsAbstract && targetType.IsAssignableFrom(type))
			{
				list.Add((TBaseInterface)Activator.CreateInstance(type));
			}
		}
		return list;
	}

	public static T BinaryClone<T>(this T target)
	{
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		using MemoryStream memoryStream = new MemoryStream();
		binaryFormatter.Serialize(memoryStream, target);
		memoryStream.Position = 0L;
		return (T)binaryFormatter.Deserialize(memoryStream);
	}

	public static T CopyPropertiesTo<T>(this T source, T target)
	{
		PropertyInfo[] properties = source.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.GetProperty);
		Dictionary<string, PropertyInfo> dictionary = properties.ToDictionary((PropertyInfo p) => p.Name);
		PropertyInfo[] properties2 = target.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.GetProperty);
		foreach (PropertyInfo propertyInfo in properties2)
		{
			if (dictionary.TryGetValue(propertyInfo.Name, out var value) && !(value.PropertyType != propertyInfo.PropertyType) && value.PropertyType.IsSerializable)
			{
				propertyInfo.SetValue(target, value.GetValue(source, m_EmptyObjectArray), m_EmptyObjectArray);
			}
		}
		return target;
	}

	public static IEnumerable<Assembly> GetAssembliesFromString(string assemblyDef)
	{
		return GetAssembliesFromStrings(assemblyDef.Split(new char[2] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries));
	}

	public static IEnumerable<Assembly> GetAssembliesFromStrings(string[] assemblies)
	{
		List<Assembly> list = new List<Assembly>(assemblies.Length);
		foreach (string assemblyString in assemblies)
		{
			list.Add(Assembly.Load(assemblyString));
		}
		return list;
	}
}
