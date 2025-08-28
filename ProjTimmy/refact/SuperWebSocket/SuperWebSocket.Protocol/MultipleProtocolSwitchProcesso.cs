using System;
using System.Linq;
using System.Text;
using SuperSocket.SocketBase.Protocol;

namespace SuperWebSocket.Protocol;

internal class MultipleProtocolSwitchProcessor : IProtocolProcessor
{
	private byte[] m_SwitchResponse;

	public bool CanSendBinaryData => false;

	public ICloseStatusCode CloseStatusClode { get; set; }

	public IProtocolProcessor NextProcessor { get; set; }

	public int Version => 0;

	public MultipleProtocolSwitchProcessor(int[] availableVersions)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendWithCrCf("HTTP/1.1 400 Bad Request");
		stringBuilder.AppendWithCrCf("Upgrade: WebSocket");
		stringBuilder.AppendWithCrCf("Connection: Upgrade");
		stringBuilder.AppendWithCrCf("Sec-WebSocket-Version: " + string.Join(", ", availableVersions.Select((int i) => i.ToString()).ToArray()));
		stringBuilder.AppendWithCrCf();
		m_SwitchResponse = Encoding.UTF8.GetBytes(stringBuilder.ToString());
	}

	public bool Handshake(IWebSocketSession session, WebSocketReceiveFilterBase previousReader, out IReceiveFilter<IWebSocketFragment> dataFrameReader)
	{
		dataFrameReader = null;
		session.SendRawData(m_SwitchResponse, 0, m_SwitchResponse.Length);
		return true;
	}

	public void SendMessage(IWebSocketSession session, string message)
	{
		throw new NotImplementedException();
	}

	public void SendData(IWebSocketSession session, byte[] data, int offset, int length)
	{
		throw new NotImplementedException();
	}

	public void SendCloseHandshake(IWebSocketSession session, int statusCode, string closeReason)
	{
		throw new NotImplementedException();
	}

	public void SendPong(IWebSocketSession session, byte[] pong)
	{
		throw new NotImplementedException();
	}

	public void SendPing(IWebSocketSession session, byte[] ping)
	{
		throw new NotImplementedException();
	}

	public bool IsValidCloseCode(int code)
	{
		throw new NotImplementedException();
	}
}
