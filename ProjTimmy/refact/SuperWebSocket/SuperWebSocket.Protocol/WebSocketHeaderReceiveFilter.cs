using System;
using System.IO;
using System.Text;
using SuperSocket.Common;
using SuperSocket.SocketBase;

namespace SuperWebSocket.Protocol;

internal class WebSocketHeaderReceiveFilter : WebSocketReceiveFilterBase
{
	private static readonly byte[] m_HeaderTerminator = Encoding.UTF8.GetBytes("\r\n\r\n");

	private readonly SearchMarkState<byte> m_SearchState;

	public WebSocketHeaderReceiveFilter(IWebSocketSession session)
		: base(session)
	{
		m_SearchState = new SearchMarkState<byte>(m_HeaderTerminator);
	}

	public override IWebSocketFragment Filter(byte[] readBuffer, int offset, int length, bool isReusableBuffer, out int rest)
	{
		rest = 0;
		int matched = m_SearchState.Matched;
		int num = readBuffer.SearchMark(offset, length, m_SearchState);
		if (num < 0)
		{
			AddArraySegment(readBuffer, offset, length, isReusableBuffer);
			return null;
		}
		int num2 = num - offset;
		string empty = string.Empty;
		if (base.BufferSegments.Count > 0)
		{
			if (num2 > 0)
			{
				AddArraySegment(readBuffer, offset, num2, toBeCopied: false);
				empty = base.BufferSegments.Decode(Encoding.UTF8);
			}
			else
			{
				empty = base.BufferSegments.Decode(Encoding.UTF8, 0, base.BufferSegments.Count - matched);
			}
		}
		else
		{
			empty = Encoding.UTF8.GetString(readBuffer, offset, num2);
		}
		IWebSocketSession session = base.Session;
		try
		{
			WebSocketServer<WebSocketSession>.ParseHandshake(session, new StringReader(empty));
		}
		catch (Exception exception)
		{
			session.Logger.Error("Failed to parse handshake!" + Environment.NewLine + empty, exception);
			session.Close(CloseReason.ProtocolError);
			return null;
		}
		string value = session.Items.GetValue("Sec-WebSocket-Key1", string.Empty);
		string value2 = session.Items.GetValue("Sec-WebSocket-Key2", string.Empty);
		string secWebSocketVersion = session.SecWebSocketVersion;
		rest = length - num2 - (m_HeaderTerminator.Length - matched);
		ClearBufferSegments();
		if (string.IsNullOrEmpty(value) && string.IsNullOrEmpty(value2))
		{
			if (Handshake(session.AppServer.WebSocketProtocolProcessor, session))
			{
				return WebSocketReceiveFilterBase.HandshakeRequestInfo;
			}
		}
		else if ("6".Equals(secWebSocketVersion))
		{
			if (Handshake(session.AppServer.WebSocketProtocolProcessor, session))
			{
				return WebSocketReceiveFilterBase.HandshakeRequestInfo;
			}
		}
		else if (rest == 8)
		{
			session.Items["Sec-WebSocket-Key3"] = readBuffer.CloneRange(offset + length - rest, rest);
			rest = 0;
			if (Handshake(session.AppServer.WebSocketProtocolProcessor, session))
			{
				return WebSocketReceiveFilterBase.HandshakeRequestInfo;
			}
		}
		else
		{
			if (rest <= 8)
			{
				if (rest > 0)
				{
					AddArraySegment(readBuffer, offset + length - rest, rest, isReusableBuffer);
					rest = 0;
				}
				base.NextReceiveFilter = new WebSocketSecKey3ReceiveFilter(this);
				return null;
			}
			session.Items["Sec-WebSocket-Key3"] = readBuffer.CloneRange(offset + length - rest, 8);
			rest -= 8;
			if (Handshake(session.AppServer.WebSocketProtocolProcessor, session))
			{
				return WebSocketReceiveFilterBase.HandshakeRequestInfo;
			}
		}
		return null;
	}
}
