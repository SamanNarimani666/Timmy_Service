using System;
using SuperSocket.SocketBase;
using SuperSocket.SocketBase.Protocol;

namespace SuperSocket.Facility.Protocol;

public abstract class FixedSizeReceiveFilter<TRequestInfo> : IReceiveFilter<TRequestInfo>, IOffsetAdapter, IReceiveFilterInitializer where TRequestInfo : IRequestInfo
{
	private int m_ParsedLength;

	private int m_Size;

	protected static readonly TRequestInfo NullRequestInfo = default(TRequestInfo);

	private int m_OrigOffset;

	private int m_OffsetDelta;

	public int Size => m_Size;

	public int LeftBufferSize => m_ParsedLength;

	public virtual IReceiveFilter<TRequestInfo> NextReceiveFilter => null;

	int IOffsetAdapter.OffsetDelta => m_OffsetDelta;

	public FilterState State { get; protected set; }

	protected FixedSizeReceiveFilter(int size)
	{
		m_Size = size;
	}

	void IReceiveFilterInitializer.Initialize(IAppServer appServer, IAppSession session)
	{
		m_OrigOffset = session.SocketSession.OrigReceiveOffset;
	}

	public virtual TRequestInfo Filter(byte[] readBuffer, int offset, int length, bool toBeCopied, out int rest)
	{
		rest = m_ParsedLength + length - m_Size;
		if (rest >= 0)
		{
			TRequestInfo result = ProcessMatchedRequest(readBuffer, offset - m_ParsedLength, m_Size, toBeCopied);
			InternalReset();
			return result;
		}
		m_ParsedLength += length;
		m_OffsetDelta = m_ParsedLength;
		rest = 0;
		int num = offset + length;
		int num2 = m_OrigOffset + m_OffsetDelta;
		if (num2 < num)
		{
			Buffer.BlockCopy(readBuffer, offset - m_ParsedLength + length, readBuffer, m_OrigOffset, m_ParsedLength);
		}
		return NullRequestInfo;
	}

	protected abstract TRequestInfo ProcessMatchedRequest(byte[] buffer, int offset, int length, bool toBeCopied);

	private void InternalReset()
	{
		m_ParsedLength = 0;
		m_OffsetDelta = 0;
	}

	public virtual void Reset()
	{
		InternalReset();
	}
}
