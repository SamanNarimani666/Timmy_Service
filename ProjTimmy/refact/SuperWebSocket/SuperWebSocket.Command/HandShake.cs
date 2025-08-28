using SuperSocket.SocketBase.Command;
using SuperWebSocket.Protocol;

namespace SuperWebSocket.Command;

internal class HandShake<TWebSocketSession> : CommandBase<TWebSocketSession, IWebSocketFragment> where TWebSocketSession : WebSocketSession<TWebSocketSession>, new()
{
	public override string Name => "-1";

	public override void ExecuteCommand(TWebSocketSession session, IWebSocketFragment requestInfo)
	{
		session.OnHandshakeSuccess();
	}
}
