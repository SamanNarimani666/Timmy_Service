using System;
using System.Collections.Generic;
using System.Net;
using System.Security.Authentication;
using System.Text;
using System.Threading;
using SuperSocket.SocketBase.Config;
using SuperSocket.SocketBase.Logging;
using SuperSocket.SocketBase.Protocol;

namespace SuperSocket.SocketBase;

public abstract class AppSession<TAppSession, TRequestInfo> : IAppSession<TAppSession, TRequestInfo>, IAppSession, ISessionBase where TAppSession : AppSession<TAppSession, TRequestInfo>, IAppSession, new()where TRequestInfo : class, IRequestInfo
{
	private IDictionary<object, object> m_Items;

	private bool m_Connected;

	private IReceiveFilter<TRequestInfo> m_ReceiveFilter;

	public virtual AppServerBase<TAppSession, TRequestInfo> AppServer { get; private set; }

	IAppServer IAppSession.AppServer => AppServer;

	public Encoding Charset { get; set; }

	public IDictionary<object, object> Items
	{
		get
		{
			if (m_Items == null)
			{
				m_Items = new Dictionary<object, object>(10);
			}
			return m_Items;
		}
	}

	public bool Connected
	{
		get
		{
			return m_Connected;
		}
		internal set
		{
			m_Connected = value;
		}
	}

	public string PrevCommand { get; set; }

	public string CurrentCommand { get; set; }

	public SslProtocols SecureProtocol
	{
		get
		{
			return SocketSession.SecureProtocol;
		}
		set
		{
			SocketSession.SecureProtocol = value;
		}
	}

	public IPEndPoint LocalEndPoint => SocketSession.LocalEndPoint;

	public IPEndPoint RemoteEndPoint => SocketSession.RemoteEndPoint;

	public ILog Logger => AppServer.Logger;

	public DateTime LastActiveTime { get; set; }

	public DateTime StartTime { get; private set; }

	public string SessionID { get; private set; }

	public ISocketSession SocketSession { get; private set; }

	public IServerConfig Config => AppServer.Config;

	public AppSession()
	{
		StartTime = DateTime.Now;
		LastActiveTime = StartTime;
		Charset = Encoding.UTF8;
	}

	public virtual void Initialize(IAppServer<TAppSession, TRequestInfo> appServer, ISocketSession socketSession)
	{
		AppServerBase<TAppSession, TRequestInfo> appServerBase2 = (AppServer = (AppServerBase<TAppSession, TRequestInfo>)appServer);
		SocketSession = socketSession;
		SessionID = socketSession.SessionID;
		m_Connected = true;
		m_ReceiveFilter = appServerBase2.ReceiveFilterFactory.CreateFilter(appServer, this, socketSession.RemoteEndPoint);
		if (m_ReceiveFilter is IReceiveFilterInitializer receiveFilterInitializer)
		{
			receiveFilterInitializer.Initialize(appServerBase2, this);
		}
		OnInit();
	}

	void IAppSession.StartSession()
	{
		OnSessionStarted();
	}

	protected virtual void OnInit()
	{
	}

	protected virtual void OnSessionStarted()
	{
	}

	protected internal virtual void OnSessionClosed(CloseReason reason)
	{
	}

	protected virtual void HandleException(Exception e)
	{
		Logger.Error(this, e);
		Close(CloseReason.ApplicationError);
	}

	protected virtual void HandleUnknownRequest(TRequestInfo requestInfo)
	{
	}

	internal void InternalHandleUnknownRequest(TRequestInfo requestInfo)
	{
		HandleUnknownRequest(requestInfo);
	}

	internal void InternalHandleExcetion(Exception e)
	{
		HandleException(e);
	}

	public virtual void Close(CloseReason reason)
	{
		SocketSession.Close(reason);
	}

	public virtual void Close()
	{
		Close(CloseReason.ServerClosing);
	}

	public virtual bool TrySend(string message)
	{
		byte[] bytes = Charset.GetBytes(message);
		return InternalTrySend(new ArraySegment<byte>(bytes, 0, bytes.Length));
	}

	public virtual void Send(string message)
	{
		byte[] bytes = Charset.GetBytes(message);
		Send(bytes, 0, bytes.Length);
	}

	[Obsolete("Use 'Send(string message)' instead")]
	public virtual void SendResponse(string message)
	{
		Send(message);
	}

	public virtual bool TrySend(byte[] data, int offset, int length)
	{
		return InternalTrySend(new ArraySegment<byte>(data, offset, length));
	}

	public virtual void Send(byte[] data, int offset, int length)
	{
		InternalSend(new ArraySegment<byte>(data, offset, length));
	}

	[Obsolete("Use 'Send(byte[] data, int offset, int length)' instead")]
	public virtual void SendResponse(byte[] data, int offset, int length)
	{
		Send(data, offset, length);
	}

	private bool InternalTrySend(ArraySegment<byte> segment)
	{
		if (!SocketSession.TrySend(segment))
		{
			return false;
		}
		LastActiveTime = DateTime.Now;
		return true;
	}

	public virtual bool TrySend(ArraySegment<byte> segment)
	{
		if (!m_Connected)
		{
			return false;
		}
		return InternalTrySend(segment);
	}

	private void InternalSend(ArraySegment<byte> segment)
	{
		if (!m_Connected || InternalTrySend(segment))
		{
			return;
		}
		SpinWait spinWait = default(SpinWait);
		while (m_Connected)
		{
			spinWait.SpinOnce();
			if (InternalTrySend(segment))
			{
				break;
			}
		}
	}

	public virtual void Send(ArraySegment<byte> segment)
	{
		InternalSend(segment);
	}

	[Obsolete("Use 'Send(ArraySegment<byte> segment)' instead")]
	public virtual void SendResponse(ArraySegment<byte> segment)
	{
		InternalSend(segment);
	}

	private bool InternalTrySend(IList<ArraySegment<byte>> segments)
	{
		if (!SocketSession.TrySend(segments))
		{
			return false;
		}
		LastActiveTime = DateTime.Now;
		return true;
	}

	public virtual bool TrySend(IList<ArraySegment<byte>> segments)
	{
		if (!m_Connected)
		{
			return false;
		}
		return InternalTrySend(segments);
	}

	private void InternalSend(IList<ArraySegment<byte>> segments)
	{
		if (!m_Connected || InternalTrySend(segments))
		{
			return;
		}
		SpinWait spinWait = default(SpinWait);
		while (m_Connected)
		{
			spinWait.SpinOnce();
			if (InternalTrySend(segments))
			{
				break;
			}
		}
	}

	public virtual void Send(IList<ArraySegment<byte>> segments)
	{
		InternalSend(segments);
	}

	[Obsolete("Use 'Send(IList<ArraySegment<byte>> segments)' instead")]
	public virtual void SendResponse(IList<ArraySegment<byte>> segments)
	{
		InternalSend(segments);
	}

	public virtual void Send(string message, params object[] paramValues)
	{
		byte[] bytes = Charset.GetBytes(string.Format(message, paramValues));
		InternalSend(new ArraySegment<byte>(bytes, 0, bytes.Length));
	}

	[Obsolete("Use 'Send(string message, params object[] paramValues)' instead")]
	public virtual void SendResponse(string message, params object[] paramValues)
	{
		byte[] bytes = Charset.GetBytes(string.Format(message, paramValues));
		InternalSend(new ArraySegment<byte>(bytes, 0, bytes.Length));
	}

	protected void SetNextReceiveFilter(IReceiveFilter<TRequestInfo> nextReceiveFilter)
	{
		m_ReceiveFilter = nextReceiveFilter;
	}

	private TRequestInfo FilterRequest(byte[] readBuffer, int offset, int length, bool toBeCopied, out int rest, out int offsetDelta)
	{
		if (!AppServer.OnRawDataReceived(this, readBuffer, offset, length))
		{
			rest = 0;
			offsetDelta = 0;
			return null;
		}
		TRequestInfo val = m_ReceiveFilter.Filter(readBuffer, offset, length, toBeCopied, out rest);
		if (m_ReceiveFilter.State == FilterState.Error)
		{
			rest = 0;
			offsetDelta = 0;
			Close(CloseReason.ProtocolError);
			return null;
		}
		offsetDelta = (m_ReceiveFilter as IOffsetAdapter)?.OffsetDelta ?? 0;
		if (val == null)
		{
			int leftBufferSize = m_ReceiveFilter.LeftBufferSize;
			if (leftBufferSize >= AppServer.Config.MaxRequestLength)
			{
				if (Logger.IsErrorEnabled)
				{
					Logger.Error(this, $"Max request length: {AppServer.Config.MaxRequestLength}, current processed length: {leftBufferSize}");
				}
				Close(CloseReason.ProtocolError);
				return null;
			}
		}
		if (m_ReceiveFilter.NextReceiveFilter != null)
		{
			m_ReceiveFilter = m_ReceiveFilter.NextReceiveFilter;
		}
		return val;
	}

	int IAppSession.ProcessRequest(byte[] readBuffer, int offset, int length, bool toBeCopied)
	{
		int offsetDelta;
		while (true)
		{
			int rest;
			TRequestInfo val = FilterRequest(readBuffer, offset, length, toBeCopied, out rest, out offsetDelta);
			if (val != null)
			{
				try
				{
					AppServer.ExecuteCommand(this, val);
				}
				catch (Exception e)
				{
					HandleException(e);
				}
			}
			if (rest <= 0)
			{
				break;
			}
			offset = offset + length - rest;
			length = rest;
		}
		return offsetDelta;
	}
}
public abstract class AppSession<TAppSession> : AppSession<TAppSession, StringRequestInfo> where TAppSession : AppSession<TAppSession, StringRequestInfo>, IAppSession, new()
{
	private bool m_AppendNewLineForResponse;

	private static string m_NewLine = "\r\n";

	public AppSession()
		: this(appendNewLineForResponse: true)
	{
	}

	public AppSession(bool appendNewLineForResponse)
	{
		m_AppendNewLineForResponse = appendNewLineForResponse;
	}

	protected override void HandleUnknownRequest(StringRequestInfo requestInfo)
	{
		Send("Unknown request: " + requestInfo.Key);
	}

	protected virtual string ProcessSendingMessage(string rawMessage)
	{
		if (!m_AppendNewLineForResponse)
		{
			return rawMessage;
		}
		if (AppServer.Config.Mode == SocketMode.Udp)
		{
			return rawMessage;
		}
		if (string.IsNullOrEmpty(rawMessage) || !rawMessage.EndsWith(m_NewLine))
		{
			return rawMessage + m_NewLine;
		}
		return rawMessage;
	}

	public override void Send(string message)
	{
		base.Send(ProcessSendingMessage(message));
	}

	[Obsolete("Use 'Send(string message)' instead")]
	public override void SendResponse(string message)
	{
		base.Send(ProcessSendingMessage(message));
	}

	public override void Send(string message, params object[] paramValues)
	{
		base.Send(ProcessSendingMessage(message), paramValues);
	}

	[Obsolete("Use 'Send(string message, params object[] paramValues)' instead")]
	public override void SendResponse(string message, params object[] paramValues)
	{
		base.Send(ProcessSendingMessage(message), paramValues);
	}
}
public class AppSession : AppSession<AppSession>
{
}
