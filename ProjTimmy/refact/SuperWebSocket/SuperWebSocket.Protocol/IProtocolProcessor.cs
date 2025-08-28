using SuperSocket.SocketBase.Protocol;

namespace SuperWebSocket.Protocol;

public interface IProtocolProcessor
{
	bool CanSendBinaryData { get; }

	ICloseStatusCode CloseStatusClode { get; }

	IProtocolProcessor NextProcessor { get; set; }

	int Version { get; }

	bool Handshake(IWebSocketSession session, WebSocketReceiveFilterBase previousFilter, out IReceiveFilter<IWebSocketFragment> dataFrameReader);

	void SendMessage(IWebSocketSession session, string message);

	void SendData(IWebSocketSession session, byte[] data, int offset, int length);

	void SendCloseHandshake(IWebSocketSession session, int statusCode, string closeReason);

	void SendPong(IWebSocketSession session, byte[] pong);

	void SendPing(IWebSocketSession session, byte[] ping);

	bool IsValidCloseCode(int code);
}
