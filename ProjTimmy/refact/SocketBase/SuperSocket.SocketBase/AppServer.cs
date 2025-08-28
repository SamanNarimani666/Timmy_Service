using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SuperSocket.SocketBase.Protocol;

namespace SuperSocket.SocketBase;

public abstract class AppServer<TAppSession, TRequestInfo> : AppServerBase<TAppSession, TRequestInfo> where TAppSession : AppSession<TAppSession, TRequestInfo>, IAppSession, new()where TRequestInfo : class, IRequestInfo
{
	private ConcurrentDictionary<string, TAppSession> m_SessionDict = new ConcurrentDictionary<string, TAppSession>(StringComparer.OrdinalIgnoreCase);

	private Timer m_ClearIdleSessionTimer;

	private Timer m_SessionSnapshotTimer;

	private KeyValuePair<string, TAppSession>[] m_SessionsSnapshot = new KeyValuePair<string, TAppSession>[0];

	public override int SessionCount => m_SessionDict.Count;

	private KeyValuePair<string, TAppSession>[] SessionSource
	{
		get
		{
			if (base.Config.DisableSessionSnapshot)
			{
				return m_SessionDict.ToArray();
			}
			return m_SessionsSnapshot;
		}
	}

	public AppServer()
	{
	}

	protected AppServer(IReceiveFilterFactory<TRequestInfo> protocol)
		: base(protocol)
	{
	}

	public override bool Start()
	{
		if (!base.Start())
		{
			return false;
		}
		if (!base.Config.DisableSessionSnapshot)
		{
			StartSessionSnapshotTimer();
		}
		if (base.Config.ClearIdleSession)
		{
			StartClearSessionTimer();
		}
		return true;
	}

	protected override bool RegisterSession(string sessionID, TAppSession appSession)
	{
		if (m_SessionDict.TryAdd(sessionID, appSession))
		{
			return true;
		}
		if (base.Logger.IsErrorEnabled)
		{
			base.Logger.Error(appSession, "The session is refused because the it's ID already exists!");
		}
		return false;
	}

	public override TAppSession GetAppSessionByID(string sessionID)
	{
		//AppServer appSession= new AppServer();
		//appSession.
		if (string.IsNullOrEmpty(sessionID))
		{
			return NullAppSession;
		}
		m_SessionDict.TryGetValue(sessionID, out var value);
		return value;
	}

	protected override void OnSessionClosed(TAppSession session, CloseReason reason)
	{
		string sessionID = session.SessionID;
		if (!string.IsNullOrEmpty(sessionID) && !m_SessionDict.TryRemove(sessionID, out var _) && base.Logger.IsErrorEnabled)
		{
			base.Logger.Error(session, "Failed to remove this session, Because it has't been in session container!");
		}
		base.OnSessionClosed(session, reason);
	}

	private void StartClearSessionTimer()
	{
		int num = base.Config.ClearIdleSessionInterval * 1000;
		m_ClearIdleSessionTimer = new Timer(ClearIdleSession, new object(), num, num);
	}

	private void ClearIdleSession(object state)
	{
		if (!Monitor.TryEnter(state))
		{
			return;
		}
		try
		{
			DateTime now = DateTime.Now;
			DateTime timeOut = now.AddSeconds(-base.Config.IdleSessionTimeOut);
			IEnumerable<TAppSession> source = from s in SessionSource.Where(delegate(KeyValuePair<string, TAppSession> s)
				{
					TAppSession value = s.Value;
					return value.LastActiveTime <= timeOut;
				})
				select s.Value;
			Parallel.ForEach(source, delegate(TAppSession s)
			{
				if (base.Logger.IsInfoEnabled)
				{
					base.Logger.Info(s, $"The session will be closed for {now.Subtract(s.LastActiveTime).TotalSeconds} timeout, the session start time: {s.StartTime}, last active time: {s.LastActiveTime}!");
				}
				s.Close(CloseReason.TimeOut);
			});
		}
		catch (Exception exception)
		{
			if (base.Logger.IsErrorEnabled)
			{
				base.Logger.Error("Clear idle session error!", exception);
			}
		}
		finally
		{
			Monitor.Exit(state);
		}
	}

	private void StartSessionSnapshotTimer()
	{
		int num = Math.Max(base.Config.SessionSnapshotInterval, 1) * 1000;
		m_SessionSnapshotTimer = new Timer(TakeSessionSnapshot, new object(), num, num);
	}

	private void TakeSessionSnapshot(object state)
	{
		if (Monitor.TryEnter(state))
		{
			Interlocked.Exchange(ref m_SessionsSnapshot, m_SessionDict.ToArray());
			Monitor.Exit(state);
		}
	}

	public override IEnumerable<TAppSession> GetSessions(Func<TAppSession, bool> critera)
	{
		return SessionSource.Select((KeyValuePair<string, TAppSession> p) => p.Value).Where(critera);
	}

	public override IEnumerable<TAppSession> GetAllSessions()
	{
		return SessionSource.Select((KeyValuePair<string, TAppSession> p) => p.Value);
	}

	public override void Stop()
	{
		base.Stop();
		if (m_SessionSnapshotTimer != null)
		{
			m_SessionSnapshotTimer.Change(-1, -1);
			m_SessionSnapshotTimer.Dispose();
			m_SessionSnapshotTimer = null;
		}
		if (m_ClearIdleSessionTimer != null)
		{
			m_ClearIdleSessionTimer.Change(-1, -1);
			m_ClearIdleSessionTimer.Dispose();
			m_ClearIdleSessionTimer = null;
		}
		KeyValuePair<string, TAppSession>[] array = m_SessionDict.ToArray();
		if (array.Length <= 0)
		{
			return;
		}
		Task[] array2 = new Task[array.Length];
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i] = Task.Factory.StartNew(delegate(object s)
			{
				TAppSession val = s as TAppSession;
				val?.Close(CloseReason.ServerShutdown);
			}, array[i].Value);
		}
		Task.WaitAll(array2);
	}
}
public class AppServer<TAppSession> : AppServer<TAppSession, StringRequestInfo> where TAppSession : AppSession<TAppSession, StringRequestInfo>, IAppSession, new()
{
	public AppServer()
		: base((IReceiveFilterFactory<StringRequestInfo>)new CommandLineReceiveFilterFactory())
	{
	}

	public AppServer(IReceiveFilterFactory<StringRequestInfo> receiveFilterFactory)
		: base(receiveFilterFactory)
	{
	}
}
public class AppServer : AppServer<AppSession>
{
	public AppServer()
	{
	}

	public AppServer(IReceiveFilterFactory<StringRequestInfo> receiveFilterFactory)
		: base(receiveFilterFactory)
	{
	}
}
