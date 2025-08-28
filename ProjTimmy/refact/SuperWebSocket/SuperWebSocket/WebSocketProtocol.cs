using System.Net;
using SuperSocket.SocketBase;
using SuperSocket.SocketBase.Protocol;
using SuperWebSocket.Protocol;

namespace SuperWebSocket;

public class WebSocketProtocol : IReceiveFilterFactory<IWebSocketFragment>, IReceiveFilterFactory
{
	public IReceiveFilter<IWebSocketFragment> CreateFilter(IAppServer appServer, IAppSession appSession, IPEndPoint remoteEndPoint)
	{
		return new WebSocketHeaderReceiveFilter((IWebSocketSession)appSession);
	}
}
