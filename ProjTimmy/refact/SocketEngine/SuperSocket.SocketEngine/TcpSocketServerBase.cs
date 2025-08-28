using System;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using SuperSocket.Common;
using SuperSocket.SocketBase;
using SuperSocket.SocketBase.Config;

namespace SuperSocket.SocketEngine;

internal abstract class TcpSocketServerBase : SocketServerBase
{
	private readonly byte[] m_KeepAliveOptionValues;

	private readonly byte[] m_KeepAliveOptionOutValues;

	private readonly int m_SendTimeOut;

	private readonly int m_ReceiveBufferSize;

	private readonly int m_SendBufferSize;

	public TcpSocketServerBase(IAppServer appServer, ListenerInfo[] listeners)
		: base(appServer, listeners)
	{
		IServerConfig config = appServer.Config;
		uint num = 0u;
		m_KeepAliveOptionValues = new byte[Marshal.SizeOf((object)num) * 3];
		m_KeepAliveOptionOutValues = new byte[m_KeepAliveOptionValues.Length];
		BitConverter.GetBytes(1u).CopyTo(m_KeepAliveOptionValues, 0);
		BitConverter.GetBytes((uint)(config.KeepAliveTime * 1000)).CopyTo(m_KeepAliveOptionValues, Marshal.SizeOf((object)num));
		BitConverter.GetBytes((uint)(config.KeepAliveInterval * 1000)).CopyTo(m_KeepAliveOptionValues, Marshal.SizeOf((object)num) * 2);
		m_SendTimeOut = config.SendTimeOut;
		m_ReceiveBufferSize = config.ReceiveBufferSize;
		m_SendBufferSize = config.SendBufferSize;
	}

	protected ISocketSession RegisterSession(Socket client, ISocketSession session)
	{
		if (m_SendTimeOut > 0)
		{
			client.SendTimeout = m_SendTimeOut;
		}
		if (m_ReceiveBufferSize > 0)
		{
			client.ReceiveBufferSize = m_ReceiveBufferSize;
		}
		if (m_SendBufferSize > 0)
		{
			client.SendBufferSize = m_SendBufferSize;
		}
		if (!Platform.SupportSocketIOControlByCodeEnum)
		{
			client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.KeepAlive, m_KeepAliveOptionValues);
		}
		else
		{
			client.IOControl(IOControlCode.KeepAliveValues, m_KeepAliveOptionValues, m_KeepAliveOptionOutValues);
		}
		client.NoDelay = true;
		client.UseOnlyOverlappedIO = true;
		client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.DontLinger, optionValue: true);
		IAppSession appSession = base.AppServer.CreateAppSession(session);
		if (appSession == null)
		{
			return null;
		}
		return session;
	}

	protected override ISocketListener CreateListener(ListenerInfo listenerInfo)
	{
		return new TcpAsyncSocketListener(listenerInfo);
	}
}
