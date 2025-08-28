using System;
using System.Collections.Concurrent;
using System.Threading;

namespace SuperSocket.Common;

public class SmartPool<T> : ISmartPool<T>, IPoolInfo
{
	private ConcurrentStack<T> m_GlobalStack;

	private ISmartPoolSource[] m_ItemsSource;

	private int m_CurrentSourceCount;

	private ISmartPoolSourceCreator<T> m_SourceCreator;

	private int m_MinPoolSize;

	private int m_MaxPoolSize;

	private int m_TotalItemsCount;

	private int m_IsIncreasing;

	public int MinPoolSize => m_MinPoolSize;

	public int MaxPoolSize => m_MaxPoolSize;

	public int AvialableItemsCount => m_GlobalStack.Count;

	public int TotalItemsCount => m_TotalItemsCount;

	public void Initialize(int minPoolSize, int maxPoolSize, ISmartPoolSourceCreator<T> sourceCreator)
	{
		m_MinPoolSize = minPoolSize;
		m_MaxPoolSize = maxPoolSize;
		m_SourceCreator = sourceCreator;
		m_GlobalStack = new ConcurrentStack<T>();
		int num = 0;
		if (minPoolSize != maxPoolSize)
		{
			int num2 = minPoolSize;
			while (true)
			{
				num++;
				int num3 = num2 * 2;
				if (num3 >= maxPoolSize)
				{
					break;
				}
				num2 = num3;
			}
		}
		m_ItemsSource = new ISmartPoolSource[num + 1];
		m_ItemsSource[0] = sourceCreator.Create(minPoolSize, out var poolItems);
		m_CurrentSourceCount = 1;
		for (int i = 0; i < poolItems.Length; i++)
		{
			m_GlobalStack.Push(poolItems[i]);
		}
		m_TotalItemsCount = m_MinPoolSize;
	}

	public void Push(T item)
	{
		m_GlobalStack.Push(item);
	}

	private bool TryPopWithWait(out T item, int waitTicks)
	{
		SpinWait spinWait = default(SpinWait);
		do
		{
			spinWait.SpinOnce();
			if (m_GlobalStack.TryPop(out item))
			{
				return true;
			}
		}
		while (spinWait.Count < waitTicks);
		return false;
	}

	public bool TryGet(out T item)
	{
		if (m_GlobalStack.TryPop(out item))
		{
			return true;
		}
		int currentSourceCount = m_CurrentSourceCount;
		if (currentSourceCount >= m_ItemsSource.Length)
		{
			return TryPopWithWait(out item, 100);
		}
		int isIncreasing = m_IsIncreasing;
		if (isIncreasing == 1)
		{
			return TryPopWithWait(out item, 100);
		}
		if (Interlocked.CompareExchange(ref m_IsIncreasing, 1, isIncreasing) != isIncreasing)
		{
			return TryPopWithWait(out item, 100);
		}
		IncreaseCapacity();
		m_IsIncreasing = 0;
		if (!m_GlobalStack.TryPop(out item))
		{
			return false;
		}
		return true;
	}

	private void IncreaseCapacity()
	{
		int num = Math.Min(m_TotalItemsCount, m_MaxPoolSize - m_TotalItemsCount);
		m_ItemsSource[m_CurrentSourceCount] = m_SourceCreator.Create(num, out var poolItems);
		m_TotalItemsCount += num;
		for (int i = 0; i < poolItems.Length; i++)
		{
			m_GlobalStack.Push(poolItems[i]);
		}
	}
}
