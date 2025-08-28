namespace SuperSocket.Common;

public interface ISmartPool<T> : IPoolInfo
{
	void Initialize(int minPoolSize, int maxPoolSize, ISmartPoolSourceCreator<T> sourceCreator);

	void Push(T item);

	bool TryGet(out T item);
}
