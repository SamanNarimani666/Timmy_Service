using System.Net.Sockets;
using SuperSocket.SocketBase;

namespace SuperSocket.SocketEngine;

internal interface IAsyncSocketSession : IAsyncSocketSessionBase, ILoggerProvider
{
	void ProcessReceive(SocketAsyncEventArgs e);
}
