namespace SuperSocket.SocketBase.Protocol;

public class RequestInfo<TRequestBody> : IRequestInfo<TRequestBody>, IRequestInfo
{
	public string Key { get; private set; }

	public TRequestBody Body { get; private set; }

	protected RequestInfo()
	{
	}

	public RequestInfo(string key, TRequestBody body)
	{
		Initialize(key, body);
	}

	protected void Initialize(string key, TRequestBody body)
	{
		Key = key;
		Body = body;
	}
}
public class RequestInfo<TRequestHeader, TRequestBody> : RequestInfo<TRequestBody>, IRequestInfo<TRequestHeader, TRequestBody>, IRequestInfo<TRequestBody>, IRequestInfo
{
	public TRequestHeader Header { get; private set; }

	public RequestInfo()
	{
	}

	public RequestInfo(string key, TRequestHeader header, TRequestBody body)
		: base(key, body)
	{
		Header = header;
	}

	public void Initialize(string key, TRequestHeader header, TRequestBody body)
	{
		Initialize(key, body);
		Header = header;
	}
}
