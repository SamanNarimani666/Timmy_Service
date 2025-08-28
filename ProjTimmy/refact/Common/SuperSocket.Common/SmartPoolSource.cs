namespace SuperSocket.Common;

public class SmartPoolSource : ISmartPoolSource
{
	public object Source { get; private set; }

	public int Count { get; private set; }

	public SmartPoolSource(object source, int itemsCount)
	{
		Source = source;
		Count = itemsCount;
	}
}
