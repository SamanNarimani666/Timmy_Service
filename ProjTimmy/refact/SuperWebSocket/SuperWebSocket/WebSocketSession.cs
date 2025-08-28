using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using SuperSocket.Common;
using SuperSocket.SocketBase;
using SuperWebSocket.Protocol;
using SuperWebSocket.SubProtocol;

namespace SuperWebSocket;

public class WebSocketSession<TWebSocketSession> : AppSession<TWebSocketSession, IWebSocketFragment>, IWebSocketSession, IAppSession, ISessionBase where TWebSocketSession : WebSocketSession<TWebSocketSession>, new()
{
	private bool m_Handshaked = false;

	public string Method { get; set; }

	public string Path { get; set; }

	public string HttpVersion { get; set; }

	public string Host => base.Items.GetValue("Host", string.Empty);

	public string Origin { get; internal set; }

	public string Upgrade => base.Items.GetValue("Upgrade", string.Empty);

	public string Connection => base.Items.GetValue("Connection", string.Empty);

	public string SecWebSocketVersion => base.Items.GetValue("Sec-WebSocket-Version", string.Empty);

	public string SecWebSocketProtocol => base.Items.GetValue("Sec-WebSocket-Protocol", string.Empty);

	internal List<WebSocketDataFrame> Frames { get; private set; }

	internal DateTime StartClosingHandshakeTime { get; private set; }

	public string CurrentToken { get; internal set; }

	public new WebSocketServer<TWebSocketSession> AppServer => (WebSocketServer<TWebSocketSession>)base.AppServer;

	IWebSocketServer IWebSocketSession.AppServer => (IWebSocketServer)base.AppServer;

	public string UriScheme => AppServer.UriScheme;

	public ISubProtocol<TWebSocketSession> SubProtocol { get; private set; }

	public bool Handshaked => m_Handshaked;

	public bool InClosing { get; private set; }

	public StringDictionary Cookies { get; private set; }

	public IProtocolProcessor ProtocolProcessor { get; set; }

	string IWebSocketSession.GetAvailableSubProtocol(string protocol)
	{
		if (string.IsNullOrEmpty(protocol))
		{
			SubProtocol = AppServer.DefaultSubProtocol;
			return string.Empty;
		}
		string[] array = protocol.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
		string[] array2 = array;
		foreach (string text in array2)
		{
			ISubProtocol<TWebSocketSession> subProtocol = AppServer.GetSubProtocol(text);
			if (subProtocol != null)
			{
				SubProtocol = subProtocol;
				return text;
			}
		}
		return string.Empty;
	}

	internal void OnHandshakeSuccess()
	{
		m_Handshaked = true;
		SetCookie();
		OnSessionStarted();
		AppServer.FireOnNewSessionConnected(this);
	}

	protected override void OnInit()
	{
		Frames = new List<WebSocketDataFrame>();
		base.OnInit();
	}

	void IAppSession.StartSession()
	{
	}

	private void SetCookie()
	{
		string value = base.Items.GetValue("Cookie", string.Empty);
		StringDictionary stringDictionary = new StringDictionary();
		if (!string.IsNullOrEmpty(value))
		{
			string[] array = value.Split(';');
			string[] array2 = array;
			foreach (string text in array2)
			{
				int num = text.IndexOf('=');
				if (num > 0)
				{
					string key = text.Substring(0, num).Trim();
					num++;
					string stringToUnescape = ((num >= text.Length) ? string.Empty : text.Substring(num).Trim());
					stringDictionary[key] = Uri.UnescapeDataString(stringToUnescape);
				}
			}
		}
		Cookies = stringDictionary;
	}

	public override void Send(string message)
	{
		ProtocolProcessor.SendMessage(this, message);
	}

	public override void Send(byte[] data, int offset, int length)
	{
		if (!ProtocolProcessor.CanSendBinaryData)
		{
			if (base.Logger.IsErrorEnabled)
			{
				base.Logger.Error("The websocket of this version cannot used for sending binary data!");
			}
		}
		else
		{
			ProtocolProcessor.SendData(this, data, offset, length);
		}
	}

	public override void Send(ArraySegment<byte> segment)
	{
		Send(segment.Array, segment.Offset, segment.Count);
	}

	void IWebSocketSession.SendRawData(byte[] data, int offset, int length)
	{
		base.Send(data, offset, length);
	}

	[Obsolete("Use 'Send(string message)' instead")]
	public override void SendResponse(string message)
	{
		Send(message);
	}

	[Obsolete("Use 'Send(byte[] data, int offset, int length)' instead")]
	public override void SendResponse(byte[] data, int offset, int length)
	{
		Send(data, offset, length);
	}

	[Obsolete("Use 'Send(ArraySegment<byte> segment)' instead")]
	public override void SendResponse(ArraySegment<byte> segment)
	{
		Send(segment);
	}

	public void CloseWithHandshake(string reasonText)
	{
		CloseWithHandshake(ProtocolProcessor.CloseStatusClode.NormalClosure, reasonText);
	}

	public void CloseWithHandshake(int statusCode, string reasonText)
	{
		if (!InClosing)
		{
			InClosing = true;
		}
		ProtocolProcessor.SendCloseHandshake(this, statusCode, reasonText);
		StartClosingHandshakeTime = DateTime.Now;
		AppServer.PushToCloseHandshakeQueue(this);
	}

	public void SendCloseHandshakeResponse(int statusCode)
	{
		if (!InClosing)
		{
			InClosing = true;
		}
		ProtocolProcessor.SendCloseHandshake(this, statusCode, string.Empty);
	}

	public override void Close(CloseReason reason)
	{
		if (reason == CloseReason.TimeOut && ProtocolProcessor != null)
		{
			CloseWithHandshake(ProtocolProcessor.CloseStatusClode.NormalClosure, "Session timeOut");
		}
		else
		{
			base.Close(reason);
		}
	}

	protected internal virtual void HandleUnknownCommand(SubRequestInfo requestInfo)
	{
	}

	protected override void HandleUnknownRequest(IWebSocketFragment requestInfo)
	{
		base.Close();
	}
}
public class WebSocketSession : WebSocketSession<WebSocketSession>
{
	public new WebSocketServer AppServer => (WebSocketServer)base.AppServer;
}
