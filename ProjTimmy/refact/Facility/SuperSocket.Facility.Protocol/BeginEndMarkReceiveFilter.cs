using System;
using SuperSocket.Common;
using SuperSocket.SocketBase.Protocol;

namespace SuperSocket.Facility.Protocol;

public abstract class BeginEndMarkReceiveFilter<TRequestInfo> : ReceiveFilterBase<TRequestInfo> where TRequestInfo : IRequestInfo
{
	private readonly SearchMarkState<byte> m_BeginSearchState;

	private readonly SearchMarkState<byte> m_EndSearchState;

	private bool m_FoundBegin;

	protected TRequestInfo NullRequestInfo = default(TRequestInfo);

	protected BeginEndMarkReceiveFilter(byte[] beginMark, byte[] endMark)
	{
		m_BeginSearchState = new SearchMarkState<byte>(beginMark);
		m_EndSearchState = new SearchMarkState<byte>(endMark);
	}

	public override TRequestInfo Filter(byte[] readBuffer, int offset, int length, bool toBeCopied, out int rest)
	{
		rest = 0;
		int num = 0;
		int num3;
		int length2;
		if (!m_FoundBegin)
		{
			num = m_BeginSearchState.Matched;
			int num2 = readBuffer.SearchMark(offset, length, m_BeginSearchState);
			if (num2 < 0)
			{
				if (num > 0 || (m_BeginSearchState.Matched > 0 && length != m_BeginSearchState.Matched))
				{
					base.State = FilterState.Error;
					return NullRequestInfo;
				}
				return NullRequestInfo;
			}
			if (num2 != offset)
			{
				base.State = FilterState.Error;
				return NullRequestInfo;
			}
			m_FoundBegin = true;
			num3 = num2 + m_BeginSearchState.Mark.Length - num;
			if (offset + length <= num3)
			{
				AddArraySegment(m_BeginSearchState.Mark, 0, m_BeginSearchState.Mark.Length, toBeCopied: false);
				return NullRequestInfo;
			}
			length2 = offset + length - num3;
		}
		else
		{
			num3 = offset;
			length2 = length;
		}
		while (true)
		{
			int matched = m_EndSearchState.Matched;
			int num4 = readBuffer.SearchMark(num3, length2, m_EndSearchState);
			if (num4 < 0)
			{
				rest = 0;
				if (num > 0)
				{
					AddArraySegment(m_BeginSearchState.Mark, 0, num, toBeCopied: false);
				}
				AddArraySegment(readBuffer, offset, length, toBeCopied);
				return NullRequestInfo;
			}
			int num5 = num4 - offset + m_EndSearchState.Mark.Length - matched;
			rest = length - num5;
			byte[] array = new byte[base.BufferSegments.Count + num + num5];
			if (base.BufferSegments.Count > 0)
			{
				base.BufferSegments.CopyTo(array, 0, 0, base.BufferSegments.Count);
			}
			if (num > 0)
			{
				Array.Copy(m_BeginSearchState.Mark, 0, array, base.BufferSegments.Count, num);
			}
			Array.Copy(readBuffer, offset, array, base.BufferSegments.Count + num, num5);
			TRequestInfo val = ProcessMatchedRequest(array, 0, array.Length);
			if (!object.ReferenceEquals(val, NullRequestInfo))
			{
				Reset();
				return val;
			}
			if (rest <= 0)
			{
				break;
			}
			num3 = num4 + m_EndSearchState.Mark.Length;
			length2 = rest;
		}
		if (num > 0)
		{
			AddArraySegment(m_BeginSearchState.Mark, 0, num, toBeCopied: false);
		}
		AddArraySegment(readBuffer, offset, length, toBeCopied);
		return NullRequestInfo;
	}

	protected abstract TRequestInfo ProcessMatchedRequest(byte[] readBuffer, int offset, int length);

	public override void Reset()
	{
		m_BeginSearchState.Matched = 0;
		m_EndSearchState.Matched = 0;
		m_FoundBegin = false;
		base.Reset();
	}
}
