using SuperSocket.SocketBase.Protocol;

namespace SuperSocket.SocketBase.Command;

public interface ICommand
{
	string Name { get; }
}
public interface ICommand<TAppSession, TRequestInfo> : ICommand where TAppSession : IAppSession where TRequestInfo : IRequestInfo
{
	void ExecuteCommand(TAppSession session, TRequestInfo requestInfo);
}
