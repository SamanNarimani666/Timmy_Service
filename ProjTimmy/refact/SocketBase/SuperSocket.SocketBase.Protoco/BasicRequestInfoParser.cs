using System;

namespace SuperSocket.SocketBase.Protocol;

public class BasicRequestInfoParser : IRequestInfoParser<StringRequestInfo>
{
	private const string m_OneSpace = " ";

	private readonly string m_Spliter;

	private readonly string[] m_ParameterSpliters;

	public static readonly BasicRequestInfoParser DefaultInstance = new BasicRequestInfoParser();

	public BasicRequestInfoParser()
		: this(" ", " ")
	{
	}

	public BasicRequestInfoParser(string spliter, string parameterSpliter)
	{
		m_Spliter = spliter;
		m_ParameterSpliters = new string[1] { parameterSpliter };
	}

	public StringRequestInfo ParseRequestInfo(string source)
	{
		int num = source.IndexOf(m_Spliter);
		string empty = string.Empty;
		string text = string.Empty;
		if (num > 0)
		{
			empty = source.Substring(0, num);
			text = source.Substring(num + 1);
		}
		else
		{
			empty = source;
		}
		return new StringRequestInfo(empty, text, text.Split(m_ParameterSpliters, StringSplitOptions.RemoveEmptyEntries));
	}
}
