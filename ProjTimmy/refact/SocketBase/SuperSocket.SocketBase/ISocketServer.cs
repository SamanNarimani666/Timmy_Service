using System.Security.Authentication;
using SuperSocket.Common;

namespace SuperSocket.SocketBase;

public interface ISocketServer
{
	bool IsRunning { get; }

	IPoolInfo SendingQueuePool { get; }

	bool Start();

	void ResetSessionSecurity(IAppSession session, SslProtocols security);

	void Stop();
}
