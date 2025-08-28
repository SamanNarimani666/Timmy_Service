using SuperSocket.SocketBase;
using SuperWebSocket.Protocol;

namespace SuperWebSocket.Command;

internal class Close<TWebSocketSession> : FragmentCommand<TWebSocketSession> where TWebSocketSession : WebSocketSession<TWebSocketSession>, new()
{
	public override string Name => "8";

	public override void ExecuteCommand(TWebSocketSession session, IWebSocketFragment requestInfo)
	{
		WebSocketDataFrame frame = requestInfo as WebSocketDataFrame;
		if (!CheckControlFrame(frame))
		{
			session.Close();
			return;
		}
		if (session.InClosing)
		{
			session.Close(CloseReason.ClientClosing);
			return;
		}
		byte[] webSocketData = GetWebSocketData(frame);
		int statusCode = session.ProtocolProcessor.CloseStatusClode.NormalClosure;
		if (webSocketData != null && webSocketData.Length > 0)
		{
			if (webSocketData.Length == 1)
			{
				session.Close(CloseReason.ProtocolError);
				return;
			}
			int num = webSocketData[0] * 256 + webSocketData[1];
			if (!session.ProtocolProcessor.IsValidCloseCode(num))
			{
				session.Close(CloseReason.ProtocolError);
				return;
			}
			statusCode = num;
		}
		session.SendCloseHandshakeResponse(statusCode);
		session.Close(CloseReason.ClientClosing);
	}
}
