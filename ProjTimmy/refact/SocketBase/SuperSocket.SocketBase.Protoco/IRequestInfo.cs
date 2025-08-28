namespace SuperSocket.SocketBase.Protocol;

public interface IRequestInfo
{
	string Key { get; }
}
public interface IRequestInfo<TRequestBody> : IRequestInfo
{
	TRequestBody Body { get; }
}
public interface IRequestInfo<TRequestHeader, TRequestBody> : IRequestInfo<TRequestBody>, IRequestInfo
{
	TRequestHeader Header { get; }
}
