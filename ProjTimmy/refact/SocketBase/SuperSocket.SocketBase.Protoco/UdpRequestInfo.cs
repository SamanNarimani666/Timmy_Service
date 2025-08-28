namespace SuperSocket.SocketBase.Protocol;

public class UdpRequestInfo : IRequestInfo
{
	public string Key { get; private set; }

	public string SessionID { get; private set; }

	public UdpRequestInfo(string key, string sessionID)
	{
		Key = key;
		SessionID = sessionID;
	}
}
