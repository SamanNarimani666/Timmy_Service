namespace SuperSocket.SocketBase.Protocol;

public class BinaryRequestInfo : RequestInfo<byte[]>
{
	public BinaryRequestInfo(string key, byte[] body)
		: base(key, body)
	{
	}
}
