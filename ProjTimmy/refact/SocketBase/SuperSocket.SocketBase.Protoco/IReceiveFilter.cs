namespace SuperSocket.SocketBase.Protocol;

public interface IReceiveFilter<TRequestInfo> where TRequestInfo : IRequestInfo
{
	int LeftBufferSize { get; }

	IReceiveFilter<TRequestInfo> NextReceiveFilter { get; }

	FilterState State { get; }

	TRequestInfo Filter(byte[] readBuffer, int offset, int length, bool toBeCopied, out int rest);

	void Reset();
}
