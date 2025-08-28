using SuperSocket.SocketBase.Protocol;

namespace SuperSocket.SocketBase;

public interface IRequestHandler<TRequestInfo> where TRequestInfo : IRequestInfo
{
	void ExecuteCommand(IAppSession session, TRequestInfo requestInfo);
}
