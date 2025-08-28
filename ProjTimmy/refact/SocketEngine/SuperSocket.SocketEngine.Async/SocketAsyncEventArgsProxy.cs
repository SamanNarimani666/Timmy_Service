using System;
using System.Net.Sockets;
using SuperSocket.SocketBase;

namespace SuperSocket.SocketEngine.AsyncSocket;

internal class SocketAsyncEventArgsProxy
{
	public SocketAsyncEventArgs SocketEventArgs { get; private set; }

	public int OrigOffset { get; private set; }

	private SocketAsyncEventArgsProxy()
	{
	}

	public SocketAsyncEventArgsProxy(SocketAsyncEventArgs socketEventArgs)
	{
		SocketEventArgs = socketEventArgs;
		OrigOffset = socketEventArgs.Offset;
		SocketEventArgs.Completed += SocketEventArgs_Completed;
	}

	private static void SocketEventArgs_Completed(object sender, SocketAsyncEventArgs e)
	{
		IAsyncSocketSession socketSession = e.UserToken as IAsyncSocketSession;
		if (socketSession != null)
		{
			if (e.LastOperation != SocketAsyncOperation.Receive)
			{
				throw new ArgumentException("The last operation completed on the socket was not a receive");
			}
			socketSession.AsyncRun(delegate
			{
				socketSession.ProcessReceive(e);
			});
		}
	}

	public void Initialize(IAsyncSocketSession socketSession)
	{
		SocketEventArgs.UserToken = socketSession;
	}

	public void Reset()
	{
		SocketEventArgs.UserToken = null;
	}
}
