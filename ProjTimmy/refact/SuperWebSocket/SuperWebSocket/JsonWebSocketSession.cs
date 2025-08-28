namespace SuperWebSocket;

public class JsonWebSocketSession<TWebSocketSession> : WebSocketSession<TWebSocketSession> where TWebSocketSession : JsonWebSocketSession<TWebSocketSession>, new()
{
	private const string m_QueryTemplate = "{0} {1}";

	private string GetJsonMessage(string name, object content)
	{
		if (content.GetType().IsSimpleType())
		{
			return $"{name} {content}";
		}
		return $"{name} {base.AppServer.JsonSerialize(content)}";
	}

	public void SendJsonMessage(string name, object content)
	{
		Send(GetJsonMessage(name, content));
	}
}
public class JsonWebSocketSession : JsonWebSocketSession<JsonWebSocketSession>
{
}
