using System;
using System.Net;
using System.Net.Sockets;
using System.Security.Authentication;
using System.Threading;
using SuperSocket.SocketBase;
using SuperSocket.SocketBase.Protocol;

namespace SuperSocket.SocketEngine;

internal class UdpSocketServer<TRequestInfo> : SocketServerBase where TRequestInfo : IRequestInfo
{
	private IPEndPoint m_EndPointIPv4;

	private IPEndPoint m_EndPointIPv6;

	private bool m_IsUdpRequestInfo;

	private IReceiveFilter<TRequestInfo> m_UdpRequestFilter;

	private int m_ConnectionCount;

	private IRequestHandler<TRequestInfo> m_RequestHandler;

	public UdpSocketServer(IAppServer appServer, ListenerInfo[] listeners)
		: base(appServer, listeners)
	{
		m_RequestHandler = appServer as IRequestHandler<TRequestInfo>;
		m_EndPointIPv4 = new IPEndPoint(IPAddress.Any, 0);
		m_EndPointIPv6 = new IPEndPoint(IPAddress.IPv6Any, 0);
		m_IsUdpRequestInfo = typeof(TRequestInfo).IsSubclassOf(typeof(UdpRequestInfo));
		m_UdpRequestFilter = ((IReceiveFilterFactory<TRequestInfo>)appServer.ReceiveFilterFactory).CreateFilter(appServer, null, null);
	}

	protected override void OnNewClientAccepted(ISocketListener listener, Socket client, object state)
	{
		object[] array = state as object[];
		byte[] receivedData = array[0] as byte[];
		SocketAddress socketAddress = array[1] as SocketAddress;
		IPEndPoint remoteEndPoint = ((socketAddress.Family == AddressFamily.InterNetworkV6) ? m_EndPointIPv6.Create(socketAddress) : m_EndPointIPv4.Create(socketAddress)) as IPEndPoint;
		try
		{
			if (m_IsUdpRequestInfo)
			{
				ProcessPackageWithSessionID(client, remoteEndPoint, receivedData);
			}
			else
			{
				ProcessPackageWithoutSessionID(client, remoteEndPoint, receivedData);
			}
		}
		catch (Exception exception)
		{
			if (base.AppServer.Logger.IsErrorEnabled)
			{
				base.AppServer.Logger.Error("Process UDP package error!", exception);
			}
		}
	}

	private void ProcessPackageWithSessionID(Socket listenSocket, IPEndPoint remoteEndPoint, byte[] receivedData)
	{
		TRequestInfo val;
		int rest;
		try
		{
			val = m_UdpRequestFilter.Filter(receivedData, 0, receivedData.Length, toBeCopied: false, out rest);
		}
		catch (Exception exception)
		{
			if (base.AppServer.Logger.IsErrorEnabled)
			{
				base.AppServer.Logger.Error("Failed to parse UDP package!", exception);
			}
			return;
		}
		UdpRequestInfo udpRequestInfo = val as UdpRequestInfo;
		if (rest > 0)
		{
			if (base.AppServer.Logger.IsErrorEnabled)
			{
				base.AppServer.Logger.Error("The output parameter rest must be zero in this case!");
			}
			return;
		}
		if (udpRequestInfo == null)
		{
			if (base.AppServer.Logger.IsErrorEnabled)
			{
				base.AppServer.Logger.Error("Invalid UDP package format!");
			}
			return;
		}
		if (string.IsNullOrEmpty(udpRequestInfo.SessionID))
		{
			if (base.AppServer.Logger.IsErrorEnabled)
			{
				base.AppServer.Logger.Error("Failed to get session key from UDP package!");
			}
			return;
		}
		string sessionID = udpRequestInfo.SessionID;
		IAppSession appSession = base.AppServer.GetAppSessionByID(sessionID);
		if (appSession == null)
		{
			if (!DetectConnectionNumber(remoteEndPoint))
			{
				return;
			}
			UdpSocketSession udpSocketSession = new UdpSocketSession(listenSocket, remoteEndPoint, sessionID);
			appSession = base.AppServer.CreateAppSession(udpSocketSession);
			if (appSession == null)
			{
				return;
			}
			Interlocked.Increment(ref m_ConnectionCount);
			udpSocketSession.Closed = (Action<ISocketSession, CloseReason>)Delegate.Combine(udpSocketSession.Closed, new Action<ISocketSession, CloseReason>(OnSocketSessionClosed));
			udpSocketSession.Start();
		}
		else
		{
			UdpSocketSession udpSocketSession2 = appSession.SocketSession as UdpSocketSession;
			udpSocketSession2.UpdateRemoteEndPoint(remoteEndPoint);
		}
		m_RequestHandler.ExecuteCommand(appSession, val);
	}

	private void ProcessPackageWithoutSessionID(Socket listenSocket, IPEndPoint remoteEndPoint, byte[] receivedData)
	{
		string sessionID = remoteEndPoint.ToString();
		IAppSession appSessionByID = base.AppServer.GetAppSessionByID(sessionID);
		if (appSessionByID == null)
		{
			if (DetectConnectionNumber(remoteEndPoint))
			{
				UdpSocketSession udpSocketSession = new UdpSocketSession(listenSocket, remoteEndPoint, sessionID);
				appSessionByID = base.AppServer.CreateAppSession(udpSocketSession);
				if (appSessionByID != null)
				{
					Interlocked.Increment(ref m_ConnectionCount);
					udpSocketSession.Closed = (Action<ISocketSession, CloseReason>)Delegate.Combine(udpSocketSession.Closed, new Action<ISocketSession, CloseReason>(OnSocketSessionClosed));
					udpSocketSession.Start();
					appSessionByID.ProcessRequest(receivedData, 0, receivedData.Length, toBeCopied: false);
				}
			}
		}
		else
		{
			appSessionByID.ProcessRequest(receivedData, 0, receivedData.Length, toBeCopied: false);
		}
	}

	private void OnSocketSessionClosed(ISocketSession socketSession, CloseReason closeReason)
	{
		Interlocked.Decrement(ref m_ConnectionCount);
	}

	private bool DetectConnectionNumber(EndPoint remoteEndPoint)
	{
		if (m_ConnectionCount >= base.AppServer.Config.MaxConnectionNumber)
		{
			if (base.AppServer.Logger.IsErrorEnabled)
			{
				base.AppServer.Logger.ErrorFormat("Cannot accept a new UDP connection from {0}, the max connection number {1} has been exceed!", remoteEndPoint.ToString(), base.AppServer.Config.MaxConnectionNumber);
			}
			return false;
		}
		return true;
	}

	protected override ISocketListener CreateListener(ListenerInfo listenerInfo)
	{
		return new UdpSocketListener(listenerInfo);
	}

	public override void ResetSessionSecurity(IAppSession session, SslProtocols security)
	{
		throw new NotSupportedException();
	}
}
