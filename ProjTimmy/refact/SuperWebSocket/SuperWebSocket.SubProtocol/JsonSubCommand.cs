namespace SuperWebSocket.SubProtocol;

public abstract class JsonSubCommand<TWebSocketSession, TJsonCommandInfo> : JsonSubCommandBase<TWebSocketSession, TJsonCommandInfo> where TWebSocketSession : WebSocketSession<TWebSocketSession>, new()
{
	protected string GetJsonMessage(TWebSocketSession session, object content)
	{
		return GetJsonMessage(session, Name, content);
	}

	protected string GetJsonMessage(TWebSocketSession session, string name, object content)
	{
		return GetJsonMessage(session, name, session.CurrentToken, content);
	}

	protected void SendJsonMessage(TWebSocketSession session, object content)
	{
		session.Send(GetJsonMessage(session, content));
	}

	protected void SendJsonMessage(TWebSocketSession session, string name, object content)
	{
		session.Send(GetJsonMessage(session, name, content));
	}
}
public abstract class JsonSubCommand<TJsonCommandInfo> : JsonSubCommand<WebSocketSession, TJsonCommandInfo>
{
}
