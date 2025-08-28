using SuperWebSocket.Protocol;

namespace SuperWebSocket.Command;

internal class Text<TWebSocketSession> : FragmentCommand<TWebSocketSession> where TWebSocketSession : WebSocketSession<TWebSocketSession>, new()
{
	public override string Name => "1";

	public override void ExecuteCommand(TWebSocketSession session, IWebSocketFragment requestInfo)
	{
		WebSocketDataFrame webSocketDataFrame = requestInfo as WebSocketDataFrame;
		if (!CheckFrame(webSocketDataFrame))
		{
			session.Close();
		}
		else if (webSocketDataFrame.FIN)
		{
			if (session.Frames.Count > 0)
			{
				session.Close();
				return;
			}
			string webSocketText = GetWebSocketText(webSocketDataFrame);
			session.AppServer.OnNewMessageReceived(session, webSocketText);
		}
		else
		{
			session.Frames.Add(webSocketDataFrame);
		}
	}
}
