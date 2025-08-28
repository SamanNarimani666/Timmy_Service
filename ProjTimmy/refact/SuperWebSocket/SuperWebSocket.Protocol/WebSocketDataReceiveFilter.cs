using System.Text;
using SuperSocket.SocketBase;

namespace SuperWebSocket.Protocol;

internal class WebSocketDataReceiveFilter : WebSocketReceiveFilterBase
{
	private const byte m_ClosingHandshakeType = byte.MaxValue;

	private byte? m_Type;

	private int m_TempLength;

	private int? m_Length;

	public WebSocketDataReceiveFilter(WebSocketReceiveFilterBase prevFilter)
		: base(prevFilter)
	{
	}

	public override IWebSocketFragment Filter(byte[] readBuffer, int offset, int length, bool isReusableBuffer, out int rest)
	{
		rest = 0;
		int num = 0;
		if (!m_Type.HasValue)
		{
			byte value = readBuffer[offset];
			num = 1;
			m_Type = value;
		}
		PlainFragment result;
		if ((m_Type.Value & 0x80) == 0)
		{
			byte b = byte.MaxValue;
			for (int i = offset + num; i < offset + length; i++)
			{
				if (readBuffer[i] == b)
				{
					rest = length - (i - offset + 1);
					if (base.BufferSegments.Count <= 0)
					{
						result = new PlainFragment(Encoding.UTF8.GetString(readBuffer, offset + num, i - offset - num));
						Reset();
						return result;
					}
					AddArraySegment(readBuffer, offset + num, i - offset - num, toBeCopied: false);
					result = new PlainFragment(base.BufferSegments.Decode(Encoding.UTF8));
					Reset();
					return result;
				}
			}
			AddArraySegment(readBuffer, offset + num, length - num, isReusableBuffer);
			return null;
		}
		while (!m_Length.HasValue)
		{
			if (length <= num)
			{
				return null;
			}
			byte b2 = readBuffer[num];
			if (b2 == 0 && m_Type.Value == byte.MaxValue)
			{
				base.Session.Close(CloseReason.ClientClosing);
				return null;
			}
			int num2 = b2 & 0x7F;
			m_TempLength = m_TempLength * 128 + num2;
			num++;
			if ((b2 & 0x80) != 128)
			{
				m_Length = m_TempLength;
				break;
			}
		}
		int num3 = m_Length.Value - base.BufferSegments.Count;
		int num4 = length - num;
		if (num4 < num3)
		{
			AddArraySegment(readBuffer, num, length - num, isReusableBuffer);
			return null;
		}
		rest = num4 - num3;
		if (base.BufferSegments.Count <= 0)
		{
			result = new PlainFragment(Encoding.UTF8.GetString(readBuffer, offset + num, num3));
			Reset();
			return result;
		}
		AddArraySegment(readBuffer, offset + num, num3, toBeCopied: false);
		result = new PlainFragment(base.BufferSegments.Decode(Encoding.UTF8));
		Reset();
		return result;
	}

	public override void Reset()
	{
		base.Reset();
		m_Type = null;
		m_Length = null;
		m_TempLength = 0;
	}
}
