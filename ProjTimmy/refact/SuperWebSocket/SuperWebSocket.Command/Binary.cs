using SuperWebSocket.Protocol;

namespace SuperWebSocket.Command;

internal class Binary<TWebSocketSession> : FragmentCommand<TWebSocketSession> where TWebSocketSession : WebSocketSession<TWebSocketSession>, new()
{
	public override string Name => "2";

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
			byte[] webSocketData = GetWebSocketData(webSocketDataFrame);
			session.AppServer.OnNewDataReceived(session, webSocketData);
		}
		else
		{
			session.Frames.Add(webSocketDataFrame);
		}
	}
}
