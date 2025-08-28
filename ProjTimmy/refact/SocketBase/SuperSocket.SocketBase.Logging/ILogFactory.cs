namespace SuperSocket.SocketBase.Logging;

public interface ILogFactory
{
	ILog GetLog(string name);
}
