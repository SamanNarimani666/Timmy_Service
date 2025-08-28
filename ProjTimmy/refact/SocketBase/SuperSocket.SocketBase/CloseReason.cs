namespace SuperSocket.SocketBase;

public enum CloseReason
{
	Unknown,
	ServerShutdown,
	ClientClosing,
	ServerClosing,
	ApplicationError,
	SocketError,
	TimeOut,
	ProtocolError,
	InternalError
}
