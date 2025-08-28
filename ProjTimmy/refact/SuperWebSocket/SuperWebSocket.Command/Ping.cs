using SuperWebSocket.Protocol;

namespace SuperWebSocket.Command;

internal class Ping<TWebSocketSession> : FragmentCommand<TWebSocketSession> where TWebSocketSession : WebSocketSession<TWebSocketSession>, new()
{
	public override string Name => "9";

	public override void ExecuteCommand(TWebSocketSession session, IWebSocketFragment requestInfo)
	{
		WebSocketDataFrame frame = requestInfo as WebSocketDataFrame;
		if (!CheckControlFrame(frame))
		{
			session.Close();
			return;
		}
		byte[] webSocketData = GetWebSocketData(frame);
		session.ProtocolProcessor.SendPong(session, webSocketData);
	}
}
