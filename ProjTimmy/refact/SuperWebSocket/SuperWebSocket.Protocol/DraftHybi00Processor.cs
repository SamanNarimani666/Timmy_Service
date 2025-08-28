using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using SuperSocket.Common;
using SuperSocket.SocketBase.Protocol;

namespace SuperWebSocket.Protocol;

internal class DraftHybi00Processor : ProtocolProcessorBase
{
	private const string m_SecurityKeyRegex = "[^0-9]";

	private static readonly byte[] m_ZeroKeyBytes = new byte[0];

	public override bool CanSendBinaryData => false;

	public DraftHybi00Processor()
		: base(0, new CloseStatusCodeHybi10())
	{
	}

	public override bool Handshake(IWebSocketSession session, WebSocketReceiveFilterBase previousFilter, out IReceiveFilter<IWebSocketFragment> dataFrameReader)
	{
		string value = session.Items.GetValue("Sec-WebSocket-Key1", string.Empty);
		string value2 = session.Items.GetValue("Sec-WebSocket-Key2", string.Empty);
		dataFrameReader = null;
		if (string.IsNullOrEmpty(value) && string.IsNullOrEmpty(value2) && base.NextProcessor != null)
		{
			return base.NextProcessor.Handshake(session, previousFilter, out dataFrameReader);
		}
		session.ProtocolProcessor = this;
		if (!session.AppServer.ValidateHandshake(session, session.Items.GetValue("Origin", string.Empty)))
		{
			return false;
		}
		byte[] value3 = session.Items.GetValue("Sec-WebSocket-Key3", m_ZeroKeyBytes);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendWithCrCf("HTTP/1.1 101 WebSocket Protocol Handshake");
		stringBuilder.AppendWithCrCf("Upgrade: WebSocket");
		stringBuilder.AppendWithCrCf("Connection: Upgrade");
		if (!string.IsNullOrEmpty(session.Origin))
		{
			stringBuilder.AppendFormatWithCrCf("Sec-WebSocket-Origin: {0}", session.Origin);
		}
		stringBuilder.AppendFormatWithCrCf("Sec-WebSocket-Location: {0}://{1}{2}", session.UriScheme, session.Host, session.Path);
		string availableSubProtocol = session.GetAvailableSubProtocol(session.Items.GetValue("Sec-WebSocket-Protocol", string.Empty));
		if (!string.IsNullOrEmpty(availableSubProtocol))
		{
			stringBuilder.AppendFormatWithCrCf("Sec-WebSocket-Protocol: {0}", availableSubProtocol);
		}
		stringBuilder.AppendWithCrCf();
		byte[] bytes = Encoding.UTF8.GetBytes(stringBuilder.ToString());
		session.SendRawData(bytes, 0, bytes.Length);
		byte[] responseSecurityKey = GetResponseSecurityKey(value, value2, value3);
		session.SendRawData(responseSecurityKey, 0, responseSecurityKey.Length);
		dataFrameReader = new WebSocketDataReceiveFilter(previousFilter);
		return true;
	}

	private byte[] GetResponseSecurityKey(string secKey1, string secKey2, byte[] secKey3)
	{
		string s = Regex.Replace(secKey1, "[^0-9]", string.Empty);
		string s2 = Regex.Replace(secKey2, "[^0-9]", string.Empty);
		long num = long.Parse(s);
		long num2 = long.Parse(s2);
		int num3 = secKey1.Count((char c) => c == ' ');
		int num4 = secKey2.Count((char c) => c == ' ');
		int value = (int)(num / num3);
		int value2 = (int)(num2 / num4);
		byte[] array = BitConverter.GetBytes(value).Reverse().ToArray();
		byte[] array2 = BitConverter.GetBytes(value2).Reverse().ToArray();
		byte[] array3 = new byte[array.Length + array2.Length + secKey3.Length];
		Array.Copy(array, 0, array3, 0, array.Length);
		Array.Copy(array2, 0, array3, array.Length, array2.Length);
		Array.Copy(secKey3, 0, array3, array.Length + array2.Length, secKey3.Length);
		return MD5.Create().ComputeHash(array3);
	}

	public override void SendMessage(IWebSocketSession session, string message)
	{
		int num = Encoding.UTF8.GetMaxByteCount(message.Length) + 2;
		byte[] array = new byte[num];
		array[0] = 0;
		int bytes = Encoding.UTF8.GetBytes(message, 0, message.Length, array, 1);
		array[1 + bytes] = byte.MaxValue;
		session.SendRawData(array, 0, bytes + 2);
	}

	public override void SendCloseHandshake(IWebSocketSession session, int statusCode, string closeReason)
	{
		session.SendRawData(WebSocketConstant.ClosingHandshake, 0, WebSocketConstant.ClosingHandshake.Length);
	}

	public override void SendPong(IWebSocketSession session, byte[] pong)
	{
	}

	public override void SendPing(IWebSocketSession session, byte[] ping)
	{
	}

	public override void SendData(IWebSocketSession session, byte[] data, int offset, int length)
	{
		throw new NotSupportedException();
	}

	public override bool IsValidCloseCode(int code)
	{
		throw new NotSupportedException();
	}
}
