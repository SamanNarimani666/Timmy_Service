using System.Net;

namespace SuperSocket.SocketBase;

public interface ISessionBase
{
	string SessionID { get; }

	IPEndPoint RemoteEndPoint { get; }
}
