using SuperSocket.SocketBase.Command;

namespace SuperWebSocket.SubProtocol;

public interface ISubCommand<TWebSocketSession> : ICommand where TWebSocketSession : WebSocketSession<TWebSocketSession>, new()
{
	void ExecuteCommand(TWebSocketSession session, SubRequestInfo requestInfo);
}
