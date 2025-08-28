using System.Collections.Generic;
using System.Linq;
using System.Text;
using SuperSocket.SocketBase.Command;
using SuperWebSocket.Protocol;

namespace SuperWebSocket.Command;

internal abstract class FragmentCommand<TWebSocketSession> : CommandBase<TWebSocketSession, IWebSocketFragment> where TWebSocketSession : WebSocketSession<TWebSocketSession>, new()
{
	protected Encoding Utf8Encoding { get; private set; }

	public FragmentCommand()
	{
		Utf8Encoding = Encoding.GetEncoding(65001, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
	}

	protected bool CheckFrame(WebSocketDataFrame frame)
	{
		return (frame.InnerData[0] & 0x70) == 0;
	}

	protected bool CheckControlFrame(WebSocketDataFrame frame)
	{
		if (!CheckFrame(frame))
		{
			return false;
		}
		if (!frame.FIN || frame.ActualPayloadLength > 125)
		{
			return false;
		}
		return true;
	}

	protected byte[] GetWebSocketData(IList<WebSocketDataFrame> frames)
	{
		byte[] array = new byte[frames.Sum((WebSocketDataFrame f) => (int)f.ActualPayloadLength)];
		int num = 0;
		for (int i = 0; i < frames.Count; i++)
		{
			WebSocketDataFrame webSocketDataFrame = frames[i];
			int num2 = webSocketDataFrame.InnerData.Count - (int)webSocketDataFrame.ActualPayloadLength;
			int num3 = (int)webSocketDataFrame.ActualPayloadLength;
			if (num3 > 0)
			{
				if (webSocketDataFrame.HasMask)
				{
					webSocketDataFrame.InnerData.DecodeMask(webSocketDataFrame.MaskKey, num2, num3);
				}
				webSocketDataFrame.InnerData.CopyTo(array, num2, num, num3);
				num += num3;
			}
		}
		return array;
	}

	protected string GetWebSocketText(IList<WebSocketDataFrame> frames)
	{
		byte[] webSocketData = GetWebSocketData(frames);
		return Utf8Encoding.GetString(webSocketData);
	}

	protected byte[] GetWebSocketData(WebSocketDataFrame frame)
	{
		int num = frame.InnerData.Count - (int)frame.ActualPayloadLength;
		int num2 = (int)frame.ActualPayloadLength;
		if (frame.HasMask && num2 > 0)
		{
			frame.InnerData.DecodeMask(frame.MaskKey, num, num2);
		}
		if (num2 > 0)
		{
			return frame.InnerData.ToArrayData(num, num2);
		}
		return new byte[0];
	}

	protected string GetWebSocketText(WebSocketDataFrame frame)
	{
		int offset = frame.InnerData.Count - (int)frame.ActualPayloadLength;
		int num = (int)frame.ActualPayloadLength;
		if (frame.HasMask && num > 0)
		{
			frame.InnerData.DecodeMask(frame.MaskKey, offset, num);
		}
		if (num > 0)
		{
			return frame.InnerData.Decode(Utf8Encoding, offset, num);
		}
		return string.Empty;
	}
}
