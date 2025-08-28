using SuperWebSocket.Protocol;

namespace SuperWebSocket.Command;

internal class Continuation<TWebSocketSession> : FragmentCommand<TWebSocketSession> where TWebSocketSession : WebSocketSession<TWebSocketSession>, new()
{
	public override string Name => "0";

	public override void ExecuteCommand(TWebSocketSession session, IWebSocketFragment requestInfo)
	{
		WebSocketDataFrame webSocketDataFrame = requestInfo as WebSocketDataFrame;
		if (!CheckFrame(webSocketDataFrame))
		{
			session.Close();
			return;
		}
		session.Frames.Add(webSocketDataFrame);
		if (webSocketDataFrame.FIN)
		{
			WebSocketDataFrame webSocketDataFrame2 = session.Frames[0];
			if (webSocketDataFrame2.OpCode == 1)
			{
				string webSocketText = GetWebSocketText(session.Frames);
				session.Frames.Clear();
				session.AppServer.OnNewMessageReceived(session, webSocketText);
			}
			else if (webSocketDataFrame2.OpCode == 2)
			{
				byte[] webSocketData = GetWebSocketData(session.Frames);
				session.Frames.Clear();
				session.AppServer.OnNewDataReceived(session, webSocketData);
			}
			else
			{
				session.Close();
			}
		}
	}
}
