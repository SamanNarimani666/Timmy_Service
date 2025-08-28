using SuperSocket.SocketBase.Protocol;

namespace SuperWebSocket.SubProtocol;

public interface ISubRequestInfo : IRequestInfo
{
	string Token { get; }
}
