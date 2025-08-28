using System;

namespace SuperSocket.Common;

public class SendingQueueSourceCreator : ISmartPoolSourceCreator<SendingQueue>
{
	private int m_SendingQueueSize;

	public SendingQueueSourceCreator(int sendingQueueSize)
	{
		m_SendingQueueSize = sendingQueueSize;
	}

	public ISmartPoolSource Create(int size, out SendingQueue[] poolItems)
	{
		ArraySegment<byte>[] array = new ArraySegment<byte>[size * m_SendingQueueSize];
		poolItems = new SendingQueue[size];
		for (int i = 0; i < size; i++)
		{
			poolItems[i] = new SendingQueue(array, i * m_SendingQueueSize, m_SendingQueueSize);
		}
		return new SmartPoolSource(array, size);
	}
}
