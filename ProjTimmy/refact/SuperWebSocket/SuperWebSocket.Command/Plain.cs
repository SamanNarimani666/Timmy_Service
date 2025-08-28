using SuperSocket.SocketBase.Command;
using SuperWebSocket.Protocol;

namespace SuperWebSocket.Command;

internal class Plain<TWebSocketSession> : CommandBase<TWebSocketSession, IWebSocketFragment> where TWebSocketSession : WebSocketSession<TWebSocketSession>, new()
{
	public override string Name => "-2";

	public override void ExecuteCommand(TWebSocketSession session, IWebSocketFragment requestInfo)
	{
		PlainFragment plainFragment = requestInfo as PlainFragment;
		session.AppServer.OnNewMessageReceived(session, plainFragment.Message);
	}
}
