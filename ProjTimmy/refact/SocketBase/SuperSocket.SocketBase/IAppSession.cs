using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using SuperSocket.SocketBase.Config;
using SuperSocket.SocketBase.Logging;
using SuperSocket.SocketBase.Protocol;

namespace SuperSocket.SocketBase;

public interface IAppSession : ISessionBase
{
	IAppServer AppServer { get; }

	ISocketSession SocketSession { get; }

	IDictionary<object, object> Items { get; }

	IServerConfig Config { get; }

	IPEndPoint LocalEndPoint { get; }

	DateTime LastActiveTime { get; set; }

	DateTime StartTime { get; }

	bool Connected { get; }

	Encoding Charset { get; set; }

	string PrevCommand { get; set; }

	string CurrentCommand { get; set; }

	ILog Logger { get; }

	void Close();

	void Close(CloseReason reason);

	int ProcessRequest(byte[] readBuffer, int offset, int length, bool toBeCopied);

	void StartSession();
}
public interface IAppSession<TAppSession, TRequestInfo> : IAppSession, ISessionBase where TAppSession : IAppSession, IAppSession<TAppSession, TRequestInfo>, new()where TRequestInfo : IRequestInfo
{
	void Initialize(IAppServer<TAppSession, TRequestInfo> server, ISocketSession socketSession);
}
