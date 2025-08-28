using System.Net.Sockets;
using SuperSocket.SocketBase;
using SuperSocket.SocketEngine.AsyncSocket;

namespace SuperSocket.SocketEngine;

internal interface IAsyncSocketSessionBase : ILoggerProvider
{
	SocketAsyncEventArgsProxy SocketAsyncProxy { get; }

	Socket Client { get; }
}
