using System;

namespace SuperSocket.Common;

public static class StringExtension
{
	public static int ToInt32(this string source)
	{
		return source.ToInt32(0);
	}

	public static int ToInt32(this string source, int defaultValue)
	{
		if (string.IsNullOrEmpty(source))
		{
			return defaultValue;
		}
		if (!int.TryParse(source, out var result))
		{
			return defaultValue;
		}
		return result;
	}

	public static long ToLong(this string source)
	{
		return source.ToLong(0L);
	}

	public static long ToLong(this string source, long defaultValue)
	{
		if (string.IsNullOrEmpty(source))
		{
			return defaultValue;
		}
		if (!long.TryParse(source, out var result))
		{
			return defaultValue;
		}
		return result;
	}

	public static short ToShort(this string source)
	{
		return source.ToShort(0);
	}

	public static short ToShort(this string source, short defaultValue)
	{
		if (string.IsNullOrEmpty(source))
		{
			return defaultValue;
		}
		if (!short.TryParse(source, out var result))
		{
			return defaultValue;
		}
		return result;
	}

	public static decimal ToDecimal(this string source)
	{
		return source.ToDecimal(0m);
	}

	public static decimal ToDecimal(this string source, decimal defaultValue)
	{
		if (string.IsNullOrEmpty(source))
		{
			return defaultValue;
		}
		if (!decimal.TryParse(source, out var result))
		{
			return defaultValue;
		}
		return result;
	}

	public static DateTime ToDateTime(this string source)
	{
		return source.ToDateTime(DateTime.MinValue);
	}

	public static DateTime ToDateTime(this string source, DateTime defaultValue)
	{
		if (string.IsNullOrEmpty(source))
		{
			return defaultValue;
		}
		if (!DateTime.TryParse(source, out var result))
		{
			return defaultValue;
		}
		return result;
	}

	public static bool ToBoolean(this string source)
	{
		return source.ToBoolean(defaultValue: false);
	}

	public static bool ToBoolean(this string source, bool defaultValue)
	{
		if (string.IsNullOrEmpty(source))
		{
			return defaultValue;
		}
		if (!bool.TryParse(source, out var result))
		{
			return defaultValue;
		}
		return result;
	}

	public static bool TryParseEnum<T>(this string value, bool ignoreCase, out T enumValue) where T : struct
	{
		return Enum.TryParse<T>(value, ignoreCase, out enumValue);
	}
}
