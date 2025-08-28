using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Threading.Tasks;
using CloudDemo;
using SuperSocket.Common;
using SuperSocket.SocketBase.Command;
using SuperSocket.SocketBase.Config;
using SuperSocket.SocketBase.Logging;
using SuperSocket.SocketBase.Protocol;
using SuperSocket.SocketBase.Provider;
using SuperSocket.SocketBase.Security;

namespace SuperSocket.SocketBase;
public class customAsyncResult : IAsyncResult
{
    public object AsyncState { get; set;} 

    public WaitHandle AsyncWaitHandle { get; set; }

    public bool CompletedSynchronously { get; set; }

    public bool IsCompleted { get; set; }
}
public abstract class AppServerBase<TAppSession, TRequestInfo> : IAppServer<TAppSession, TRequestInfo>, IAppServer<TAppSession>, IAppServer, IWorkItem, ILoggerProvider, IRawDataProcessor<TAppSession>, IRequestHandler<TRequestInfo>, ISocketServerAccessor, IDisposable where TAppSession : AppSession<TAppSession, TRequestInfo>, IAppSession, new()where TRequestInfo : class, IRequestInfo
{
	public Action<string> ReturnSessionId;
	public string registeredId { get;set; }
	protected readonly TAppSession NullAppSession = null;

	private string m_Name;

	private int m_StateCode;

	private List<ICommandLoader> m_CommandLoaders;

	private Dictionary<string, CommandInfo<ICommand<TAppSession, TRequestInfo>>> m_CommandContainer;

	private CommandFilterAttribute[] m_GlobalCommandFilters;

	private ISocketServerFactory m_SocketServerFactory;

	private static bool m_ThreadPoolConfigured;

	private List<IConnectionFilter> m_ConnectionFilters;

	private long m_TotalHandledRequests;

	private ListenerInfo[] m_Listeners;

	private ISocketServer m_SocketServer;

	private Func<TAppSession, byte[], int, int, bool> m_RawDataReceivedHandler;

	private RequestHandler<TAppSession, TRequestInfo> m_RequestHandler;

	private SessionHandler<TAppSession> m_NewSessionConnected;

	private SessionHandler<TAppSession, CloseReason> m_SessionClosed;

	private ServerSummary m_ServerSummary;

	public IServerConfig Config { get; private set; }

	public ServerState State => (ServerState)m_StateCode;

	public X509Certificate Certificate { get; private set; }

	public virtual IReceiveFilterFactory<TRequestInfo> ReceiveFilterFactory { get; protected set; }

	object IAppServer.ReceiveFilterFactory => ReceiveFilterFactory;

	public SslProtocols BasicSecurity { get; private set; }

	protected IRootConfig RootConfig { get; private set; }

	public ILog Logger { get; private set; }

	protected IBootstrap Bootstrap { get; private set; }

	protected long TotalHandledRequests => m_TotalHandledRequests;

	public ListenerInfo[] Listeners => m_Listeners;

	public DateTime StartedTime { get; private set; }

	public ILogFactory LogFactory { get; private set; }

	public string Name => m_Name;

	ISocketServer ISocketServerAccessor.SocketServer => m_SocketServer;

	public IEnumerable<IConnectionFilter> ConnectionFilters => m_ConnectionFilters;

	public abstract int SessionCount { get; }

	protected virtual Type ServerSummaryType => typeof(ServerSummary);

	public ServerSummary Summary => m_ServerSummary;

	event Func<TAppSession, byte[], int, int, bool> IRawDataProcessor<TAppSession>.RawDataReceived
	{
		add
		{
			m_RawDataReceivedHandler = (Func<TAppSession, byte[], int, int, bool>)Delegate.Combine(m_RawDataReceivedHandler, value);
		}
		remove
		{
			m_RawDataReceivedHandler = (Func<TAppSession, byte[], int, int, bool>)Delegate.Remove(m_RawDataReceivedHandler, value);
		}
	}

	public virtual event RequestHandler<TAppSession, TRequestInfo> NewRequestReceived
	{
		add
		{
			m_RequestHandler = (RequestHandler<TAppSession, TRequestInfo>)Delegate.Combine(m_RequestHandler, value);
		}
		remove
		{
			m_RequestHandler = (RequestHandler<TAppSession, TRequestInfo>)Delegate.Remove(m_RequestHandler, value);
		}
	}

	public event SessionHandler<TAppSession> NewSessionConnected
	{
		add
		{
			m_NewSessionConnected = (SessionHandler<TAppSession>)Delegate.Combine(m_NewSessionConnected, value);
		}
		remove
		{
			m_NewSessionConnected = (SessionHandler<TAppSession>)Delegate.Remove(m_NewSessionConnected, value);
		}
	}

	public event SessionHandler<TAppSession, CloseReason> SessionClosed
	{
		add
		{
			m_SessionClosed = (SessionHandler<TAppSession, CloseReason>)Delegate.Combine(m_SessionClosed, value);
		}
		remove
		{
			m_SessionClosed = (SessionHandler<TAppSession, CloseReason>)Delegate.Remove(m_SessionClosed, value);
		}
	}

	public AppServerBase()
	{
	}

	public AppServerBase(IReceiveFilterFactory<TRequestInfo> receiveFilterFactory)
	{
		ReceiveFilterFactory = receiveFilterFactory;
	}

	internal static CommandFilterAttribute[] GetCommandFilterAttributes(Type type)
	{
		object[] customAttributes = type.GetCustomAttributes(inherit: true);
		return customAttributes.OfType<CommandFilterAttribute>().ToArray();
	}

	protected virtual bool SetupCommands(Dictionary<string, ICommand<TAppSession, TRequestInfo>> discoveredCommands)
	{
		foreach (ICommandLoader commandLoader in m_CommandLoaders)
		{
			commandLoader.Error += CommandLoaderOnError;
			commandLoader.Updated += CommandLoaderOnCommandsUpdated;
			if (!commandLoader.Initialize<ICommand<TAppSession, TRequestInfo>>(RootConfig, this))
			{
				if (Logger.IsErrorEnabled)
				{
					Logger.ErrorFormat("Failed initialize the command loader {0}.", commandLoader.ToString());
				}
				return false;
			}
			if (!commandLoader.TryLoadCommands(out var commands))
			{
				if (Logger.IsErrorEnabled)
				{
					Logger.ErrorFormat("Failed load commands from the command loader {0}.", commandLoader.ToString());
				}
				return false;
			}
			if (commands == null || !commands.Any())
			{
				continue;
			}
			foreach (ICommand item in commands)
			{
				if (discoveredCommands.ContainsKey(item.Name))
				{
					if (Logger.IsErrorEnabled)
					{
						Logger.Error("Duplicated name command has been found! Command name: " + item.Name);
					}
					return false;
				}
				if (!(item is ICommand<TAppSession, TRequestInfo> command))
				{
					if (Logger.IsErrorEnabled)
					{
						Logger.Error("Invalid command has been found! Command name: " + item.Name);
					}
					return false;
				}
				if (Logger.IsDebugEnabled)
				{
					Logger.DebugFormat("The command {0}({1}) has been discovered", command.Name, command.ToString());
				}
				discoveredCommands.Add(item.Name, command);
			}
		}
		return true;
	}

	private void CommandLoaderOnCommandsUpdated(object sender, CommandUpdateEventArgs<ICommand> e)
	{
		Dictionary<string, ICommand<TAppSession, TRequestInfo>> dictionary = m_CommandContainer.Values.ToDictionary((CommandInfo<ICommand<TAppSession, TRequestInfo>> c) => c.Command.Name, (CommandInfo<ICommand<TAppSession, TRequestInfo>> c) => c.Command, StringComparer.OrdinalIgnoreCase);
		int num = 0;
		foreach (CommandUpdateInfo<ICommand> command2 in e.Commands)
		{
			if (command2 == null)
			{
				continue;
			}
			if (!(command2.Command is ICommand<TAppSession, TRequestInfo> command))
			{
				if (Logger.IsErrorEnabled)
				{
					Logger.Error("Invalid command has been found! Command name: " + command2.Command.Name);
				}
				continue;
			}
			if (command2.UpdateAction == CommandUpdateAction.Remove)
			{
				dictionary.Remove(command.Name);
				if (Logger.IsInfoEnabled)
				{
					Logger.InfoFormat("The command '{0}' has been removed from this server!", command2.Command.Name);
				}
			}
			else if (command2.UpdateAction == CommandUpdateAction.Add)
			{
				dictionary.Add(command.Name, command);
				if (Logger.IsInfoEnabled)
				{
					Logger.InfoFormat("The command '{0}' has been added into this server!", command2.Command.Name);
				}
			}
			else
			{
				dictionary[command2.Command.Name] = command;
				if (Logger.IsInfoEnabled)
				{
					Logger.InfoFormat("The command '{0}' has been updated!", command2.Command.Name);
				}
			}
			num++;
		}
		if (num > 0)
		{
			OnCommandSetup(dictionary);
		}
	}

	private void CommandLoaderOnError(object sender, Common.ErrorEventArgs e)
	{
		if (Logger.IsErrorEnabled)
		{
			Logger.Error(e.Exception);
		}
	}

	protected virtual bool Setup(IRootConfig rootConfig, IServerConfig config)
	{
		return true;
	}

	private void SetupBasic(IRootConfig rootConfig, IServerConfig config, ISocketServerFactory socketServerFactory)
	{
		if (rootConfig == null)
		{
			throw new ArgumentNullException("rootConfig");
		}
		RootConfig = rootConfig;
		if (config == null)
		{
			throw new ArgumentNullException("config");
		}
		if (!string.IsNullOrEmpty(config.Name))
		{
			m_Name = config.Name;
		}
		else
		{
			m_Name = $"{GetType().Name}-{Math.Abs(GetHashCode())}";
		}
		Config = config;
		if (!m_ThreadPoolConfigured)
		{
			if (!TheadPoolEx.ResetThreadPool((rootConfig.MaxWorkingThreads >= 0) ? new int?(rootConfig.MaxWorkingThreads) : null, (rootConfig.MaxCompletionPortThreads >= 0) ? new int?(rootConfig.MaxCompletionPortThreads) : null, (rootConfig.MinWorkingThreads >= 0) ? new int?(rootConfig.MinWorkingThreads) : null, (rootConfig.MinCompletionPortThreads >= 0) ? new int?(rootConfig.MinCompletionPortThreads) : null))
			{
				throw new Exception("Failed to configure thread pool!");
			}
			m_ThreadPoolConfigured = true;
		}
		if (socketServerFactory == null)
		{
			Type type = Type.GetType("SuperSocket.SocketEngine.SocketServerFactory, SuperSocket.SocketEngine", throwOnError: true);
			socketServerFactory = (ISocketServerFactory)Activator.CreateInstance(type);
		}
		m_SocketServerFactory = socketServerFactory;
	}

	private bool SetupMedium(IReceiveFilterFactory<TRequestInfo> receiveFilterFactory, IEnumerable<IConnectionFilter> connectionFilters, IEnumerable<ICommandLoader> commandLoaders)
	{
		if (receiveFilterFactory != null)
		{
			ReceiveFilterFactory = receiveFilterFactory;
		}
		if (connectionFilters != null && connectionFilters.Any())
		{
			if (m_ConnectionFilters == null)
			{
				m_ConnectionFilters = new List<IConnectionFilter>();
			}
			m_ConnectionFilters.AddRange(connectionFilters);
		}
		SetupCommandLoader(commandLoaders);
		return true;
	}

	private bool SetupAdvanced(IServerConfig config)
	{
		if (!SetupSecurity(config))
		{
			return false;
		}
		if (!SetupListeners(config))
		{
			return false;
		}
		m_GlobalCommandFilters = GetCommandFilterAttributes(GetType());
		Dictionary<string, ICommand<TAppSession, TRequestInfo>> discoveredCommands = new Dictionary<string, ICommand<TAppSession, TRequestInfo>>(StringComparer.OrdinalIgnoreCase);
		if (!SetupCommands(discoveredCommands))
		{
			return false;
		}
		OnCommandSetup(discoveredCommands);
		return true;
	}

	private void OnCommandSetup(IDictionary<string, ICommand<TAppSession, TRequestInfo>> discoveredCommands)
	{
		Dictionary<string, CommandInfo<ICommand<TAppSession, TRequestInfo>>> dictionary = new Dictionary<string, CommandInfo<ICommand<TAppSession, TRequestInfo>>>(StringComparer.OrdinalIgnoreCase);
		foreach (ICommand<TAppSession, TRequestInfo> value in discoveredCommands.Values)
		{
			dictionary.Add(value.Name, new CommandInfo<ICommand<TAppSession, TRequestInfo>>(value, m_GlobalCommandFilters));
		}
		Interlocked.Exchange(ref m_CommandContainer, dictionary);
	}

	private bool SetupFinal()
	{
		if (ReceiveFilterFactory == null)
		{
			if (Logger.IsErrorEnabled)
			{
				Logger.Error("receiveFilterFactory is required!");
			}
			return false;
		}
		ServerConfig serverConfig = Config as ServerConfig;
		if (serverConfig == null)
		{
			serverConfig = new ServerConfig(Config);
			if (string.IsNullOrEmpty(serverConfig.Name))
			{
				serverConfig.Name = Name;
			}
			Config = serverConfig;
		}
		try
		{
			m_ServerSummary = CreateServerSummary();
		}
		catch (Exception exception)
		{
			if (Logger.IsErrorEnabled)
			{
				Logger.Error("Failed to create ServerSummary instance!", exception);
			}
			return false;
		}
		return SetupSocketServer();
	}

	public bool Setup(int port)
	{
		return Setup("Any", port);
	}

	private void TrySetInitializedState()
	{
		if (Interlocked.CompareExchange(ref m_StateCode, 1, 0) != 0)
		{
			throw new Exception("The server has been initialized already, you cannot initialize it again!");
		}
	}

	public bool Setup(IServerConfig config, ISocketServerFactory socketServerFactory = null, IReceiveFilterFactory<TRequestInfo> receiveFilterFactory = null, ILogFactory logFactory = null, IEnumerable<IConnectionFilter> connectionFilters = null, IEnumerable<ICommandLoader> commandLoaders = null)
	{
		return Setup(new RootConfig(), config, socketServerFactory, receiveFilterFactory, logFactory, connectionFilters, commandLoaders);
	}

	public bool Setup(IRootConfig rootConfig, IServerConfig config, ISocketServerFactory socketServerFactory = null, IReceiveFilterFactory<TRequestInfo> receiveFilterFactory = null, ILogFactory logFactory = null, IEnumerable<IConnectionFilter> connectionFilters = null, IEnumerable<ICommandLoader> commandLoaders = null)
	{
		TrySetInitializedState();
		SetupBasic(rootConfig, config, socketServerFactory);
		if (!SetupLogFactory(logFactory))
		{
			return false;
		}
		Logger = CreateLogger(Name);
		if (!SetupMedium(receiveFilterFactory, connectionFilters, commandLoaders))
		{
			return false;
		}
		if (!SetupAdvanced(config))
		{
			return false;
		}
		if (!Setup(rootConfig, config))
		{
			return false;
		}
		if (!SetupFinal())
		{
			return false;
		}
		m_StateCode = 2;
		return true;
	}

	public bool Setup(string ip, int port, ISocketServerFactory socketServerFactory = null, IReceiveFilterFactory<TRequestInfo> receiveFilterFactory = null, ILogFactory logFactory = null, IEnumerable<IConnectionFilter> connectionFilters = null, IEnumerable<ICommandLoader> commandLoaders = null)
	{
		return Setup(new ServerConfig
		{
			Ip = ip,
			Port = port
		}, socketServerFactory, receiveFilterFactory, logFactory, connectionFilters, commandLoaders);
	}

	bool IWorkItem.Setup(IBootstrap bootstrap, IServerConfig config, ProviderFactoryInfo[] factories)
	{
		if (bootstrap == null)
		{
			throw new ArgumentNullException("bootstrap");
		}
		Bootstrap = bootstrap;
		if (factories == null)
		{
			throw new ArgumentNullException("factories");
		}
		TrySetInitializedState();
		IRootConfig config2 = bootstrap.Config;
		SetupBasic(config2, config, GetSingleProviderInstance<ISocketServerFactory>(factories, ProviderKey.SocketServerFactory));
		if (!SetupLogFactory(GetSingleProviderInstance<ILogFactory>(factories, ProviderKey.LogFactory)))
		{
			return false;
		}
		Logger = CreateLogger(Name);
		IEnumerable<IConnectionFilter> providers = null;
		if (!TryGetProviderInstances(factories, ProviderKey.ConnectionFilter, out providers, delegate(IConnectionFilter p, ProviderFactoryInfo f)
		{
			bool flag = p.Initialize(f.Name, this);
			if (!flag)
			{
				Logger.ErrorFormat("Failed to initialize the connection filter: {0}.", f.Name);
			}
			return flag;
		}))
		{
			return false;
		}
		if (!SetupMedium(GetSingleProviderInstance<IReceiveFilterFactory<TRequestInfo>>(factories, ProviderKey.ReceiveFilterFactory), providers, GetProviderInstances<ICommandLoader>(factories, ProviderKey.CommandLoader)))
		{
			return false;
		}
		if (!SetupAdvanced(config))
		{
			return false;
		}
		if (!Setup(config2, config))
		{
			return false;
		}
		if (!SetupFinal())
		{
			return false;
		}
		m_StateCode = 2;
		return true;
	}

	private TProvider GetSingleProviderInstance<TProvider>(ProviderFactoryInfo[] factories, ProviderKey key)
	{
		ProviderFactoryInfo providerFactoryInfo = factories.FirstOrDefault((ProviderFactoryInfo p) => p.Key.Name == key.Name);
		if (providerFactoryInfo == null)
		{
			return default(TProvider);
		}
		return providerFactoryInfo.ExportFactory.CreateExport<TProvider>();
	}

	private bool TryGetProviderInstances<TProvider>(ProviderFactoryInfo[] factories, ProviderKey key, out IEnumerable<TProvider> providers, Func<TProvider, ProviderFactoryInfo, bool> initializer) where TProvider : class
	{
		IEnumerable<ProviderFactoryInfo> enumerable = factories.Where((ProviderFactoryInfo p) => p.Key.Name == key.Name);
		if (!enumerable.Any())
		{
			providers = null;
			return true;
		}
		providers = new List<TProvider>();
		List<TProvider> list = (List<TProvider>)providers;
		foreach (ProviderFactoryInfo item in enumerable)
		{
			TProvider val = item.ExportFactory.CreateExport<TProvider>();
			if (!initializer(val, item))
			{
				return false;
			}
			list.Add(val);
		}
		return true;
	}

	private IEnumerable<TProvider> GetProviderInstances<TProvider>(ProviderFactoryInfo[] factories, ProviderKey key) where TProvider : class
	{
		TryGetProviderInstances(factories, key, out var providers, (TProvider p, ProviderFactoryInfo f) => true);
		return providers;
	}

	private bool SetupLogFactory(ILogFactory logFactory)
	{
		if (logFactory != null)
		{
			LogFactory = logFactory;
			return true;
		}
		if (LogFactory == null)
		{
			LogFactory = new Log4NetLogFactory();
		}
		return true;
	}

	private bool SetupCommandLoader(IEnumerable<ICommandLoader> commandLoaders)
	{
		m_CommandLoaders = new List<ICommandLoader>();
		m_CommandLoaders.Add(new ReflectCommandLoader());
		if (commandLoaders != null && commandLoaders.Any())
		{
			m_CommandLoaders.AddRange(commandLoaders);
		}
		return true;
	}

	protected virtual ILog CreateLogger(string loggerName)
	{
		return LogFactory.GetLog(loggerName);
	}

	private bool SetupSecurity(IServerConfig config)
	{
		if (!string.IsNullOrEmpty(config.Security))
		{
			if (!config.Security.TryParseEnum<SslProtocols>(ignoreCase: true, out var enumValue))
			{
				if (Logger.IsErrorEnabled)
				{
					Logger.ErrorFormat("Failed to parse '{0}' to SslProtocol!", config.Security);
				}
				return false;
			}
			BasicSecurity = enumValue;
		}
		else
		{
			BasicSecurity = SslProtocols.None;
		}
		try
		{
			X509Certificate certificate = GetCertificate(config.Certificate);
			if (certificate != null)
			{
				Certificate = certificate;
			}
			else if (BasicSecurity != 0)
			{
				if (Logger.IsErrorEnabled)
				{
					Logger.Error("Certificate is required in this security mode!");
				}
				return false;
			}
		}
		catch (Exception exception)
		{
			if (Logger.IsErrorEnabled)
			{
				Logger.Error("Failed to initialize certificate!", exception);
			}
			return false;
		}
		return true;
	}

	protected virtual X509Certificate GetCertificate(ICertificateConfig certificate)
	{
		if (certificate == null)
		{
			if (BasicSecurity != 0 && Logger.IsErrorEnabled)
			{
				Logger.Error("There is no certificate configured!");
			}
			return null;
		}
		if (string.IsNullOrEmpty(certificate.FilePath) && string.IsNullOrEmpty(certificate.Thumbprint))
		{
			if (BasicSecurity != 0 && Logger.IsErrorEnabled)
			{
				Logger.Error("You should define certificate node and either attribute 'filePath' or 'thumbprint' is required!");
			}
			return null;
		}
		return CertificateManager.Initialize(certificate);
	}

	private bool SetupSocketServer()
	{
		try
		{
			m_SocketServer = m_SocketServerFactory.CreateSocketServer<TRequestInfo>(this, m_Listeners, Config);
			return m_SocketServer != null;
		}
		catch (Exception message)
		{
			if (Logger.IsErrorEnabled)
			{
				Logger.Error(message);
			}
			return false;
		}
	}

	private IPAddress ParseIPAddress(string ip)
	{
		if (string.IsNullOrEmpty(ip) || "Any".Equals(ip, StringComparison.OrdinalIgnoreCase))
		{
			return IPAddress.Any;
		}
		if ("IPv6Any".Equals(ip, StringComparison.OrdinalIgnoreCase))
		{
			return IPAddress.IPv6Any;
		}
		return IPAddress.Parse(ip);
	}

	private bool SetupListeners(IServerConfig config)
	{
		List<ListenerInfo> list = new List<ListenerInfo>();
		try
		{
			if (config.Port > 0)
			{
				list.Add(new ListenerInfo
				{
					EndPoint = new IPEndPoint(ParseIPAddress(config.Ip), config.Port),
					BackLog = config.ListenBacklog,
					Security = BasicSecurity
				});
			}
			else if (!string.IsNullOrEmpty(config.Ip))
			{
				if (Logger.IsErrorEnabled)
				{
					Logger.Error("Port is required in config!");
				}
				return false;
			}
			if (config.Listeners != null && config.Listeners.Any())
			{
				if (list.Any())
				{
					if (Logger.IsErrorEnabled)
					{
						Logger.Error("If you configured Ip and Port in server node, you cannot defined listener in listeners node any more!");
					}
					return false;
				}
				foreach (IListenerConfig listener in config.Listeners)
				{
					SslProtocols enumValue;
					if (string.IsNullOrEmpty(listener.Security) && BasicSecurity != 0)
					{
						enumValue = BasicSecurity;
					}
					else if (!listener.Security.TryParseEnum<SslProtocols>(ignoreCase: true, out enumValue))
					{
						if (Logger.IsErrorEnabled)
						{
							Logger.ErrorFormat("Failed to parse '{0}' to SslProtocol!", config.Security);
						}
						return false;
					}
					if (enumValue != 0 && Certificate == null)
					{
						if (Logger.IsErrorEnabled)
						{
							Logger.Error("There is no certificate loaded, but there is a secure listener defined!");
						}
						return false;
					}
					list.Add(new ListenerInfo
					{
						EndPoint = new IPEndPoint(ParseIPAddress(listener.Ip), listener.Port),
						BackLog = listener.Backlog,
						Security = enumValue
					});
				}
			}
			if (!list.Any())
			{
				if (Logger.IsErrorEnabled)
				{
					Logger.Error("No listener defined!");
				}
				return false;
			}
			m_Listeners = list.ToArray();
			return true;
		}
		catch (Exception message)
		{
			if (Logger.IsErrorEnabled)
			{
				Logger.Error(message);
			}
			return false;
		}
	}

	public virtual bool Start()
	{
		int num = Interlocked.CompareExchange(ref m_StateCode, 3, 2);
		if (num != 2)
		{
			if (num < 2)
			{
				throw new Exception("You cannot start a server instance which has not been setup yet.");
			}
			if (Logger.IsErrorEnabled)
			{
				Logger.ErrorFormat("This server instance is in the state {0}, you cannot start it now.", (ServerState)num);
			}
			return false;
		}
		if (!m_SocketServer.Start())
		{
			m_StateCode = 2;
			return false;
		}
		StartedTime = DateTime.Now;
		m_StateCode = 4;
		m_ServerSummary.StartedTime = StartedTime;
		m_ServerSummary.IsRunning = true;
		OnStartup();
		if (Logger.IsInfoEnabled)
		{
			Logger.Info($"The server instance {Name} has been started!");
		}
		return true;
	}

	protected virtual void OnStartup()
	{
	}

	protected virtual void OnStopped()
	{
	}

	public virtual void Stop()
	{
		if (Interlocked.CompareExchange(ref m_StateCode, 5, 4) == 4)
		{
			m_SocketServer.Stop();
			m_StateCode = 2;
			OnStopped();
			m_ServerSummary.IsRunning = false;
			m_ServerSummary.StartedTime = null;
			if (Logger.IsInfoEnabled)
			{
				Logger.Info($"The server instance {Name} has been stopped!");
			}
		}
	}

	private CommandInfo<ICommand<TAppSession, TRequestInfo>> GetCommandByName(string commandName)
	{
		if (m_CommandContainer.TryGetValue(commandName, out var value))
		{
			return value;
		}
		return null;
	}

	internal bool OnRawDataReceived(IAppSession session, byte[] buffer, int offset, int length)
	{
		return m_RawDataReceivedHandler?.Invoke((TAppSession)session, buffer, offset, length) ?? true;
	}

	protected virtual void ExecuteCommand(TAppSession session, TRequestInfo requestInfo)
	{
		if (m_RequestHandler == null)
		{
			CommandInfo<ICommand<TAppSession, TRequestInfo>> commandByName = GetCommandByName(requestInfo.Key);
			if (commandByName != null)
			{
				ICommand<TAppSession, TRequestInfo> command = commandByName.Command;
				CommandFilterAttribute[] filters = commandByName.Filters;
				session.CurrentCommand = requestInfo.Key;
				bool flag = false;
				if (filters == null)
				{
					command.ExecuteCommand(session, requestInfo);
				}
				else
				{
					CommandExecutingContext commandExecutingContext = new CommandExecutingContext(session, requestInfo, command);
					foreach (CommandFilterAttribute commandFilterAttribute in filters)
					{
						commandFilterAttribute.OnCommandExecuting(commandExecutingContext);
						if (commandExecutingContext.Cancel)
						{
							flag = true;
							if (Logger.IsInfoEnabled)
							{
								Logger.Info(session, $"The executing of the command {command.Name} was cancelled by the command filter {commandFilterAttribute.GetType().ToString()}.");
							}
							break;
						}
					}
					if (!flag)
					{
						command.ExecuteCommand(session, requestInfo);
						foreach (CommandFilterAttribute commandFilterAttribute2 in filters)
						{
							commandFilterAttribute2.OnCommandExecuted(commandExecutingContext);
						}
					}
				}
				if (!flag)
				{
					session.PrevCommand = requestInfo.Key;
					if (Config.LogCommand && Logger.IsInfoEnabled)
					{
						Logger.Info(session, $"Command - {requestInfo.Key}");
					}
				}
			}
			else
			{
				session.InternalHandleUnknownRequest(requestInfo);
			}
			session.LastActiveTime = DateTime.Now;
		}
		else
		{
			session.CurrentCommand = requestInfo.Key;
			try
			{
				m_RequestHandler(session, requestInfo);
			}
			catch (Exception e)
			{
				session.InternalHandleExcetion(e);
			}
			session.PrevCommand = requestInfo.Key;
			session.LastActiveTime = DateTime.Now;
			if (Config.LogCommand && Logger.IsInfoEnabled)
			{
				Logger.Info(session, $"Command - {requestInfo.Key}");
			}
		}
		Interlocked.Increment(ref m_TotalHandledRequests);
	}

	internal void ExecuteCommand(IAppSession session, TRequestInfo requestInfo)
	{
		ExecuteCommand((TAppSession)session, requestInfo);
	}

	void IRequestHandler<TRequestInfo>.ExecuteCommand(IAppSession session, TRequestInfo requestInfo)
	{
		ExecuteCommand((TAppSession)session, requestInfo);
	}

	private bool ExecuteConnectionFilters(IPEndPoint remoteAddress)
	{
		if (m_ConnectionFilters == null)
		{
			return true;
		}
		for (int i = 0; i < m_ConnectionFilters.Count; i++)
		{
			IConnectionFilter connectionFilter = m_ConnectionFilters[i];
			if (!connectionFilter.AllowConnect(remoteAddress))
			{
				if (Logger.IsInfoEnabled)
				{
					Logger.InfoFormat("A connection from {0} has been refused by filter {1}!", remoteAddress, connectionFilter.Name);
				}
				return false;
			}
		}
		return true;
	}

	IAppSession IAppServer.CreateAppSession(ISocketSession socketSession)
	{

		//registeredId = socketSession.SessionID;
		//ReturnSessionId.Invoke( registeredId );
		//WebSocketLoader._registeredDevices.Add("AYRG18061463", socketSession.SessionID);
		if (!ExecuteConnectionFilters(socketSession.RemoteEndPoint))
		{
			return NullAppSession;
		}
		TAppSession val = new TAppSession();
		if (!RegisterSession(socketSession.SessionID, val))
		{
			return NullAppSession;
		}
		val.Initialize(this, socketSession);
		//socketSession.Closed = (Action<ISocketSession, CloseReason>)Delegate.Combine(socketSession.Closed, new Action<ISocketSession, CloseReason>(OnSocketSessionClosed));
		if (Config.LogBasicSessionActivity && Logger.IsInfoEnabled)
		{
			Logger.InfoFormat("A new session connected!");
		}
		socketSession.Initialize(val);
		OnNewSessionConnected(val);
		return val;
	}

	protected virtual bool RegisterSession(string sessionID, TAppSession appSession)
	{
		return true;
	}

	protected virtual void OnNewSessionConnected(TAppSession session)
	{
		SessionHandler<TAppSession> newSessionConnected = m_NewSessionConnected;
        customAsyncResult customAsyncResult = new customAsyncResult()
        {
            AsyncState =newSessionConnected,
            AsyncWaitHandle = null,
            CompletedSynchronously = false,
            IsCompleted = true
        };
        Task task = Task.Run(() => OnNewSessionConnectedCallback(customAsyncResult));
        //newSessionConnected?.BeginInvoke(session, OnNewSessionConnectedCallback, newSessionConnected);
	}

	private void OnNewSessionConnectedCallback(IAsyncResult result)
	{
		try
		{
			SessionHandler<TAppSession> sessionHandler = (SessionHandler<TAppSession>)result.AsyncState;
			sessionHandler.EndInvoke(result);
		}
		catch (Exception message)
		{
			Logger.Error(message);
		}
	}

	public void ResetSessionSecurity(IAppSession session, SslProtocols security)
	{
		m_SocketServer.ResetSessionSecurity(session, security);
	}

	private void OnSocketSessionClosed(ISocketSession session, CloseReason reason)
	{
		if (Logger.IsInfoEnabled && (Config.LogBasicSessionActivity || (reason != CloseReason.ServerClosing && reason != CloseReason.ClientClosing && reason != CloseReason.ServerShutdown && reason != CloseReason.SocketError)))
		{
			Logger.Info(session, $"This session was closed for {reason}!");
		}
		TAppSession session2 = session.AppSession as TAppSession;
		session2.Connected = false;
		OnSessionClosed(session2, reason);
	}

	protected virtual void OnSessionClosed(TAppSession session, CloseReason reason)
	{
		//SessionHandler<TAppSession, CloseReason> sessionClosed = m_SessionClosed;
		////sessionClosed?.BeginInvoke(session, reason, OnSessionClosedCallback, sessionClosed);
		//customAsyncResult customAsyncResult = new customAsyncResult()
		//{
		//	AsyncState = sessionClosed,
		//	AsyncWaitHandle = null,
		//	CompletedSynchronously = false,
		//	IsCompleted = true
		//};
		///////بجای خط بالا باید خط زیر نوشته شود
  //      Task task = Task.Run(() => OnSessionClosedCallback(customAsyncResult));
  //      session.OnSessionClosed(reason);



        ////
        ///
        SessionHandler<TAppSession, CloseReason> sessionClosed = m_SessionClosed;
        customAsyncResult customAsyncResult = new customAsyncResult()
        {
            AsyncState = sessionClosed,
            AsyncWaitHandle = null,
            CompletedSynchronously = false,
            IsCompleted = true
        };
        /////بجای خط بالا باید خط زیر نوشته شود
        //OnSessionClosedCallback(customAsyncResult);
        sessionClosed?.BeginInvoke(session, reason, OnSessionClosedCallback, sessionClosed);

        session.OnSessionClosed(reason);
    }

	private void OnSessionClosedCallback(IAsyncResult result)
	{
		try
		{
			SessionHandler<TAppSession, CloseReason> sessionHandler = (SessionHandler<TAppSession, CloseReason>)result.AsyncState;
			sessionHandler.EndInvoke(result);
		}
		catch (Exception message)
		{
			Logger.Error(message);
		}
	}

	public abstract TAppSession GetAppSessionByID(string sessionID);

	IAppSession IAppServer.GetAppSessionByID(string sessionID)
	{
		return GetAppSessionByID(sessionID);
	}

	public virtual IEnumerable<TAppSession> GetSessions(Func<TAppSession, bool> critera)
	{
		throw new NotSupportedException();
	}

	public virtual IEnumerable<TAppSession> GetAllSessions()
	{
		throw new NotSupportedException();
	}

	private ServerSummary CreateServerSummary()
	{
		Type serverSummaryType = ServerSummaryType;
		ServerSummary serverSummary = (ServerSummary)Activator.CreateInstance(serverSummaryType);
		serverSummary.Name = Name;
		serverSummary.Listeners = Listeners;
		serverSummary.MaxConnectionNumber = Config.MaxConnectionNumber;
		return serverSummary;
	}

	ServerSummary IWorkItem.CollectServerSummary(NodeSummary nodeSummary)
	{
		UpdateServerSummary(m_ServerSummary);
		this.AsyncRun(delegate
		{
			OnServerSummaryCollected(nodeSummary, m_ServerSummary);
		}, delegate(Exception e)
		{
			Logger.Error(e);
		});
		return m_ServerSummary;
	}

	protected virtual void UpdateServerSummary(ServerSummary serverSummary)
	{
		DateTime now = DateTime.Now;
		serverSummary.IsRunning = m_StateCode == 4;
		serverSummary.TotalConnections = SessionCount;
		serverSummary.RequestHandlingSpeed = (double)(TotalHandledRequests - serverSummary.TotalHandledRequests) / now.Subtract(serverSummary.CollectedTime).TotalSeconds;
		serverSummary.TotalHandledRequests = TotalHandledRequests;
		serverSummary.AvialableSendingQueueItems = m_SocketServer.SendingQueuePool.AvialableItemsCount;
		serverSummary.TotalSendingQueueItems = m_SocketServer.SendingQueuePool.TotalItemsCount;
		serverSummary.CollectedTime = now;
	}

	protected virtual void OnServerSummaryCollected(NodeSummary nodeSummary, ServerSummary serverSummary)
	{
	}

	public void Dispose()
	{
		if (m_StateCode == 4)
		{
			Stop();
		}
	}
}
