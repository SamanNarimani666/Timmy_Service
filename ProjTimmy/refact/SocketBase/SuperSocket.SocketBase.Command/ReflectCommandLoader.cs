using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using SuperSocket.Common;
using SuperSocket.SocketBase.Config;

namespace SuperSocket.SocketBase.Command;

public class ReflectCommandLoader : CommandLoaderBase
{
	private Type m_CommandType;

	private IAppServer m_AppServer;

	public override bool Initialize<TCommand>(IRootConfig rootConfig, IAppServer appServer)
	{
		m_CommandType = typeof(TCommand);
		m_AppServer = appServer;
		return true;
	}

	public override bool TryLoadCommands(out IEnumerable<ICommand> commands)
	{
		commands = null;
		List<Assembly> list = new List<Assembly>();
		if (m_AppServer.GetType().Assembly != GetType().Assembly)
		{
			list.Add(m_AppServer.GetType().Assembly);
		}
		string value = m_AppServer.Config.Options.GetValue("commandAssembly");
		if (!string.IsNullOrEmpty(value))
		{
			OnError("The configuration attribute 'commandAssembly' is not in used, please try to use the child node 'commandAssemblies' instead!");
			return false;
		}
		if (m_AppServer.Config.CommandAssemblies != null && m_AppServer.Config.CommandAssemblies.Any())
		{
			try
			{
				IEnumerable<Assembly> assembliesFromStrings = AssemblyUtil.GetAssembliesFromStrings(m_AppServer.Config.CommandAssemblies.Select((ICommandAssemblyConfig a) => a.Assembly).ToArray());
				if (assembliesFromStrings.Any())
				{
					list.AddRange(assembliesFromStrings);
				}
			}
			catch (Exception innerException)
			{
				OnError(new Exception("Failed to load defined command assemblies!", innerException));
				return false;
			}
		}
		if (!list.Any())
		{
			list.Add(Assembly.GetEntryAssembly());
		}
		List<ICommand> list2 = new List<ICommand>();
		foreach (Assembly item in list)
		{
			try
			{
				list2.AddRange(item.GetImplementedObjectsByInterface<ICommand>(m_CommandType));
			}
			catch (Exception innerException2)
			{
				OnError(new Exception($"Failed to get commands from the assembly {item.FullName}!", innerException2));
				return false;
			}
		}
		commands = list2;
		return true;
	}
}
