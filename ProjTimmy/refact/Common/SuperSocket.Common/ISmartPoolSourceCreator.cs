namespace SuperSocket.Common;

public interface ISmartPoolSourceCreator<T>
{
	ISmartPoolSource Create(int size, out T[] poolItems);
}
