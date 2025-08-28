using System.Net;

namespace SuperSocket.SocketBase;

public interface IConnectionFilter
{
	string Name { get; }

	bool Initialize(string name, IAppServer appServer);

	bool AllowConnect(IPEndPoint remoteAddress);
}
