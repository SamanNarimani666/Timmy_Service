namespace SuperSocket.SocketBase.Logging;

public class ConsoleLogFactory : ILogFactory
{
	public ILog GetLog(string name)
	{
		return new ConsoleLog(name);
	}
}
