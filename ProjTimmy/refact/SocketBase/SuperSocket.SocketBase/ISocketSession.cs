using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Security.Authentication;

namespace SuperSocket.SocketBase;

public interface ISocketSession : ISessionBase
{
	Socket Client { get; }

	IPEndPoint LocalEndPoint { get; }

	SslProtocols SecureProtocol { get; set; }

	Action<ISocketSession, CloseReason> Closed { get; set; }

	IAppSession AppSession { get; }

	int OrigReceiveOffset { get; }

	void Initialize(IAppSession appSession);

	void Start();

	void Close(CloseReason reason);

	bool TrySend(IList<ArraySegment<byte>> segments);

	bool TrySend(ArraySegment<byte> segment);

	void ApplySecureProtocol();
}
