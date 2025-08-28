namespace SuperSocket.SocketBase;

public delegate void SessionHandler<TAppSession>(TAppSession session) where TAppSession : IAppSession;
public delegate void SessionHandler<TAppSession, TParam>(TAppSession session, TParam value) where TAppSession : IAppSession;
