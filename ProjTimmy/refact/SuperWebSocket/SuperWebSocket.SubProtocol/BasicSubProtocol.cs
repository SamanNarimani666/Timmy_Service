using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using SuperSocket.Common;
using SuperSocket.SocketBase;
using SuperSocket.SocketBase.Config;
using SuperSocket.SocketBase.Logging;
using SuperSocket.SocketBase.Protocol;
using SuperWebSocket.Config;

namespace SuperWebSocket.SubProtocol;

public class BasicSubProtocol<TWebSocketSession> : SubProtocolBase<TWebSocketSession> where TWebSocketSession : WebSocketSession<TWebSocketSession>, new()
{
	public const string DefaultName = "Basic";

	private List<Assembly> m_CommandAssemblies = new List<Assembly>();

	private Dictionary<string, ISubCommand<TWebSocketSession>> m_CommandDict;

	private ILog m_Logger;

	private SubCommandFilterAttribute[] m_GlobalFilters;

	internal static BasicSubProtocol<TWebSocketSession> CreateDefaultSubProtocol()
	{
		Assembly assembly = typeof(TWebSocketSession).Assembly;
		if (assembly == Assembly.GetExecutingAssembly())
		{
			assembly = Assembly.GetEntryAssembly();
		}
		return new BasicSubProtocol<TWebSocketSession>("Basic", assembly);
	}

	public BasicSubProtocol()
		: this("Basic", Assembly.GetCallingAssembly())
	{
	}

	public BasicSubProtocol(string name)
		: this(name, Assembly.GetCallingAssembly())
	{
	}

	public BasicSubProtocol(IEnumerable<Assembly> commandAssemblies)
		: this("Basic", commandAssemblies, (IRequestInfoParser<SubRequestInfo>)new BasicSubCommandParser())
	{
	}

	public BasicSubProtocol(Assembly commandAssembly)
		: this("Basic", (IEnumerable<Assembly>)new List<Assembly> { commandAssembly }, (IRequestInfoParser<SubRequestInfo>)new BasicSubCommandParser())
	{
	}

	public BasicSubProtocol(string name, Assembly commandAssembly)
		: this(name, (IEnumerable<Assembly>)new List<Assembly> { commandAssembly }, (IRequestInfoParser<SubRequestInfo>)new BasicSubCommandParser())
	{
	}

	public BasicSubProtocol(string name, IEnumerable<Assembly> commandAssemblies)
		: this(name, commandAssemblies, (IRequestInfoParser<SubRequestInfo>)new BasicSubCommandParser())
	{
	}

	public BasicSubProtocol(string name, IEnumerable<Assembly> commandAssemblies, IRequestInfoParser<SubRequestInfo> requestInfoParser)
		: base(name)
	{
		m_CommandAssemblies.AddRange(commandAssemblies.Where((Assembly a) => a != null));
		base.SubRequestParser = requestInfoParser;
	}

	private void DiscoverCommands()
	{
		List<ISubCommand<TWebSocketSession>> list = new List<ISubCommand<TWebSocketSession>>();
		foreach (Assembly commandAssembly in m_CommandAssemblies)
		{
			list.AddRange(commandAssembly.GetImplementedObjectsByInterface<ISubCommand<TWebSocketSession>>());
		}
		m_CommandDict = new Dictionary<string, ISubCommand<TWebSocketSession>>(list.Count, StringComparer.OrdinalIgnoreCase);
		list.ForEach(delegate(ISubCommand<TWebSocketSession> c)
		{
			if (c is ISubCommandFilterLoader subCommandFilterLoader)
			{
				subCommandFilterLoader.LoadSubCommandFilters(m_GlobalFilters);
			}
			m_CommandDict.Add(c.Name, c);
		});
	}

	public override bool Initialize(IAppServer appServer, SubProtocolConfig protocolConfig, ILog logger)
	{
		m_Logger = logger;
		IServerConfig config = appServer.Config;
		m_GlobalFilters = (from a in appServer.GetType().GetCustomAttributes(inherit: true).OfType<SubCommandFilterAttribute>()
			where string.IsNullOrEmpty(a.SubProtocol) || base.Name.Equals(a.SubProtocol, StringComparison.OrdinalIgnoreCase)
			select a).ToArray();
		if (base.Name.Equals("Basic", StringComparison.OrdinalIgnoreCase))
		{
			string value = config.Options.GetValue("commandAssembly");
			if (!string.IsNullOrEmpty(value) && !ResolveCommmandAssembly(value))
			{
				return false;
			}
		}
		if (protocolConfig != null && protocolConfig.Commands != null)
		{
			foreach (CommandConfig command in protocolConfig.Commands)
			{
				string value2 = command.Options.GetValue("assembly");
				if (!string.IsNullOrEmpty(value2) && !ResolveCommmandAssembly(value2))
				{
					return false;
				}
			}
		}
		DiscoverCommands();
		return true;
	}

	private bool ResolveCommmandAssembly(string definition)
	{
		try
		{
			IEnumerable<Assembly> assembliesFromString = AssemblyUtil.GetAssembliesFromString(definition);
			if (assembliesFromString.Any())
			{
				m_CommandAssemblies.AddRange(assembliesFromString);
			}
			return true;
		}
		catch (Exception message)
		{
			m_Logger.Error(message);
			return false;
		}
	}

	public override bool TryGetCommand(string name, out ISubCommand<TWebSocketSession> command)
	{
		return m_CommandDict.TryGetValue(name, out command);
	}
}
public class BasicSubProtocol : BasicSubProtocol<WebSocketSession>
{
	public BasicSubProtocol()
		: base(Assembly.GetCallingAssembly())
	{
	}

	public BasicSubProtocol(string name)
		: base(name, Assembly.GetCallingAssembly())
	{
	}

	public BasicSubProtocol(Assembly commandAssembly)
		: base(commandAssembly)
	{
	}

	public BasicSubProtocol(IEnumerable<Assembly> commandAssemblies)
		: base(commandAssemblies)
	{
	}

	public BasicSubProtocol(string name, Assembly commandAssembly)
		: base(name, commandAssembly)
	{
	}

	public BasicSubProtocol(string name, IEnumerable<Assembly> commandAssemblies)
		: base(name, commandAssemblies)
	{
	}

	public BasicSubProtocol(string name, IEnumerable<Assembly> commandAssemblies, IRequestInfoParser<SubRequestInfo> requestInfoParser)
		: base(name, commandAssemblies, requestInfoParser)
	{
	}
}
