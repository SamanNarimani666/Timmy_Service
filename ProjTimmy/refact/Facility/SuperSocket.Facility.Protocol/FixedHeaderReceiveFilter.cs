using System;
using SuperSocket.Common;
using SuperSocket.SocketBase.Protocol;

namespace SuperSocket.Facility.Protocol;

public abstract class FixedHeaderReceiveFilter<TRequestInfo> : FixedSizeReceiveFilter<TRequestInfo> where TRequestInfo : IRequestInfo
{
	private bool m_FoundHeader;

	private ArraySegment<byte> m_Header;

	private int m_BodyLength;

	private ArraySegmentList m_BodyBuffer;

	protected FixedHeaderReceiveFilter(int headerSize)
		: base(headerSize)
	{
	}

	public override TRequestInfo Filter(byte[] readBuffer, int offset, int length, bool toBeCopied, out int rest)
	{
		if (!m_FoundHeader)
		{
			return base.Filter(readBuffer, offset, length, toBeCopied, out rest);
		}
		if (m_BodyBuffer == null || m_BodyBuffer.Count == 0)
		{
			if (length < m_BodyLength)
			{
				if (m_BodyBuffer == null)
				{
					m_BodyBuffer = new ArraySegmentList();
				}
				m_BodyBuffer.AddSegment(readBuffer, offset, length, toBeCopied);
				rest = 0;
				return FixedSizeReceiveFilter<TRequestInfo>.NullRequestInfo;
			}
			if (length == m_BodyLength)
			{
				rest = 0;
				m_FoundHeader = false;
				return ResolveRequestInfo(m_Header, readBuffer, offset, length);
			}
			rest = length - m_BodyLength;
			m_FoundHeader = false;
			return ResolveRequestInfo(m_Header, readBuffer, offset, m_BodyLength);
		}
		int num = m_BodyLength - m_BodyBuffer.Count;
		if (length < num)
		{
			m_BodyBuffer.AddSegment(readBuffer, offset, length, toBeCopied);
			rest = 0;
			return FixedSizeReceiveFilter<TRequestInfo>.NullRequestInfo;
		}
		if (length == num)
		{
			m_BodyBuffer.AddSegment(readBuffer, offset, length, toBeCopied);
			rest = 0;
			m_FoundHeader = false;
			TRequestInfo result = ResolveRequestInfo(m_Header, m_BodyBuffer.ToArrayData());
			m_BodyBuffer.ClearSegements();
			return result;
		}
		m_BodyBuffer.AddSegment(readBuffer, offset, num, toBeCopied);
		rest = length - num;
		m_FoundHeader = false;
		TRequestInfo result2 = ResolveRequestInfo(m_Header, m_BodyBuffer.ToArrayData(0, m_BodyLength));
		m_BodyBuffer.ClearSegements();
		return result2;
	}

	protected override TRequestInfo ProcessMatchedRequest(byte[] buffer, int offset, int length, bool toBeCopied)
	{
		m_FoundHeader = true;
		m_BodyLength = GetBodyLengthFromHeader(buffer, offset, base.Size);
		if (toBeCopied)
		{
			m_Header = new ArraySegment<byte>(buffer.CloneRange(offset, base.Size));
		}
		else
		{
			m_Header = new ArraySegment<byte>(buffer, offset, base.Size);
		}
		return FixedSizeReceiveFilter<TRequestInfo>.NullRequestInfo;
	}

	private TRequestInfo ResolveRequestInfo(ArraySegment<byte> header, byte[] bodyBuffer)
	{
		return ResolveRequestInfo(header, bodyBuffer, 0, bodyBuffer.Length);
	}

	protected abstract int GetBodyLengthFromHeader(byte[] header, int offset, int length);

	protected abstract TRequestInfo ResolveRequestInfo(ArraySegment<byte> header, byte[] bodyBuffer, int offset, int length);

	public override void Reset()
	{
		base.Reset();
		m_FoundHeader = false;
		m_BodyLength = 0;
	}
}
