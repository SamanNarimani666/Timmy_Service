using SuperSocket.SocketBase.Protocol;

namespace SuperWebSocket.SubProtocol;

public class SubRequestInfo : RequestInfo<string>, ISubRequestInfo, IRequestInfo
{
	public string Token { get; private set; }

	public SubRequestInfo(string key, string token, string data)
		: base(key, data)
	{
		Token = token;
	}
}
