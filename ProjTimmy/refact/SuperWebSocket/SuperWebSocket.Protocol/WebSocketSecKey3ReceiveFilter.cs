using System;

namespace SuperWebSocket.Protocol;

internal class WebSocketSecKey3ReceiveFilter : WebSocketReceiveFilterBase
{
	public WebSocketSecKey3ReceiveFilter(WebSocketReceiveFilterBase prevFilter)
		: base(prevFilter)
	{
	}

	public override IWebSocketFragment Filter(byte[] readBuffer, int offset, int length, bool isReusableBuffer, out int rest)
	{
		IWebSocketSession session = base.Session;
		int num = base.BufferSegments.Count + length;
		if (num == 8)
		{
			byte[] array = new byte[8];
			base.BufferSegments.CopyTo(array);
			Array.Copy(readBuffer, offset, array, base.BufferSegments.Count, length);
			session.Items["Sec-WebSocket-Key3"] = array;
			base.BufferSegments.ClearSegements();
			rest = 0;
			if (Handshake(session.AppServer.WebSocketProtocolProcessor, session))
			{
				return WebSocketReceiveFilterBase.HandshakeRequestInfo;
			}
		}
		else
		{
			if (num <= 8)
			{
				AddArraySegment(readBuffer, offset, length, isReusableBuffer);
				rest = 0;
				base.NextReceiveFilter = this;
				return null;
			}
			byte[] array = new byte[8];
			base.BufferSegments.CopyTo(array);
			Array.Copy(readBuffer, offset, array, base.BufferSegments.Count, 8 - base.BufferSegments.Count);
			session.Items["Sec-WebSocket-Key3"] = array;
			base.BufferSegments.ClearSegements();
			rest = num - 8;
			if (Handshake(session.AppServer.WebSocketProtocolProcessor, session))
			{
				return WebSocketReceiveFilterBase.HandshakeRequestInfo;
			}
		}
		return null;
	}
}
