using SuperSocket.SocketBase;
using SuperSocket.SocketBase.Protocol;

namespace SuperWebSocket.Protocol;

public abstract class WebSocketReceiveFilterBase : ReceiveFilterBase<IWebSocketFragment>
{
	protected const int SecKey3Len = 8;

	private readonly IWebSocketSession m_Session;

	internal IWebSocketSession Session => m_Session;

	protected static IWebSocketFragment HandshakeRequestInfo { get; private set; }

	static WebSocketReceiveFilterBase()
	{
		HandshakeRequestInfo = new HandshakeRequest();
	}

	protected WebSocketReceiveFilterBase(IWebSocketSession session)
	{
		m_Session = session;
	}

	protected WebSocketReceiveFilterBase(WebSocketReceiveFilterBase previousReceiveFilter)
		: base((ReceiveFilterBase<IWebSocketFragment>)previousReceiveFilter)
	{
		m_Session = previousReceiveFilter.Session;
	}

	protected bool Handshake(IProtocolProcessor protocolProcessor, IWebSocketSession session)
	{
		if (!protocolProcessor.Handshake(session, this, out var dataFrameReader))
		{
			session.Close(CloseReason.ServerClosing);
			return false;
		}
		if (dataFrameReader == null)
		{
			base.NextReceiveFilter = this;
			return false;
		}
		base.NextReceiveFilter = dataFrameReader;
		return true;
	}
}
