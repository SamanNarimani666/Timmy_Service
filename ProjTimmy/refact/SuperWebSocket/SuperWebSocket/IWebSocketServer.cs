using SuperSocket.SocketBase;
using SuperWebSocket.Protocol;

namespace SuperWebSocket;

public interface IWebSocketServer : IAppServer, IWorkItem, ILoggerProvider
{
	IProtocolProcessor WebSocketProtocolProcessor { get; }

	bool ValidateHandshake(IWebSocketSession session, string origin);
}
