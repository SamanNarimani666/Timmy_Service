using System;

namespace SuperSocket.SocketBase.Logging;

public class ConsoleLog : ILog
{
	private const string m_MessageTemplate = "{0}-{1}: {2}";

	private const string m_Debug = "DEBUG";

	private const string m_Error = "ERROR";

	private const string m_Fatal = "FATAL";

	private const string m_Info = "INFO";

	private const string m_Warn = "WARN";

	private string m_Name;

	public bool IsDebugEnabled => true;

	public bool IsErrorEnabled => true;

	public bool IsFatalEnabled => true;

	public bool IsInfoEnabled => true;

	public bool IsWarnEnabled => true;

	public ConsoleLog(string name)
	{
		m_Name = name;
	}

	public void Debug(object message)
	{
		Console.WriteLine("{0}-{1}: {2}", m_Name, "DEBUG", message);
	}

	public void Debug(object message, Exception exception)
	{
		Console.WriteLine("{0}-{1}: {2}", m_Name, "DEBUG", string.Concat(message, Environment.NewLine, exception.Message, exception.StackTrace));
	}

	public void DebugFormat(string format, object arg0)
	{
		Console.WriteLine("{0}-{1}: {2}", m_Name, "DEBUG", string.Format(format, arg0));
	}

	public void DebugFormat(string format, params object[] args)
	{
		Console.WriteLine("{0}-{1}: {2}", m_Name, "DEBUG", string.Format(format, args));
	}

	public void DebugFormat(IFormatProvider provider, string format, params object[] args)
	{
		Console.WriteLine("{0}-{1}: {2}", m_Name, "DEBUG", string.Format(provider, format, args));
	}

	public void DebugFormat(string format, object arg0, object arg1)
	{
		Console.WriteLine("{0}-{1}: {2}", m_Name, "DEBUG", string.Format(format, arg0, arg1));
	}

	public void DebugFormat(string format, object arg0, object arg1, object arg2)
	{
		Console.WriteLine("{0}-{1}: {2}", m_Name, "DEBUG", string.Format(format, arg0, arg1, arg2));
	}

	public void Error(object message)
	{
		Console.WriteLine("{0}-{1}: {2}", m_Name, "ERROR", message);
	}

	public void Error(object message, Exception exception)
	{
		Console.WriteLine("{0}-{1}: {2}", m_Name, "ERROR", string.Concat(message, Environment.NewLine, exception.Message, exception.StackTrace));
	}

	public void ErrorFormat(string format, object arg0)
	{
		Console.WriteLine("{0}-{1}: {2}", m_Name, "ERROR", string.Format(format, arg0));
	}

	public void ErrorFormat(string format, params object[] args)
	{
		Console.WriteLine("{0}-{1}: {2}", m_Name, "ERROR", string.Format(format, args));
	}

	public void ErrorFormat(IFormatProvider provider, string format, params object[] args)
	{
		Console.WriteLine("{0}-{1}: {2}", m_Name, "ERROR", string.Format(provider, format, args));
	}

	public void ErrorFormat(string format, object arg0, object arg1)
	{
		Console.WriteLine("{0}-{1}: {2}", m_Name, "ERROR", string.Format(format, arg0, arg1));
	}

	public void ErrorFormat(string format, object arg0, object arg1, object arg2)
	{
		Console.WriteLine("{0}-{1}: {2}", m_Name, "ERROR", string.Format(format, arg0, arg2));
	}

	public void Fatal(object message)
	{
		Console.WriteLine("{0}-{1}: {2}", m_Name, "FATAL", message);
	}

	public void Fatal(object message, Exception exception)
	{
		Console.WriteLine("{0}-{1}: {2}", m_Name, "FATAL", string.Concat(message, Environment.NewLine, exception.Message, exception.StackTrace));
	}

	public void FatalFormat(string format, object arg0)
	{
		Console.WriteLine("{0}-{1}: {2}", m_Name, "FATAL", string.Format(format, arg0));
	}

	public void FatalFormat(string format, params object[] args)
	{
		Console.WriteLine("{0}-{1}: {2}", m_Name, "FATAL", string.Format(format, args));
	}

	public void FatalFormat(IFormatProvider provider, string format, params object[] args)
	{
		Console.WriteLine("{0}-{1}: {2}", m_Name, "FATAL", string.Format(provider, format, args));
	}

	public void FatalFormat(string format, object arg0, object arg1)
	{
		Console.WriteLine("{0}-{1}: {2}", m_Name, "FATAL", string.Format(format, arg0, arg1));
	}

	public void FatalFormat(string format, object arg0, object arg1, object arg2)
	{
		Console.WriteLine("{0}-{1}: {2}", m_Name, "FATAL", string.Format(format, arg0, arg1, arg2));
	}

	public void Info(object message)
	{
		Console.WriteLine("{0}-{1}: {2}", m_Name, "INFO", message);
	}

	public void Info(object message, Exception exception)
	{
		Console.WriteLine("{0}-{1}: {2}", m_Name, "INFO", string.Concat(message, Environment.NewLine, exception.Message, exception.StackTrace));
	}

	public void InfoFormat(string format, object arg0)
	{
		Console.WriteLine("{0}-{1}: {2}", m_Name, "INFO", string.Format(format, arg0));
	}

	public void InfoFormat(string format, params object[] args)
	{
		Console.WriteLine("{0}-{1}: {2}", m_Name, "INFO", string.Format(format, args));
	}

	public void InfoFormat(IFormatProvider provider, string format, params object[] args)
	{
		Console.WriteLine("{0}-{1}: {2}", m_Name, "INFO", string.Format(provider, format, args));
	}

	public void InfoFormat(string format, object arg0, object arg1)
	{
		Console.WriteLine("{0}-{1}: {2}", m_Name, "INFO", string.Format(format, arg0, arg1));
	}

	public void InfoFormat(string format, object arg0, object arg1, object arg2)
	{
		Console.WriteLine("{0}-{1}: {2}", m_Name, "INFO", string.Format(format, arg0, arg1, arg2));
	}

	public void Warn(object message)
	{
		Console.WriteLine("{0}-{1}: {2}", m_Name, "WARN", message);
	}

	public void Warn(object message, Exception exception)
	{
		Console.WriteLine("{0}-{1}: {2}", m_Name, "WARN", string.Concat(message, Environment.NewLine, exception.Message, exception.StackTrace));
	}

	public void WarnFormat(string format, object arg0)
	{
		Console.WriteLine("{0}-{1}: {2}", m_Name, "WARN", string.Format(format, arg0));
	}

	public void WarnFormat(string format, params object[] args)
	{
		Console.WriteLine("{0}-{1}: {2}", m_Name, "WARN", string.Format(format, args));
	}

	public void WarnFormat(IFormatProvider provider, string format, params object[] args)
	{
		Console.WriteLine("{0}-{1}: {2}", m_Name, "WARN", string.Format(provider, format, args));
	}

	public void WarnFormat(string format, object arg0, object arg1)
	{
		Console.WriteLine("{0}-{1}: {2}", m_Name, "WARN", string.Format(format, arg0, arg1));
	}

	public void WarnFormat(string format, object arg0, object arg1, object arg2)
	{
		Console.WriteLine("{0}-{1}: {2}", m_Name, "WARN", string.Format(format, arg0, arg1, arg2));
	}
}
