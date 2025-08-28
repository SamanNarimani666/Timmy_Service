using System;
using SuperSocket.Common;

namespace SuperSocket.SocketBase.Protocol;

public abstract class ReceiveFilterBase<TRequestInfo> : IReceiveFilter<TRequestInfo> where TRequestInfo : IRequestInfo
{
	private ArraySegmentList m_BufferSegments;

	protected ArraySegmentList BufferSegments => m_BufferSegments;

	public int LeftBufferSize => m_BufferSegments.Count;

	public IReceiveFilter<TRequestInfo> NextReceiveFilter { get; protected set; }

	public FilterState State { get; protected set; }

	protected ReceiveFilterBase()
	{
		m_BufferSegments = new ArraySegmentList();
	}

	protected ReceiveFilterBase(ReceiveFilterBase<TRequestInfo> previousRequestFilter)
	{
		Initialize(previousRequestFilter);
	}

	public void Initialize(ReceiveFilterBase<TRequestInfo> previousRequestFilter)
	{
		m_BufferSegments = previousRequestFilter.BufferSegments;
	}

	public abstract TRequestInfo Filter(byte[] readBuffer, int offset, int length, bool toBeCopied, out int rest);

	[Obsolete]
	protected byte[] GetLeftBuffer()
	{
		return m_BufferSegments.ToArrayData();
	}

	protected void AddArraySegment(byte[] buffer, int offset, int length, bool toBeCopied)
	{
		m_BufferSegments.AddSegment(buffer, offset, length, toBeCopied);
	}

	protected void ClearBufferSegments()
	{
		m_BufferSegments.ClearSegements();
	}

	public virtual void Reset()
	{
		if (m_BufferSegments != null && m_BufferSegments.Count > 0)
		{
			m_BufferSegments.ClearSegements();
		}
	}
}
