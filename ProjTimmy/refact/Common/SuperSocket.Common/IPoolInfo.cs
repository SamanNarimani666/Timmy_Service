namespace SuperSocket.Common;

public interface IPoolInfo
{
	int MinPoolSize { get; }

	int MaxPoolSize { get; }

	int AvialableItemsCount { get; }

	int TotalItemsCount { get; }
}
