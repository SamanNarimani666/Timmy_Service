using System;
using System.Text;
using SuperSocket.Common;

namespace SuperSocket.SocketBase.Protocol;

public abstract class TerminatorReceiveFilter<TRequestInfo> : ReceiveFilterBase<TRequestInfo>, IOffsetAdapter, IReceiveFilterInitializer where TRequestInfo : IRequestInfo
{
	private readonly SearchMarkState<byte> m_SearchState;

	private IAppSession m_Session;

	protected static readonly TRequestInfo NullRequestInfo = default(TRequestInfo);

	private int m_ParsedLengthInBuffer;

	private int m_OffsetDelta;

	protected IAppSession Session => m_Session;

	int IOffsetAdapter.OffsetDelta => m_OffsetDelta;

	protected TerminatorReceiveFilter(byte[] terminator)
	{
		m_SearchState = new SearchMarkState<byte>(terminator);
	}

	void IReceiveFilterInitializer.Initialize(IAppServer appServer, IAppSession session)
	{
		m_Session = session;
	}

	public override TRequestInfo Filter(byte[] readBuffer, int offset, int length, bool toBeCopied, out int rest)
	{
		rest = 0;
		int matched = m_SearchState.Matched;
		int num = readBuffer.SearchMark(offset, length, m_SearchState);
		if (num < 0)
		{
			if (m_OffsetDelta != m_ParsedLengthInBuffer)
			{
				Buffer.BlockCopy(readBuffer, offset - m_ParsedLengthInBuffer, readBuffer, offset - m_OffsetDelta, m_ParsedLengthInBuffer + length);
				m_ParsedLengthInBuffer += length;
				m_OffsetDelta = m_ParsedLengthInBuffer;
			}
			else
			{
				m_ParsedLengthInBuffer += length;
				if (m_ParsedLengthInBuffer >= m_Session.Config.ReceiveBufferSize)
				{
					AddArraySegment(readBuffer, offset + length - m_ParsedLengthInBuffer, m_ParsedLengthInBuffer, toBeCopied);
					m_ParsedLengthInBuffer = 0;
					m_OffsetDelta = 0;
					return NullRequestInfo;
				}
				m_OffsetDelta += length;
			}
			return NullRequestInfo;
		}
		int num2 = num - offset;
		rest = length - num2 - (m_SearchState.Mark.Length - matched);
		TRequestInfo result;
		if (num2 > 0)
		{
			if (base.BufferSegments != null && base.BufferSegments.Count > 0)
			{
				AddArraySegment(readBuffer, offset - m_ParsedLengthInBuffer, num2 + m_ParsedLengthInBuffer, toBeCopied);
				result = ProcessMatchedRequest(base.BufferSegments, 0, base.BufferSegments.Count);
			}
			else
			{
				result = ProcessMatchedRequest(readBuffer, offset - m_ParsedLengthInBuffer, num2 + m_ParsedLengthInBuffer);
			}
		}
		else if (matched > 0)
		{
			if (m_ParsedLengthInBuffer > 0)
			{
				if (m_ParsedLengthInBuffer < matched)
				{
					base.BufferSegments.TrimEnd(matched - m_ParsedLengthInBuffer);
					result = ProcessMatchedRequest(base.BufferSegments, 0, base.BufferSegments.Count);
				}
				else if (base.BufferSegments != null && base.BufferSegments.Count > 0)
				{
					AddArraySegment(readBuffer, offset - m_ParsedLengthInBuffer, m_ParsedLengthInBuffer - matched, toBeCopied);
					result = ProcessMatchedRequest(base.BufferSegments, 0, base.BufferSegments.Count);
				}
				else
				{
					result = ProcessMatchedRequest(readBuffer, offset - m_ParsedLengthInBuffer, m_ParsedLengthInBuffer - matched);
				}
			}
			else
			{
				base.BufferSegments.TrimEnd(matched);
				result = ProcessMatchedRequest(base.BufferSegments, 0, base.BufferSegments.Count);
			}
		}
		else if (base.BufferSegments != null && base.BufferSegments.Count > 0)
		{
			if (m_ParsedLengthInBuffer > 0)
			{
				base.BufferSegments.AddSegment(readBuffer, offset, m_ParsedLengthInBuffer);
			}
			result = ProcessMatchedRequest(base.BufferSegments, 0, base.BufferSegments.Count);
		}
		else
		{
			result = ProcessMatchedRequest(readBuffer, offset - m_ParsedLengthInBuffer, m_ParsedLengthInBuffer);
		}
		InternalReset();
		if (rest == 0)
		{
			m_OffsetDelta = 0;
		}
		else
		{
			m_OffsetDelta += length - rest;
		}
		return result;
	}

	private void InternalReset()
	{
		m_ParsedLengthInBuffer = 0;
		m_SearchState.Matched = 0;
		base.Reset();
	}

	public override void Reset()
	{
		InternalReset();
		m_OffsetDelta = 0;
	}

	private TRequestInfo ProcessMatchedRequest(ArraySegmentList data, int offset, int length)
	{
		byte[] data2 = data.ToArrayData(offset, length);
		return ProcessMatchedRequest(data2, 0, length);
	}

	protected abstract TRequestInfo ProcessMatchedRequest(byte[] data, int offset, int length);
}
public class TerminatorReceiveFilter : TerminatorReceiveFilter<StringRequestInfo>
{
	private readonly Encoding m_Encoding;

	private readonly IRequestInfoParser<StringRequestInfo> m_RequestParser;

	public TerminatorReceiveFilter(byte[] terminator, Encoding encoding)
		: this(terminator, encoding, BasicRequestInfoParser.DefaultInstance)
	{
	}

	public TerminatorReceiveFilter(byte[] terminator, Encoding encoding, IRequestInfoParser<StringRequestInfo> requestParser)
		: base(terminator)
	{
		m_Encoding = encoding;
		m_RequestParser = requestParser;
	}

	protected override StringRequestInfo ProcessMatchedRequest(byte[] data, int offset, int length)
	{
		if (length == 0)
		{
			return m_RequestParser.ParseRequestInfo(string.Empty);
		}
		return m_RequestParser.ParseRequestInfo(m_Encoding.GetString(data, offset, length));
	}
}
