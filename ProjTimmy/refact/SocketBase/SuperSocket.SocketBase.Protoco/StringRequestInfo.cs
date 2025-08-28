namespace SuperSocket.SocketBase.Protocol;

public class StringRequestInfo : RequestInfo<string>
{
	public string[] Parameters { get; private set; }

	public string this[int index] => Parameters[index];

	public StringRequestInfo(string key, string body, string[] parameters)
		: base(key, body)
	{
		Parameters = parameters;
	}

	public string GetFirstParam()
	{
		if (Parameters.Length > 0)
		{
			return Parameters[0];
		}
		return string.Empty;
	}
}
