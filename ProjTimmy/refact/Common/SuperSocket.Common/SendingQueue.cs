using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;

namespace SuperSocket.Common;

public sealed class SendingQueue : IList<ArraySegment<byte>>, ICollection<ArraySegment<byte>>, IEnumerable<ArraySegment<byte>>, IEnumerable
{
	private readonly int m_Offset;

	private readonly int m_Capacity;

	private int m_CurrentCount;

	private ArraySegment<byte>[] m_GlobalQueue;

	private static ArraySegment<byte> m_Null = default(ArraySegment<byte>);

	private int m_UpdatingCount;

	private bool m_ReadOnly;

	private ushort m_TrackID = 1;

	public ushort TrackID => m_TrackID;

	public ArraySegment<byte>[] GlobalQueue => m_GlobalQueue;

	public int Offset => m_Offset;

	public int Capacity => m_Capacity;

	public int Count => m_CurrentCount;

	public int Position { get; set; }

	public ArraySegment<byte> this[int index]
	{
		get
		{
			int num = m_Offset + index;
			ArraySegment<byte> result = m_GlobalQueue[num];
			if (result.Array != null)
			{
				return result;
			}
			SpinWait spinWait = default(SpinWait);
			do
			{
				spinWait.SpinOnce();
				result = m_GlobalQueue[num];
				if (result.Array != null)
				{
					return result;
				}
			}
			while (spinWait.Count <= 50);
			return result;
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public bool IsReadOnly => m_ReadOnly;

	public SendingQueue(ArraySegment<byte>[] globalQueue, int offset, int capacity)
	{
		m_GlobalQueue = globalQueue;
		m_Offset = offset;
		m_Capacity = capacity;
	}

	private bool TryEnqueue(ArraySegment<byte> item, out bool conflict, ushort trackID)
	{
		conflict = false;
		int currentCount = m_CurrentCount;
		if (currentCount >= Capacity)
		{
			return false;
		}
		if (m_ReadOnly)
		{
			return false;
		}
		if (trackID != m_TrackID)
		{
			return false;
		}
		int num = Interlocked.CompareExchange(ref m_CurrentCount, currentCount + 1, currentCount);
		if (num != currentCount)
		{
			conflict = true;
			return false;
		}
		m_GlobalQueue[m_Offset + currentCount] = item;
		return true;
	}

	public bool Enqueue(ArraySegment<byte> item, ushort trackID)
	{
		if (m_ReadOnly)
		{
			return false;
		}
		Interlocked.Increment(ref m_UpdatingCount);
		bool conflict;
		do
		{
			conflict = false;
			if (TryEnqueue(item, out conflict, trackID))
			{
				Interlocked.Decrement(ref m_UpdatingCount);
				return true;
			}
		}
		while (conflict);
		Interlocked.Decrement(ref m_UpdatingCount);
		return false;
	}

	public bool Enqueue(IList<ArraySegment<byte>> items, ushort trackID)
	{
		if (m_ReadOnly)
		{
			return false;
		}
		Interlocked.Increment(ref m_UpdatingCount);
		bool conflict;
		while (!TryEnqueue(items, out conflict, trackID))
		{
			if (!conflict)
			{
				Interlocked.Decrement(ref m_UpdatingCount);
				return false;
			}
		}
		Interlocked.Decrement(ref m_UpdatingCount);
		return true;
	}

	private bool TryEnqueue(IList<ArraySegment<byte>> items, out bool conflict, ushort trackID)
	{
		conflict = false;
		int currentCount = m_CurrentCount;
		int count = items.Count;
		int num = currentCount + count;
		if (num > Capacity)
		{
			return false;
		}
		if (m_ReadOnly)
		{
			return false;
		}
		if (m_TrackID != trackID)
		{
			return false;
		}
		int num2 = Interlocked.CompareExchange(ref m_CurrentCount, num, currentCount);
		if (num2 != currentCount)
		{
			conflict = true;
			return false;
		}
		ArraySegment<byte>[] globalQueue = m_GlobalQueue;
		for (int i = 0; i < items.Count; i++)
		{
			ref ArraySegment<byte> reference = ref globalQueue[m_Offset + currentCount + i];
			reference = items[i];
		}
		return true;
	}

	public void StopEnqueue()
	{
		if (m_ReadOnly)
		{
			return;
		}
		m_ReadOnly = true;
		if (m_UpdatingCount > 0)
		{
			SpinWait spinWait = default(SpinWait);
			spinWait.SpinOnce();
			while (m_UpdatingCount > 0)
			{
				spinWait.SpinOnce();
			}
		}
	}

	public void StartEnqueue()
	{
		m_ReadOnly = false;
	}

	public int IndexOf(ArraySegment<byte> item)
	{
		throw new NotSupportedException();
	}

	public void Insert(int index, ArraySegment<byte> item)
	{
		throw new NotSupportedException();
	}

	public void RemoveAt(int index)
	{
		throw new NotSupportedException();
	}

	public void Add(ArraySegment<byte> item)
	{
		throw new NotSupportedException();
	}

	public void Clear()
	{
		if (m_TrackID >= ushort.MaxValue)
		{
			m_TrackID = 1;
		}
		else
		{
			m_TrackID++;
		}
		for (int i = 0; i < m_CurrentCount; i++)
		{
			ref ArraySegment<byte> reference = ref m_GlobalQueue[m_Offset + i];
			reference = m_Null;
		}
		m_CurrentCount = 0;
		Position = 0;
	}

	public bool Contains(ArraySegment<byte> item)
	{
		throw new NotSupportedException();
	}

	public void CopyTo(ArraySegment<byte>[] array, int arrayIndex)
	{
		for (int i = 0; i < Count; i++)
		{
			ref ArraySegment<byte> reference = ref array[arrayIndex + i];
			reference = this[i];
		}
	}

	public bool Remove(ArraySegment<byte> item)
	{
		throw new NotSupportedException();
	}

	public IEnumerator<ArraySegment<byte>> GetEnumerator()
	{
		throw new NotSupportedException();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		throw new NotSupportedException();
	}
}
