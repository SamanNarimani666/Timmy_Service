using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Security.Authentication;
using System.Threading;
using SuperSocket.Common;
using SuperSocket.SocketBase;
using SuperSocket.SocketBase.Config;

namespace SuperSocket.SocketEngine;

internal abstract class SocketSession : ISocketSession, ISessionBase
{
	private const string m_GeneralErrorMessage = "Unexpected error";

	private const string m_GeneralSocketErrorMessage = "Unexpected socket error: {0}";

	private const int m_CloseReasonMagic = 256;

	protected readonly object SyncRoot = new object();

	private int m_State;

	private ISmartPool<SendingQueue> m_SendingQueuePool;

	private SendingQueue m_SendingQueue;

	private Socket m_Client;

	public IAppSession AppSession { get; private set; }

	protected bool SyncSend { get; private set; }

	public string SessionID { get; private set; }

	public IServerConfig Config { get; set; }

	public Action<ISocketSession, CloseReason> Closed { get; set; }

	public Socket Client => m_Client;

	protected bool IsInClosingOrClosed => m_State >= 16;

	protected bool IsClosed => m_State >= 16777216;

	public virtual IPEndPoint LocalEndPoint { get; protected set; }

	public virtual IPEndPoint RemoteEndPoint { get; protected set; }

	public SslProtocols SecureProtocol { get; set; }

	public abstract int OrigReceiveOffset { get; }

	protected void LogError(Exception exception)
	{
		if (!IsIgnorableException(exception, out var socketErrorCode))
		{
			string title = ((socketErrorCode > 0) ? $"Unexpected socket error: {socketErrorCode}" : "Unexpected error");
			AppSession.Logger.Error(this, title, exception);
		}
	}

	protected void LogError(string message, Exception exception)
	{
		if (!IsIgnorableException(exception, out var _))
		{
			AppSession.Logger.Error(this, message, exception);
		}
	}

	protected void LogError(int socketErrorCode)
	{
		if (Config.LogAllSocketException || !IsIgnorableSocketError(socketErrorCode))
		{
			AppSession.Logger.Error(this, $"Unexpected socket error: {socketErrorCode}", new SocketException(socketErrorCode));
		}
	}

	private void AddStateFlag(int stateValue)
	{
		int state;
		int value;
		do
		{
			state = m_State;
			value = m_State | stateValue;
		}
		while (Interlocked.CompareExchange(ref m_State, value, state) != state);
	}

	private bool TryAddStateFlag(int stateValue)
	{
		int state;
		int num2;
		do
		{
			state = m_State;
			int num = m_State | stateValue;
			if (state == num)
			{
				return false;
			}
			num2 = Interlocked.CompareExchange(ref m_State, num, state);
		}
		while (num2 != state);
		return true;
	}

	private void RemoveStateFlag(int stateValue)
	{
		int state;
		int value;
		do
		{
			state = m_State;
			value = m_State & ~stateValue;
		}
		while (Interlocked.CompareExchange(ref m_State, value, state) != state);
	}

	private bool CheckState(int stateValue)
	{
		return (m_State & stateValue) == stateValue;
	}

	public SocketSession(Socket client)
		: this(Guid.NewGuid().ToString())
	{
		if (client == null)
		{
			throw new ArgumentNullException("client");
		}
		m_Client = client;
		LocalEndPoint = (IPEndPoint)client.LocalEndPoint;
		RemoteEndPoint = (IPEndPoint)client.RemoteEndPoint;
	}

	public SocketSession(string sessionID)
	{
		SessionID = sessionID;
	}

	public virtual void Initialize(IAppSession appSession)
	{
		AppSession = appSession;
		Config = appSession.Config;
		SyncSend = Config.SyncSend;
		m_SendingQueuePool = ((SocketServerBase)((ISocketServerAccessor)appSession.AppServer).SocketServer).SendingQueuePool;
		if (m_SendingQueuePool.TryGet(out var item))
		{
			m_SendingQueue = item;
			item.StartEnqueue();
		}
	}

	public abstract void Start();

	protected virtual void StartSession()
	{
		AppSession.StartSession();
	}

	protected virtual void OnClosed(CloseReason reason)
	{
		if (!TryAddStateFlag(16777216))
		{
			return;
		}
		while (true)
		{
			SendingQueue sendingQueue = m_SendingQueue;
			if (sendingQueue == null)
			{
				break;
			}
			if (Interlocked.CompareExchange(ref m_SendingQueue, null, sendingQueue) == sendingQueue)
			{
				sendingQueue.Clear();
				m_SendingQueuePool.Push(sendingQueue);
				break;
			}
		}
		Closed?.Invoke(this, reason);
	}

	public bool TrySend(IList<ArraySegment<byte>> segments)
	{
		SendingQueue sendingQueue = m_SendingQueue;
		ushort trackID = sendingQueue.TrackID;
		if (!sendingQueue.Enqueue(segments, trackID))
		{
			return false;
		}
		StartSend(sendingQueue, trackID, initial: true);
		return true;
	}

	public bool TrySend(ArraySegment<byte> segment)
	{
		if (IsClosed)
		{
			return false;
		}
		SendingQueue sendingQueue = m_SendingQueue;
		if (sendingQueue == null)
		{
			return false;
		}
		ushort trackID = sendingQueue.TrackID;
		if (!sendingQueue.Enqueue(segment, trackID))
		{
			return false;
		}
		StartSend(sendingQueue, trackID, initial: true);
		return true;
	}

	protected abstract void SendAsync(SendingQueue queue);

	protected abstract void SendSync(SendingQueue queue);

	private void Send(SendingQueue queue)
	{
		if (SyncSend)
		{
			SendSync(queue);
		}
		else
		{
			SendAsync(queue);
		}
	}

	private void StartSend(SendingQueue queue, int sendingTrackID, bool initial)
	{
		if (initial)
		{
			if (!TryAddStateFlag(1))
			{
				return;
			}
			SendingQueue sendingQueue = m_SendingQueue;
			if (sendingQueue != queue || sendingTrackID != sendingQueue.TrackID)
			{
				OnSendEnd(isInClosingOrClosed: false);
				return;
			}
		}
		if (IsInClosingOrClosed)
		{
			OnSendEnd(isInClosingOrClosed: true);
			return;
		}
		if (!m_SendingQueuePool.TryGet(out var item))
		{
			AppSession.Logger.Error("There is no enougth sending queue can be used.");
			OnSendEnd(isInClosingOrClosed: false);
			Close(CloseReason.InternalError);
			return;
		}
		SendingQueue objA = Interlocked.CompareExchange(ref m_SendingQueue, item, queue);
		if (!object.ReferenceEquals(objA, queue))
		{
			if (item != null)
			{
				m_SendingQueuePool.Push(item);
			}
			if (IsInClosingOrClosed)
			{
				OnSendEnd(isInClosingOrClosed: true);
				return;
			}
			OnSendEnd(isInClosingOrClosed: false);
			AppSession.Logger.Error("Failed to switch the sending queue.");
			Close(CloseReason.InternalError);
		}
		else
		{
			item.StartEnqueue();
			queue.StopEnqueue();
			if (queue.Count == 0)
			{
				AppSession.Logger.Error("There is no data to be sent in the queue.");
				m_SendingQueuePool.Push(queue);
				OnSendEnd(isInClosingOrClosed: false);
				Close(CloseReason.InternalError);
			}
			else
			{
				Send(queue);
			}
		}
	}

	private void OnSendEnd(bool isInClosingOrClosed)
	{
		RemoveStateFlag(1);
		if (isInClosingOrClosed && ValidateNotInSendingReceiving())
		{
			FireCloseEvent();
		}
	}

	protected virtual void OnSendingCompleted(SendingQueue queue)
	{
		queue.Clear();
		m_SendingQueuePool.Push(queue);
		if (IsInClosingOrClosed)
		{
			OnSendEnd(isInClosingOrClosed: true);
			return;
		}
		SendingQueue sendingQueue = m_SendingQueue;
		if (sendingQueue.Count == 0)
		{
			OnSendEnd(isInClosingOrClosed: false);
			if (sendingQueue.Count > 0)
			{
				StartSend(sendingQueue, sendingQueue.TrackID, initial: true);
			}
		}
		else
		{
			StartSend(sendingQueue, sendingQueue.TrackID, initial: false);
		}
	}

	public abstract void ApplySecureProtocol();

	public Stream GetUnderlyStream()
	{
		return new NetworkStream(Client);
	}

	public virtual void Close(CloseReason reason)
	{
		if (!TryAddStateFlag(16))
		{
			return;
		}
		Socket client = m_Client;
		if (client != null && Interlocked.CompareExchange(ref m_Client, null, client) == client)
		{
			AddStateFlag((int)(reason + 1) * 256);
			client.SafeClose();
			if (ValidateNotInSendingReceiving())
			{
				OnClosed(reason);
			}
		}
	}

	protected void OnSendError(SendingQueue queue, CloseReason closeReason)
	{
		queue.Clear();
		m_SendingQueuePool.Push(queue);
		OnSendEnd(isInClosingOrClosed: false);
		ValidateClosed(closeReason);
	}

	protected void OnReceiveError(CloseReason closeReason)
	{
		OnReceiveEnded();
		ValidateClosed(closeReason);
	}

	protected void OnReceiveStarted()
	{
		AddStateFlag(2);
	}

	protected void OnReceiveEnded()
	{
		RemoveStateFlag(2);
	}

	private bool ValidateNotInSendingReceiving()
	{
		int state = m_State;
		if ((state & -4) == state)
		{
			return true;
		}
		return false;
	}

	private void FireCloseEvent()
	{
		OnClosed((CloseReason)(m_State / 256 - 1));
	}

	private void ValidateClosed(CloseReason closeReason)
	{
		if (IsClosed)
		{
			return;
		}
		if (CheckState(16))
		{
			if (ValidateNotInSendingReceiving())
			{
				FireCloseEvent();
			}
		}
		else
		{
			Close(closeReason);
		}
	}

	protected virtual bool IsIgnorableSocketError(int socketErrorCode)
	{
		if (socketErrorCode == 10004 || socketErrorCode == 10053 || socketErrorCode == 10054 || socketErrorCode == 10058 || socketErrorCode == 995 || socketErrorCode == -1073741299)
		{
			return true;
		}
		return false;
	}

	protected virtual bool IsIgnorableException(Exception e, out int socketErrorCode)
	{
		socketErrorCode = 0;
		if (e is ObjectDisposedException || e is NullReferenceException)
		{
			return true;
		}
		SocketException ex = null;
		if (e is IOException)
		{
			if (e.InnerException is ObjectDisposedException || e.InnerException is NullReferenceException)
			{
				return true;
			}
			ex = e.InnerException as SocketException;
		}
		else
		{
			ex = e as SocketException;
		}
		if (ex == null)
		{
			return false;
		}
		socketErrorCode = ex.ErrorCode;
		if (Config.LogAllSocketException)
		{
			return false;
		}
		return IsIgnorableSocketError(socketErrorCode);
	}
}
