using SuperSocket.SocketBase.Logging;

namespace SuperSocket.SocketBase;

public interface ILoggerProvider
{
	ILog Logger { get; }
}
