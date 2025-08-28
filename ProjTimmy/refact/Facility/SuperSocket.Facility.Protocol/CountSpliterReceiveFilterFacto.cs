using System;
using System.Net;
using SuperSocket.SocketBase;
using SuperSocket.SocketBase.Config;
using SuperSocket.SocketBase.Protocol;

namespace SuperSocket.Facility.Protocol;

public class CountSpliterReceiveFilterFactory<TRequestFilter, TRequestInfo> : IReceiveFilterFactory<TRequestInfo>, IReceiveFilterFactory where TRequestFilter : CountSpliterReceiveFilter<TRequestInfo>, new()where TRequestInfo : IRequestInfo
{
	public IReceiveFilter<TRequestInfo> CreateFilter(IAppServer appServer, IAppSession appSession, IPEndPoint remoteEndPoint)
	{
		IServerConfig config = appServer.Config;
		if (config.MaxRequestLength > config.ReceiveBufferSize)
		{
			throw new Exception("ReceiveBufferSize cannot smaller than MaxRequestLength in this protocol.");
		}
		return new TRequestFilter();
	}
}
public class CountSpliterReceiveFilterFactory<TRequestFilter> : CountSpliterReceiveFilterFactory<TRequestFilter, StringRequestInfo> where TRequestFilter : CountSpliterReceiveFilter<StringRequestInfo>, new()
{
}
public class CountSpliterReceiveFilterFactory : IReceiveFilterFactory<StringRequestInfo>, IReceiveFilterFactory
{
	private readonly byte m_Spliter;

	private readonly int m_SpliterCount;

	public CountSpliterReceiveFilterFactory(byte spliter, int count)
	{
		m_Spliter = spliter;
		m_SpliterCount = count;
	}

	public IReceiveFilter<StringRequestInfo> CreateFilter(IAppServer appServer, IAppSession appSession, IPEndPoint remoteEndPoint)
	{
		return new CountSpliterReceiveFilter(m_Spliter, m_SpliterCount);
	}
}
