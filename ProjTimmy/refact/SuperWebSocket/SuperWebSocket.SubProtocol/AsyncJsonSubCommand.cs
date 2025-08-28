using System;

namespace SuperWebSocket.SubProtocol;

public abstract class AsyncJsonSubCommand<TWebSocketSession, TJsonCommandInfo> : JsonSubCommandBase<TWebSocketSession, TJsonCommandInfo> where TWebSocketSession : WebSocketSession<TWebSocketSession>, new()
{
	private Action<TWebSocketSession, string, TJsonCommandInfo> m_AsyncJsonCommandAction;

	public AsyncJsonSubCommand()
	{
		m_AsyncJsonCommandAction = ExecuteAsyncJsonCommand;
	}

	protected override void ExecuteJsonCommand(TWebSocketSession session, TJsonCommandInfo commandInfo)
	{
		m_AsyncJsonCommandAction.BeginInvoke(session, session.CurrentToken, commandInfo, null, session);
	}

	protected abstract void ExecuteAsyncJsonCommand(TWebSocketSession session, string token, TJsonCommandInfo commandInfo);

	private void OnAsyncJsonCommandExecuted(IAsyncResult result)
	{
		TWebSocketSession val = (TWebSocketSession)result.AsyncState;
		try
		{
			m_AsyncJsonCommandAction.EndInvoke(result);
		}
		catch (Exception message)
		{
			val.Logger.Error(message);
		}
	}

	protected void SendJsonMessage(TWebSocketSession session, string token, object content)
	{
		session.Send(GetJsonMessage(session, Name, token, content));
	}

	protected void SendJsonMessage(TWebSocketSession session, string name, string token, object content)
	{
		session.Send(GetJsonMessage(session, name, token, content));
	}
}
public abstract class AsyncJsonSubCommand<TJsonCommandInfo> : AsyncJsonSubCommand<WebSocketSession, TJsonCommandInfo>
{
}
