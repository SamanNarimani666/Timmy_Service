using SuperSocket.Common;
using SuperSocket.SocketBase.Protocol;
using SuperWebSocket.Protocol.FramePartReader;

namespace SuperWebSocket.Protocol;

internal class WebSocketDataFrameReceiveFilter : IReceiveFilter<IWebSocketFragment>
{
	private WebSocketDataFrame m_Frame;

	private IDataFramePartReader m_PartReader;

	private int m_LastPartLength = 0;

	public int LeftBufferSize => m_Frame.InnerData.Count;

	public IReceiveFilter<IWebSocketFragment> NextReceiveFilter => this;

	public FilterState State { get; private set; }

	public WebSocketDataFrameReceiveFilter()
	{
		m_Frame = new WebSocketDataFrame(new ArraySegmentList());
		m_PartReader = DataFramePartReader.NewReader;
	}

	protected void AddArraySegment(ArraySegmentList segments, byte[] buffer, int offset, int length, bool toBeCopied)
	{
		segments.AddSegment(buffer, offset, length, toBeCopied);
	}

	public IWebSocketFragment Filter(byte[] readBuffer, int offset, int length, bool toBeCopied, out int left)
	{
		if (m_Frame == null)
		{
			m_Frame = new WebSocketDataFrame(new ArraySegmentList());
		}
		AddArraySegment(m_Frame.InnerData, readBuffer, offset, length, toBeCopied);
		IDataFramePartReader nextPartReader;
		int num = m_PartReader.Process(m_LastPartLength, m_Frame, out nextPartReader);
		if (num < 0)
		{
			left = 0;
			return null;
		}
		left = num;
		if (left > 0)
		{
			m_Frame.InnerData.TrimEnd(left);
		}
		if (nextPartReader == null)
		{
			m_LastPartLength = 0;
			m_PartReader = DataFramePartReader.NewReader;
			WebSocketDataFrame frame = m_Frame;
			m_Frame = null;
			return frame;
		}
		m_LastPartLength = m_Frame.InnerData.Count - num;
		m_PartReader = nextPartReader;
		return null;
	}

	public void Reset()
	{
		m_Frame = null;
	}
}
