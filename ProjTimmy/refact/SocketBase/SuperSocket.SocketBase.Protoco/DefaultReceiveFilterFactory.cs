using System.Net;

namespace SuperSocket.SocketBase.Protocol;

public class DefaultReceiveFilterFactory<TReceiveFilter, TRequestInfo> : IReceiveFilterFactory<TRequestInfo>, IReceiveFilterFactory where TReceiveFilter : IReceiveFilter<TRequestInfo>, new()where TRequestInfo : IRequestInfo
{
	public virtual IReceiveFilter<TRequestInfo> CreateFilter(IAppServer appServer, IAppSession appSession, IPEndPoint remoteEndPoint)
	{
		return new TReceiveFilter();
	}
}
