using System.Net.Sockets;

namespace SuperSocket.SocketEngine;

internal delegate void NewClientAcceptHandler(ISocketListener listener, Socket client, object state);
