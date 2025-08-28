using System;
using System.Security.Cryptography;
using System.Text;
using SuperSocket.Common;
using SuperSocket.SocketBase.Protocol;

namespace SuperWebSocket.Protocol;

internal class DraftHybi10Processor : ProtocolProcessorBase
{
	private const string m_Magic = "258EAFA5-E914-47DA-95CA-C5AB0DC85B11";

	private const string m_OriginKey = "Sec-WebSocket-Origin";

	protected virtual string OriginKey => "Sec-WebSocket-Origin";

	public override bool CanSendBinaryData => true;

	protected DraftHybi10Processor(int version, ICloseStatusCode closeStatusCode)
		: base(version, closeStatusCode)
	{
	}

	public DraftHybi10Processor()
		: base(8, new CloseStatusCodeHybi10())
	{
	}

	public override bool Handshake(IWebSocketSession session, WebSocketReceiveFilterBase previousFilter, out IReceiveFilter<IWebSocketFragment> dataFrameReader)
	{
		if (!base.VersionTag.Equals(session.SecWebSocketVersion) && base.NextProcessor != null)
		{
			return base.NextProcessor.Handshake(session, previousFilter, out dataFrameReader);
		}
		dataFrameReader = null;
		session.ProtocolProcessor = this;
		if (!session.AppServer.ValidateHandshake(session, session.Items.GetValue(OriginKey, string.Empty)))
		{
			return false;
		}
		string value = session.Items.GetValue("Sec-WebSocket-Key", string.Empty);
		if (string.IsNullOrEmpty(value))
		{
			return false;
		}
		StringBuilder stringBuilder = new StringBuilder();
		string empty = string.Empty;
		try
		{
			empty = Convert.ToBase64String(SHA1.Create().ComputeHash(Encoding.ASCII.GetBytes(value + "258EAFA5-E914-47DA-95CA-C5AB0DC85B11")));
		}
		catch (Exception)
		{
			return false;
		}
		stringBuilder.AppendWithCrCf("HTTP/1.1 101 Switching Protocols");
		stringBuilder.AppendWithCrCf("Upgrade: WebSocket");
		stringBuilder.AppendWithCrCf("Connection: Upgrade");
		stringBuilder.AppendFormatWithCrCf("Sec-WebSocket-Accept: {0}", empty);
		string availableSubProtocol = session.GetAvailableSubProtocol(session.Items.GetValue("Sec-WebSocket-Protocol", string.Empty));
		if (!string.IsNullOrEmpty(availableSubProtocol))
		{
			stringBuilder.AppendFormatWithCrCf("Sec-WebSocket-Protocol: {0}", availableSubProtocol);
		}
		stringBuilder.AppendWithCrCf();
		byte[] bytes = Encoding.UTF8.GetBytes(stringBuilder.ToString());
		session.SendRawData(bytes, 0, bytes.Length);
		dataFrameReader = new WebSocketDataFrameReceiveFilter();
		return true;
	}

	public override void SendData(IWebSocketSession session, byte[] data, int offset, int length)
	{
		SendPackage(session, 2, data, offset, length);
	}

	public override void SendMessage(IWebSocketSession session, string message)
	{
		SendMessage(session, 1, message);
	}

	public override void SendCloseHandshake(IWebSocketSession session, int statusCode, string closeReason)
	{
		byte[] array = new byte[((!string.IsNullOrEmpty(closeReason)) ? Encoding.UTF8.GetMaxByteCount(closeReason.Length) : 0) + 2];
		int num = statusCode / 256;
		int num2 = statusCode % 256;
		array[0] = (byte)num;
		array[1] = (byte)num2;
		int length = array.Length;
		if (!string.IsNullOrEmpty(closeReason))
		{
			int bytes = Encoding.UTF8.GetBytes(closeReason, 0, closeReason.Length, array, 2);
			length = bytes + 2;
		}
		SendPackage(session, 8, array, 0, length);
	}

	public override void SendPong(IWebSocketSession session, byte[] pong)
	{
		SendPackage(session, 10, pong, 0, pong.Length);
	}

	public override void SendPing(IWebSocketSession session, byte[] ping)
	{
		SendPackage(session, 9, ping, 0, ping.Length);
	}

	private void SendPackage(IWebSocketSession session, int opCode, byte[] data, int offset, int length)
	{
		byte[] array;
		if (length < 126)
		{
			array = new byte[2 + length];
			array[1] = (byte)length;
		}
		else if (length < 65536)
		{
			array = new byte[4 + length];
			array[1] = 126;
			array[2] = (byte)(length / 256);
			array[3] = (byte)(length % 256);
		}
		else
		{
			array = new byte[10 + length];
			array[1] = 127;
			int num = length;
			int num2 = 256;
			for (int num3 = 9; num3 > 1; num3--)
			{
				array[num3] = (byte)(num % num2);
				num /= num2;
				if (num == 0)
				{
					break;
				}
			}
		}
		array[0] = (byte)((uint)opCode | 0x80u);
		if (length > 0)
		{
			Buffer.BlockCopy(data, offset, array, array.Length - length, length);
		}
		session.SendRawData(array, 0, array.Length);
	}

	private void SendMessage(IWebSocketSession session, int opCode, string message)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(message);
		SendPackage(session, opCode, bytes, 0, bytes.Length);
	}

	public override bool IsValidCloseCode(int code)
	{
		ICloseStatusCode closeStatusClode = base.CloseStatusClode;
		if (code >= 0 && code <= 999)
		{
			return false;
		}
		if (code >= 1000 && code <= 1999)
		{
			if (code == closeStatusClode.NormalClosure || code == closeStatusClode.GoingAway || code == closeStatusClode.ProtocolError || code == closeStatusClode.NotAcceptableData || code == closeStatusClode.TooLargeFrame || code == closeStatusClode.InvalidUTF8)
			{
				return true;
			}
			return false;
		}
		if (code >= 2000 && code <= 4999)
		{
			return true;
		}
		return false;
	}
}
