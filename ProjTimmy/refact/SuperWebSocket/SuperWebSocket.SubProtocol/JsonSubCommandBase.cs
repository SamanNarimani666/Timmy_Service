using System;

namespace SuperWebSocket.SubProtocol;

public abstract class JsonSubCommandBase<TWebSocketSession, TJsonCommandInfo> : SubCommandBase<TWebSocketSession> where TWebSocketSession : WebSocketSession<TWebSocketSession>, new()
{
	private const string m_QueryTemplateA = "{0}-{1} {2}";

	private const string m_QueryTemplateB = "{0} {1}";

	private bool m_IsSimpleType = false;

	private Type m_CommandInfoType;

	public JsonSubCommandBase()
	{
		m_CommandInfoType = typeof(TJsonCommandInfo);
		if (m_CommandInfoType.IsSimpleType())
		{
			m_IsSimpleType = true;
		}
	}

	public override void ExecuteCommand(TWebSocketSession session, SubRequestInfo requestInfo)
	{
		if (string.IsNullOrEmpty(requestInfo.Body))
		{
			ExecuteJsonCommand(session, default(TJsonCommandInfo));
			return;
		}
		if (!string.IsNullOrEmpty(requestInfo.Token))
		{
			session.CurrentToken = requestInfo.Token;
		}
		ExecuteJsonCommand(commandInfo: m_IsSimpleType ? ((TJsonCommandInfo)Convert.ChangeType(requestInfo.Body, m_CommandInfoType)) : ((TJsonCommandInfo)session.AppServer.JsonDeserialize(requestInfo.Body, m_CommandInfoType)), session: session);
	}

	protected abstract void ExecuteJsonCommand(TWebSocketSession session, TJsonCommandInfo commandInfo);

	protected string GetJsonMessage(TWebSocketSession session, string name, string token, object content)
	{
		string text = ((!content.GetType().IsSimpleType()) ? session.AppServer.JsonSerialize(content) : content.ToString());
		if (string.IsNullOrEmpty(token))
		{
			return $"{name} {text}";
		}
		return $"{name}-{token} {text}";
	}
}
