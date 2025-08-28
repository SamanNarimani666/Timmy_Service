using SuperSocket.SocketBase;
using SuperWebSocket.Protocol;

namespace SuperWebSocket;

public interface IWebSocketSession : IAppSession, ISessionBase
{
	string Method { get; set; }

	string Host { get; }

	string Path { get; set; }

	string HttpVersion { get; set; }

	string SecWebSocketVersion { get; }

	string Origin { get; }

	string UriScheme { get; }

	bool Handshaked { get; }

	new IWebSocketServer AppServer { get; }

	IProtocolProcessor ProtocolProcessor { get; set; }

	void SendRawData(byte[] data, int offset, int length);

	string GetAvailableSubProtocol(string protocol);
}
