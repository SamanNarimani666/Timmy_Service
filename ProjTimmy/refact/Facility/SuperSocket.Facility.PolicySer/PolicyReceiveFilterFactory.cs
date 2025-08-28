using System.Net;
using SuperSocket.SocketBase;
using SuperSocket.SocketBase.Protocol;

namespace SuperSocket.Facility.PolicyServer;

internal class PolicyReceiveFilterFactory : IReceiveFilterFactory<BinaryRequestInfo>, IReceiveFilterFactory
{
	public int FixRequestSize { get; private set; }

	public PolicyReceiveFilterFactory(int fixRequestSize)
	{
		FixRequestSize = fixRequestSize;
	}

	public IReceiveFilter<BinaryRequestInfo> CreateFilter(IAppServer appServer, IAppSession appSession, IPEndPoint remoteEndPoint)
	{
		return new PolicyReceiveFilter(FixRequestSize);
	}
}
