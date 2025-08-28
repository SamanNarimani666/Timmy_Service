using System;
using System.IO;

namespace SuperSocket.SocketBase.Logging;

public abstract class LogFactoryBase : ILogFactory
{
	protected string ConfigFile { get; private set; }

	protected bool IsSharedConfig { get; private set; }

	protected LogFactoryBase(string configFile)
	{
		if (Path.IsPathRooted(configFile))
		{
			ConfigFile = configFile;
			return;
		}
		if (Path.DirectorySeparatorChar != '\\')
		{
			configFile = Path.GetFileNameWithoutExtension(configFile) + ".unix" + Path.GetExtension(configFile);
		}
		AppDomain currentDomain = AppDomain.CurrentDomain;
		IsolationMode isolationMode = IsolationMode.None;
		object data = currentDomain.GetData(typeof(IsolationMode).Name);
		if (data != null)
		{
			isolationMode = (IsolationMode)data;
		}
		if (isolationMode == IsolationMode.None)
		{
			string text = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, configFile);
			if (File.Exists(text))
			{
				ConfigFile = text;
				return;
			}
			text = Path.Combine(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Config"), configFile);
			if (File.Exists(text))
			{
				ConfigFile = text;
			}
			else
			{
				ConfigFile = configFile;
			}
			return;
		}
		string text2 = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, configFile);
		if (File.Exists(text2))
		{
			ConfigFile = text2;
			return;
		}
		string fullName = Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.FullName;
		text2 = Path.Combine(fullName, AppDomain.CurrentDomain.FriendlyName + "." + configFile);
		if (File.Exists(text2))
		{
			ConfigFile = text2;
			return;
		}
		text2 = Path.Combine(fullName, configFile);
		if (File.Exists(text2))
		{
			ConfigFile = text2;
			IsSharedConfig = true;
			return;
		}
		fullName = Path.Combine(fullName, "Config");
		text2 = Path.Combine(fullName, AppDomain.CurrentDomain.FriendlyName + "." + configFile);
		if (File.Exists(text2))
		{
			ConfigFile = text2;
			return;
		}
		text2 = Path.Combine(fullName, configFile);
		if (File.Exists(text2))
		{
			ConfigFile = text2;
			IsSharedConfig = true;
		}
		else
		{
			ConfigFile = configFile;
		}
	}

	public abstract ILog GetLog(string name);
}
