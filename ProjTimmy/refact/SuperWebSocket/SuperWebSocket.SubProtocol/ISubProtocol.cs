using SuperSocket.SocketBase;
using SuperSocket.SocketBase.Logging;
using SuperSocket.SocketBase.Protocol;
using SuperWebSocket.Config;

namespace SuperWebSocket.SubProtocol;

public interface ISubProtocol<TWebSocketSession> where TWebSocketSession : WebSocketSession<TWebSocketSession>, new()
{
	string Name { get; }

	IRequestInfoParser<SubRequestInfo> SubRequestParser { get; }

	bool Initialize(IAppServer appServer, SubProtocolConfig protocolConfig, ILog logger);

	bool TryGetCommand(string name, out ISubCommand<TWebSocketSession> command);
}
