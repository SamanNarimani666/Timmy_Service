using SuperSocket.SocketBase.Protocol;

namespace SuperSocket.SocketBase.Command;

public abstract class CommandBase<TAppSession, TRequestInfo> : ICommand<TAppSession, TRequestInfo>, ICommand where TAppSession : IAppSession, IAppSession<TAppSession, TRequestInfo>, new()where TRequestInfo : IRequestInfo
{
	public virtual string Name => GetType().Name;

	public abstract void ExecuteCommand(TAppSession session, TRequestInfo requestInfo);

	public override string ToString()
	{
		return GetType().AssemblyQualifiedName;
	}
}
