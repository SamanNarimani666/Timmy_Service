using SuperSocket.SocketBase;
using SuperSocket.SocketBase.Logging;
using SuperSocket.SocketBase.Protocol;
using SuperWebSocket.Config;

namespace SuperWebSocket.SubProtocol;

public abstract class SubProtocolBase<TWebSocketSession> : ISubProtocol<TWebSocketSession> where TWebSocketSession : WebSocketSession<TWebSocketSession>, new()
{
	public string Name { get; private set; }

	public IRequestInfoParser<SubRequestInfo> SubRequestParser { get; protected set; }

	private SubProtocolBase()
	{
	}

	public SubProtocolBase(string name)
	{
		Name = name;
	}

	public abstract bool Initialize(IAppServer appServer, SubProtocolConfig protocolConfig, ILog logger);

	public abstract bool TryGetCommand(string name, out ISubCommand<TWebSocketSession> command);
}
