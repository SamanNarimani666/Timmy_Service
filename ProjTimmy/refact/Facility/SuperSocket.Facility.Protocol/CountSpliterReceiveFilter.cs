using System;
using System.Text;
using SuperSocket.SocketBase.Protocol;

namespace SuperSocket.Facility.Protocol;

public abstract class CountSpliterReceiveFilter<TRequestInfo> : IReceiveFilter<TRequestInfo>, IOffsetAdapter where TRequestInfo : IRequestInfo
{
	private int m_Total;

	private int m_SpliterFoundCount;

	private readonly byte m_Spliter;

	private readonly int m_SpliterCount;

	protected static readonly TRequestInfo NullRequestInfo = default(TRequestInfo);

	public int LeftBufferSize => m_Total;

	public IReceiveFilter<TRequestInfo> NextReceiveFilter => null;

	public int OffsetDelta { get; private set; }

	public FilterState State { get; protected set; }

	protected CountSpliterReceiveFilter(byte spliter, int spliterCount)
	{
		m_Spliter = spliter;
		m_SpliterCount = spliterCount;
	}

	public TRequestInfo Filter(byte[] readBuffer, int offset, int length, bool toBeCopied, out int rest)
	{
		int num = 0;
		for (int i = 0; i < length; i++)
		{
			if (readBuffer[offset + i] == m_Spliter)
			{
				m_SpliterFoundCount++;
				if (m_SpliterFoundCount == m_SpliterCount)
				{
					num = i + 1;
					break;
				}
			}
		}
		if (num == 0)
		{
			if (OffsetDelta != m_Total)
			{
				Buffer.BlockCopy(readBuffer, offset - m_Total, readBuffer, offset - OffsetDelta, m_Total + length);
				m_Total += length;
				OffsetDelta = m_Total;
			}
			else
			{
				m_Total += length;
				OffsetDelta += length;
			}
			rest = 0;
			return NullRequestInfo;
		}
		rest = length - num;
		int length2 = m_Total + num;
		TRequestInfo result = ProcessMatchedRequest(readBuffer, offset - m_Total, length2);
		InternalReset();
		if (rest == 0)
		{
			OffsetDelta = 0;
		}
		else
		{
			OffsetDelta += num;
		}
		return result;
	}

	protected abstract TRequestInfo ProcessMatchedRequest(byte[] readBuffer, int offset, int length);

	private void InternalReset()
	{
		m_Total = 0;
		m_SpliterFoundCount = 0;
	}

	public void Reset()
	{
		InternalReset();
		OffsetDelta = 0;
	}
}
public class CountSpliterReceiveFilter : CountSpliterReceiveFilter<StringRequestInfo>
{
	private readonly Encoding m_Encoding;

	private readonly int m_KeyIndex;

	private readonly char m_Spliter;

	public CountSpliterReceiveFilter(byte spliter, int spliterCount)
		: this(spliter, spliterCount, Encoding.ASCII)
	{
	}

	public CountSpliterReceiveFilter(byte spliter, int spliterCount, Encoding encoding)
		: this(spliter, spliterCount, encoding, 0)
	{
	}

	public CountSpliterReceiveFilter(byte spliter, int spliterCount, Encoding encoding, int keyIndex)
		: base(spliter, spliterCount)
	{
		m_Encoding = encoding;
		m_KeyIndex = keyIndex;
		m_Spliter = (char)spliter;
	}

	protected override StringRequestInfo ProcessMatchedRequest(byte[] readBuffer, int offset, int length)
	{
		string @string = m_Encoding.GetString(readBuffer, offset + 1, length - 2);
		string[] array = @string.Split(m_Spliter);
		return new StringRequestInfo(array[m_KeyIndex], @string, array);
	}
}
