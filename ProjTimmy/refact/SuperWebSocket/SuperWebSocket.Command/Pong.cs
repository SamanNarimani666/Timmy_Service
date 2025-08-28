using SuperWebSocket.Protocol;

namespace SuperWebSocket.Command;

internal class Pong<TWebSocketSession> : FragmentCommand<TWebSocketSession> where TWebSocketSession : WebSocketSession<TWebSocketSession>, new()
{
	public override string Name => "10";

	public override void ExecuteCommand(TWebSocketSession session, IWebSocketFragment requestInfo)
	{
		WebSocketDataFrame frame = requestInfo as WebSocketDataFrame;
		if (!CheckControlFrame(frame))
		{
			session.Close();
		}
	}
}
