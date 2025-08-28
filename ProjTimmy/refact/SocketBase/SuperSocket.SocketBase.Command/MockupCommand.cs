using SuperSocket.SocketBase.Protocol;

namespace SuperSocket.SocketBase.Command;

public class MockupCommand<TAppSession, TRequestInfo> : ICommand<TAppSession, TRequestInfo>, ICommand where TAppSession : IAppSession where TRequestInfo : IRequestInfo
{
	public string Name { get; private set; }

	public MockupCommand(string name)
	{
		Name = name;
	}

	public void ExecuteCommand(TAppSession session, TRequestInfo requestInfo)
	{
	}
}
