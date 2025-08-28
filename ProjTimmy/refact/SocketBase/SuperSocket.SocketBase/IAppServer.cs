using System;
using System.Collections.Generic;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using SuperSocket.SocketBase.Config;
using SuperSocket.SocketBase.Logging;
using SuperSocket.SocketBase.Protocol;

namespace SuperSocket.SocketBase;

public interface IAppServer : IWorkItem, ILoggerProvider
{
	DateTime StartedTime { get; }

	ListenerInfo[] Listeners { get; }

	object ReceiveFilterFactory { get; }

	IServerConfig Config { get; }

	X509Certificate Certificate { get; }

	SslProtocols BasicSecurity { get; }

	ILogFactory LogFactory { get; }

	IAppSession CreateAppSession(ISocketSession socketSession);

	IAppSession GetAppSessionByID(string sessionID);

	void ResetSessionSecurity(IAppSession session, SslProtocols security);
}
public interface IAppServer<TAppSession> : IAppServer, IWorkItem, ILoggerProvider where TAppSession : IAppSession
{
	event SessionHandler<TAppSession> NewSessionConnected;

	event SessionHandler<TAppSession, CloseReason> SessionClosed;

	IEnumerable<TAppSession> GetSessions(Func<TAppSession, bool> critera);

	IEnumerable<TAppSession> GetAllSessions();
}
public interface IAppServer<TAppSession, TRequestInfo> : IAppServer<TAppSession>, IAppServer, IWorkItem, ILoggerProvider where TAppSession : IAppSession, IAppSession<TAppSession, TRequestInfo>, new()where TRequestInfo : IRequestInfo
{
	event RequestHandler<TAppSession, TRequestInfo> NewRequestReceived;
}
