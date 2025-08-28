using SuperSocket.SocketBase.Protocol;

namespace SuperWebSocket.Protocol;

internal class PlainFragment : IWebSocketFragment, IRequestInfo
{
	public string Message { get; private set; }

	public string Key => "-2";

	public PlainFragment(string message)
	{
		Message = message;
	}
}
