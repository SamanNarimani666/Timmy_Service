using System.Collections.Generic;

namespace SuperSocket.Common;

public static class DictionaryExtension
{
	public static T GetValue<T>(this IDictionary<object, object> dictionary, object key) where T : new()
	{
		return dictionary.GetValue(key, default(T));
	}

	public static T GetValue<T>(this IDictionary<object, object> dictionary, object key, T defaultValue)
	{
		if (!dictionary.TryGetValue(key, out var value))
		{
			return defaultValue;
		}
		return (T)value;
	}
}
