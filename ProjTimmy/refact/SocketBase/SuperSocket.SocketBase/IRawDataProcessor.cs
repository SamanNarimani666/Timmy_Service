using System;

namespace SuperSocket.SocketBase;

public interface IRawDataProcessor<TAppSession> where TAppSession : IAppSession
{
	event Func<TAppSession, byte[], int, int, bool> RawDataReceived;
}
