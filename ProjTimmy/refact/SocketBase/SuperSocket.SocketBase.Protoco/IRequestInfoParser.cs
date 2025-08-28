namespace SuperSocket.SocketBase.Protocol;

public interface IRequestInfoParser<TRequestInfo> where TRequestInfo : IRequestInfo
{
	TRequestInfo ParseRequestInfo(string source);
}
