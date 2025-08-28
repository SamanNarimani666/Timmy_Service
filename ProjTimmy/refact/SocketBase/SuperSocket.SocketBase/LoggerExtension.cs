using System;
using SuperSocket.SocketBase.Logging;

namespace SuperSocket.SocketBase;

public static class LoggerExtension
{
	private const string m_PerfLogName = "Perf";

	private static readonly string m_SessionInfoTemplate = "Session: {0}/{1}";

	private static ILog m_PerfLog;

	public static void Error(this ILog logger, ISessionBase session, string title, Exception e)
	{
		logger.Error(string.Format(m_SessionInfoTemplate, session.SessionID, session.RemoteEndPoint) + Environment.NewLine + title, e);
	}

	public static void Error(this ILog logger, ISessionBase session, string message)
	{
		logger.Error(string.Format(m_SessionInfoTemplate, session.SessionID, session.RemoteEndPoint) + Environment.NewLine + message);
	}

	public static void Info(this ILog logger, ISessionBase session, string message)
	{
		string message2 = string.Format(m_SessionInfoTemplate, session.SessionID, session.RemoteEndPoint) + Environment.NewLine + message;
		logger.Info(message2);
	}

	public static void Debug(this ILog logger, ISessionBase session, string message)
	{
		if (logger.IsDebugEnabled)
		{
			logger.Debug(string.Format(m_SessionInfoTemplate, session.SessionID, session.RemoteEndPoint) + Environment.NewLine + message);
		}
	}

	public static void LogPerf(this IAppServer appServer, string message)
	{
		if (m_PerfLog == null)
		{
			lock ("Perf")
			{
				if (m_PerfLog == null)
				{
					m_PerfLog = appServer.LogFactory.GetLog("Perf");
				}
			}
		}
		if (m_PerfLog != null && m_PerfLog.IsInfoEnabled)
		{
			m_PerfLog.Info(message);
		}
	}
}
