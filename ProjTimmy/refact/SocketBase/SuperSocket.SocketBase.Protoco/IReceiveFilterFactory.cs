using System.Net;

namespace SuperSocket.SocketBase.Protocol;

public interface IReceiveFilterFactory
{
}
public interface IReceiveFilterFactory<TRequestInfo> : IReceiveFilterFactory where TRequestInfo : IRequestInfo
{
	IReceiveFilter<TRequestInfo> CreateFilter(IAppServer appServer, IAppSession appSession, IPEndPoint remoteEndPoint);
}
