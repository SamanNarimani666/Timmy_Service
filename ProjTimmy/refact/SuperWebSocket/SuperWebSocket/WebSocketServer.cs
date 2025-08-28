using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using Newtonsoft.Json;
using SuperSocket.Common;
using SuperSocket.SocketBase;
using SuperSocket.SocketBase.Command;
using SuperSocket.SocketBase.Config;
using SuperSocket.SocketBase.Protocol;
using SuperWebSocket.Command;
using SuperWebSocket.Config;
using SuperWebSocket.Protocol;
using SuperWebSocket.SubProtocol;

namespace SuperWebSocket;

public abstract class WebSocketServer<TWebSocketSession> : AppServer<TWebSocketSession, IWebSocketFragment>, IWebSocketServer, IAppServer, IWorkItem, ILoggerProvider where TWebSocketSession : WebSocketSession<TWebSocketSession>, new()
{
	private const string m_Tab = "\t";

	private const char m_Colon = ':';

	private const string m_Space = " ";

	private const char m_SpaceChar = ' ';

	private const string m_ValueSeparator = ", ";

	private IBinaryDataConverter m_BinaryDataConverter;

	private Dictionary<string, ISubProtocol<TWebSocketSession>> m_SubProtocols = new Dictionary<string, ISubProtocol<TWebSocketSession>>(StringComparer.OrdinalIgnoreCase);

	private bool m_SubProtocolConfigured = false;

	private ConcurrentQueue<TWebSocketSession> m_OpenHandshakePendingQueue = new ConcurrentQueue<TWebSocketSession>();

	private ConcurrentQueue<TWebSocketSession> m_CloseHandshakePendingQueue = new ConcurrentQueue<TWebSocketSession>();

	private int m_OpenHandshakeTimeOut;

	private int m_CloseHandshakeTimeOut;

	private int m_HandshakePendingQueueCheckingInterval;

	private Timer m_HandshakePendingQueueCheckingTimer;

	private string m_UriScheme;

	private IProtocolProcessor m_WebSocketProtocolProcessor;

	private SessionHandler<TWebSocketSession, string> m_NewMessageReceived;

	private SessionHandler<TWebSocketSession, byte[]> m_NewDataReceived;

	protected IBinaryDataConverter BinaryDataConverter
	{
		get
		{
			return m_BinaryDataConverter;
		}
		set
		{
			m_BinaryDataConverter = value;
		}
	}

	internal ISubProtocol<TWebSocketSession> DefaultSubProtocol { get; private set; }

	internal string UriScheme => m_UriScheme;

	IProtocolProcessor IWebSocketServer.WebSocketProtocolProcessor => m_WebSocketProtocolProcessor;

	public new WebSocketProtocol ReceiveFilterFactory => (WebSocketProtocol)base.ReceiveFilterFactory;

	[EditorBrowsable(EditorBrowsableState.Never)]
	[Browsable(false)]
	public override event RequestHandler<TWebSocketSession, IWebSocketFragment> NewRequestReceived
	{
		add
		{
			throw new NotSupportedException("Please use NewMessageReceived instead!");
		}
		remove
		{
			throw new NotSupportedException("Please use NewMessageReceived instead!");
		}
	}

	public event SessionHandler<TWebSocketSession, string> NewMessageReceived
	{
		add
		{
			if (m_SubProtocolConfigured)
			{
				throw new Exception("If you have defined any sub protocol, you cannot subscribe NewMessageReceived event!");
			}
			m_NewMessageReceived = (SessionHandler<TWebSocketSession, string>)Delegate.Combine(m_NewMessageReceived, value);
		}
		remove
		{
			m_NewMessageReceived = (SessionHandler<TWebSocketSession, string>)Delegate.Remove(m_NewMessageReceived, value);
		}
	}

	public event SessionHandler<TWebSocketSession, byte[]> NewDataReceived
	{
		add
		{
			m_NewDataReceived = (SessionHandler<TWebSocketSession, byte[]>)Delegate.Combine(m_NewDataReceived, value);
		}
		remove
		{
			m_NewDataReceived = (SessionHandler<TWebSocketSession, byte[]>)Delegate.Remove(m_NewDataReceived, value);
		}
	}

	public WebSocketServer(IEnumerable<ISubProtocol<TWebSocketSession>> subProtocols)
		: this()
	{
		if (!subProtocols.Any())
		{
			return;
		}
		foreach (ISubProtocol<TWebSocketSession> subProtocol in subProtocols)
		{
			if (!RegisterSubProtocol(subProtocol))
			{
				throw new Exception("Failed to register sub protocol!");
			}
		}
		m_SubProtocolConfigured = true;
	}

	public WebSocketServer(ISubProtocol<TWebSocketSession> subProtocol)
		: this((IEnumerable<ISubProtocol<TWebSocketSession>>)new List<ISubProtocol<TWebSocketSession>> { subProtocol })
	{
	}

	public WebSocketServer()
		: base((IReceiveFilterFactory<IWebSocketFragment>)new WebSocketProtocol())
	{
	}

	internal ISubProtocol<TWebSocketSession> GetSubProtocol(string name)
	{
		if (m_SubProtocols.TryGetValue(name, out var value))
		{
			return value;
		}
		return null;
	}

	bool IWebSocketServer.ValidateHandshake(IWebSocketSession session, string origin)
	{
		TWebSocketSession session2 = (TWebSocketSession)session;
		session2.Origin = origin;
		return ValidateHandshake(session2, origin);
	}

	protected virtual bool ValidateHandshake(TWebSocketSession session, string origin)
	{
		return true;
	}

	private bool RegisterSubProtocol(ISubProtocol<TWebSocketSession> subProtocol)
	{
		if (m_SubProtocols.ContainsKey(subProtocol.Name))
		{
			if (base.Logger.IsErrorEnabled)
			{
				base.Logger.ErrorFormat("Cannot register duplicate name sub protocol! Duplicate name: {0}.", subProtocol.Name);
			}
			return false;
		}
		m_SubProtocols.Add(subProtocol.Name, subProtocol);
		return true;
	}

	private bool SetupSubProtocols(IServerConfig config)
	{
		SubProtocolConfigCollection childConfig = config.GetChildConfig<SubProtocolConfigCollection>("subProtocols");
		Dictionary<string, SubProtocolConfig> dictionary = new Dictionary<string, SubProtocolConfig>(childConfig?.Count ?? 0, StringComparer.OrdinalIgnoreCase);
		if (childConfig != null)
		{
			foreach (SubProtocolConfig item in childConfig)
			{
				string name = item.Name;
				string text;
				if (!string.IsNullOrEmpty(name))
				{
					text = name;
					if (!string.IsNullOrEmpty(item.Type))
					{
						ISubProtocol<TWebSocketSession> subProtocol;
						try
						{
							subProtocol = AssemblyUtil.CreateInstance<ISubProtocol<TWebSocketSession>>(item.Type, new object[1] { name });
						}
						catch (Exception message)
						{
							base.Logger.Error(message);
							return false;
						}
						if (!RegisterSubProtocol(subProtocol))
						{
							return false;
						}
					}
					else if (!m_SubProtocols.ContainsKey(text))
					{
						ISubProtocol<TWebSocketSession> subProtocol = new BasicSubProtocol<TWebSocketSession>(text);
						if (!RegisterSubProtocol(subProtocol))
						{
							return false;
						}
					}
				}
				else
				{
					text = "Basic";
					if (!string.IsNullOrEmpty(item.Type))
					{
						if (base.Logger.IsErrorEnabled)
						{
							base.Logger.Error("You needn't set Type attribute for SubProtocol, if you don't set Name attribute!");
						}
						return false;
					}
				}
				dictionary[text] = item;
			}
			if (dictionary.Values.Any())
			{
				m_SubProtocolConfigured = true;
			}
		}
		if ((m_SubProtocols.Count <= 0 || (dictionary.ContainsKey("Basic") && !m_SubProtocols.ContainsKey("Basic"))) && !RegisterSubProtocol(BasicSubProtocol<TWebSocketSession>.CreateDefaultSubProtocol()))
		{
			return false;
		}
		foreach (ISubProtocol<TWebSocketSession> value in m_SubProtocols.Values)
		{
			SubProtocolConfig current = null;
			dictionary.TryGetValue(value.Name, out current);
			bool flag = false;
			try
			{
				flag = value.Initialize(this, current, base.Logger);
			}
			catch (Exception message)
			{
				flag = false;
				base.Logger.Error(message);
			}
			if (!flag)
			{
				if (base.Logger.IsErrorEnabled)
				{
					base.Logger.ErrorFormat("Failed to initialize the sub protocol '{0}'!", value.Name);
				}
				return false;
			}
		}
		return true;
	}

	protected override bool Setup(IRootConfig rootConfig, IServerConfig config)
	{
		if (m_SubProtocols != null && m_SubProtocols.Count > 0)
		{
			DefaultSubProtocol = m_SubProtocols.Values.FirstOrDefault();
		}
		if (string.IsNullOrEmpty(config.Security) || "none".Equals(config.Security, StringComparison.OrdinalIgnoreCase))
		{
			m_UriScheme = "ws";
		}
		else
		{
			m_UriScheme = "wss";
		}
		m_WebSocketProtocolProcessor = new DraftHybi10Processor
		{
			NextProcessor = new Rfc6455Processor
			{
				NextProcessor = new DraftHybi00Processor()
			}
		};
		SetupMultipleProtocolSwitch(m_WebSocketProtocolProcessor);
		if (!int.TryParse(config.Options.GetValue("handshakePendingQueueCheckingInterval"), out m_HandshakePendingQueueCheckingInterval))
		{
			m_HandshakePendingQueueCheckingInterval = 60;
		}
		if (!int.TryParse(config.Options.GetValue("openHandshakeTimeOut"), out m_OpenHandshakeTimeOut))
		{
			m_OpenHandshakeTimeOut = 120;
		}
		if (!int.TryParse(config.Options.GetValue("closeHandshakeTimeOut"), out m_CloseHandshakeTimeOut))
		{
			m_CloseHandshakeTimeOut = 120;
		}
		if (m_BinaryDataConverter == null)
		{
			m_BinaryDataConverter = new TextEncodingBinaryDataConverter(Encoding.UTF8);
		}
		return true;
	}

	private void SetupMultipleProtocolSwitch(IProtocolProcessor rootProcessor)
	{
		IProtocolProcessor protocolProcessor = rootProcessor;
		List<int> list = new List<int>();
		while (true)
		{
			bool flag = true;
			if (protocolProcessor.Version > 0)
			{
				list.Add(protocolProcessor.Version);
			}
			if (protocolProcessor.NextProcessor == null)
			{
				break;
			}
			protocolProcessor = protocolProcessor.NextProcessor;
		}
		protocolProcessor.NextProcessor = new MultipleProtocolSwitchProcessor(list.ToArray());
	}

	protected override void OnStartup()
	{
		m_HandshakePendingQueueCheckingTimer = new Timer(HandshakePendingQueueCheckingCallback, null, m_HandshakePendingQueueCheckingInterval * 1000, m_HandshakePendingQueueCheckingInterval * 1000);
		base.OnStartup();
	}

	private void HandshakePendingQueueCheckingCallback(object state)
	{
		try
		{
			m_HandshakePendingQueueCheckingTimer.Change(-1, -1);
			TWebSocketSession result;
			while (true)
			{
				bool flag = true;
				if (!m_OpenHandshakePendingQueue.TryPeek(out result))
				{
					break;
				}
				if (result.Handshaked || !result.Connected)
				{
					m_OpenHandshakePendingQueue.TryDequeue(out result);
					continue;
				}
				if (DateTime.Now < result.StartTime.AddSeconds(m_OpenHandshakeTimeOut))
				{
					break;
				}
				m_OpenHandshakePendingQueue.TryDequeue(out result);
				result.Close(CloseReason.TimeOut);
			}
			while (true)
			{
				bool flag = true;
				if (!m_CloseHandshakePendingQueue.TryPeek(out result))
				{
					break;
				}
				if (!result.Connected)
				{
					m_CloseHandshakePendingQueue.TryDequeue(out result);
					continue;
				}
				if (DateTime.Now < result.StartClosingHandshakeTime.AddSeconds(m_CloseHandshakeTimeOut))
				{
					break;
				}
				m_CloseHandshakePendingQueue.TryDequeue(out result);
				result.Close(CloseReason.ServerClosing);
			}
		}
		catch (Exception message)
		{
			if (base.Logger.IsErrorEnabled)
			{
				base.Logger.Error(message);
			}
		}
		finally
		{
			m_HandshakePendingQueueCheckingTimer.Change(m_HandshakePendingQueueCheckingInterval * 1000, m_HandshakePendingQueueCheckingInterval * 1000);
		}
	}

	internal void PushToCloseHandshakeQueue(IAppSession appSession)
	{
		m_CloseHandshakePendingQueue.Enqueue((TWebSocketSession)appSession);
	}

	protected override void OnNewSessionConnected(TWebSocketSession session)
	{
		m_OpenHandshakePendingQueue.Enqueue(session);
	}

	internal void FireOnNewSessionConnected(IAppSession appSession)
	{
		base.OnNewSessionConnected((TWebSocketSession)appSession);
	}

	private void ExecuteMessage(TWebSocketSession session, string message)
	{
		if (session.SubProtocol == null)
		{
			if (base.Logger.IsErrorEnabled)
			{
				base.Logger.Error("No SubProtocol selected! This session cannot process any message!");
			}
			session.CloseWithHandshake(session.ProtocolProcessor.CloseStatusClode.ProtocolError, "No SubProtocol selected");
		}
		else
		{
			ExecuteSubCommand(session, session.SubProtocol.SubRequestParser.ParseRequestInfo(message));
		}
	}

	internal void OnNewMessageReceived(TWebSocketSession session, string message)
	{
		if (m_NewMessageReceived == null)
		{
			ExecuteMessage(session, message);
		}
		else
		{
			m_NewMessageReceived(session, message);
		}
	}

	internal void OnNewDataReceived(TWebSocketSession session, byte[] data)
	{
		if (m_NewDataReceived == null)
		{
			IBinaryDataConverter binaryDataConverter = m_BinaryDataConverter;
			if (binaryDataConverter != null)
			{
				ExecuteMessage(session, binaryDataConverter.ToString(data, 0, data.Length));
			}
		}
		else
		{
			m_NewDataReceived(session, data);
		}
	}

	internal static void ParseHandshake(IWebSocketSession session, TextReader reader)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		string text3;
		while (!string.IsNullOrEmpty(text3 = reader.ReadLine()))
		{
			if (string.IsNullOrEmpty(text))
			{
				text = text3;
				continue;
			}
			if (text3.StartsWith("\t") && !string.IsNullOrEmpty(text2))
			{
				string value = session.Items.GetValue(text2, string.Empty);
				session.Items[text2] = value + text3.Trim();
				continue;
			}
			int num = text3.IndexOf(':');
			if (num <= 0)
			{
				continue;
			}
			string text4 = text3.Substring(0, num);
			if (!string.IsNullOrEmpty(text4))
			{
				text4 = text4.Trim();
			}
			int num2 = num + 1;
			if (text3.Length <= num2)
			{
				continue;
			}
			string text5 = text3.Substring(num2);
			if (!string.IsNullOrEmpty(text5) && text5.StartsWith(" ") && text5.Length > 1)
			{
				text5 = text5.Substring(1);
			}
			if (!string.IsNullOrEmpty(text4))
			{
				if (!session.Items.TryGetValue(text4, out var value2))
				{
					session.Items.Add(text4, text5);
				}
				else
				{
					session.Items[text4] = string.Concat(value2, ", ", text5);
				}
				text2 = text4;
			}
		}
		string[] array = text.Split(' ');
		session.Method = array[0];
		session.Path = array[1];
		session.HttpVersion = array[2];
	}

	protected override bool SetupCommands(Dictionary<string, ICommand<TWebSocketSession, IWebSocketFragment>> discoveredCommands)
	{
		List<ICommand<TWebSocketSession, IWebSocketFragment>> list = new List<ICommand<TWebSocketSession, IWebSocketFragment>>();
		list.Add(new HandShake<TWebSocketSession>());
		list.Add(new Text<TWebSocketSession>());
		list.Add(new Binary<TWebSocketSession>());
		list.Add(new Close<TWebSocketSession>());
		list.Add(new Ping<TWebSocketSession>());
		list.Add(new Pong<TWebSocketSession>());
		list.Add(new Continuation<TWebSocketSession>());
		list.Add(new Plain<TWebSocketSession>());
		List<ICommand<TWebSocketSession, IWebSocketFragment>> list2 = list;
		list2.ForEach(delegate(ICommand<TWebSocketSession, IWebSocketFragment> c)
		{
			discoveredCommands.Add(c.Name, c);
		});
		if (!SetupSubProtocols(base.Config))
		{
			return false;
		}
		return true;
	}

	protected override void ExecuteCommand(TWebSocketSession session, IWebSocketFragment requestInfo)
	{
		if (!session.InClosing || !(requestInfo.Key != "8"))
		{
			base.ExecuteCommand(session, requestInfo);
		}
	}

	private void ExecuteSubCommand(TWebSocketSession session, SubRequestInfo requestInfo)
	{
		if (session.SubProtocol.TryGetCommand(requestInfo.Key, out var command))
		{
			session.CurrentCommand = requestInfo.Key;
			command.ExecuteCommand(session, requestInfo);
			session.PrevCommand = requestInfo.Key;
			if (base.Config.LogCommand && base.Logger.IsInfoEnabled)
			{
				base.Logger.Info(session, $"Command - {session.SessionID} - {requestInfo.Key}");
			}
		}
		else
		{
			session.HandleUnknownCommand(requestInfo);
		}
		session.LastActiveTime = DateTime.Now;
	}

	public virtual string JsonSerialize(object target)
	{
		return JsonConvert.SerializeObject(target);
	}

	public virtual object JsonDeserialize(string json, Type type)
	{
		return JsonConvert.DeserializeObject(json, type);
	}
}
public class WebSocketServer : WebSocketServer<WebSocketSession>
{
	public WebSocketServer(IEnumerable<ISubProtocol<WebSocketSession>> subProtocols)
		: base(subProtocols)
	{
	}

	public WebSocketServer(ISubProtocol<WebSocketSession> subProtocol)
		: base(subProtocol)
	{
	}

	public WebSocketServer()
		: base((IEnumerable<ISubProtocol<WebSocketSession>>)new List<ISubProtocol<WebSocketSession>>())
	{
	}
}
