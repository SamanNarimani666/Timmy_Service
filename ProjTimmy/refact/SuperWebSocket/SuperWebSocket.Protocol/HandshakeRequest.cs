using SuperSocket.SocketBase.Protocol;

namespace SuperWebSocket.Protocol;

internal class HandshakeRequest : IWebSocketFragment, IRequestInfo
{
	public string Key => "-1";
}
