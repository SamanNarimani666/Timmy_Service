using System;
using System.Net;
using System.Net.Sockets;
using SuperSocket.Common;
using SuperSocket.SocketBase;
using SuperSocket.SocketBase.Config;

namespace SuperSocket.SocketEngine;

internal class UdpSocketListener : SocketListenerBase
{
	private Socket m_ListenSocket;

	public UdpSocketListener(ListenerInfo info)
		: base(info)
	{
	}

	public override bool Start(IServerConfig config)
	{
		try
		{
			m_ListenSocket = new Socket(base.EndPoint.AddressFamily, SocketType.Dgram, ProtocolType.Udp);
			m_ListenSocket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, optionValue: true);
			m_ListenSocket.Bind(base.EndPoint);
			if (Platform.SupportSocketIOControlByCodeEnum)
			{
				uint num = 2147483648u;
				uint num2 = 402653184u;
				uint ioControlCode = num | num2 | 0xCu;
				byte[] optionInValue = new byte[1] { Convert.ToByte(value: false) };
				byte[] optionOutValue = new byte[4];
				m_ListenSocket.IOControl((int)ioControlCode, optionInValue, optionOutValue);
			}
			SocketAsyncEventArgs socketAsyncEventArgs = new SocketAsyncEventArgs();
			socketAsyncEventArgs.Completed += eventArgs_Completed;
			socketAsyncEventArgs.RemoteEndPoint = new IPEndPoint(IPAddress.Any, 0);
			int num3 = ((config.ReceiveBufferSize <= 0) ? 2048 : config.ReceiveBufferSize);
			byte[] array = new byte[num3];
			socketAsyncEventArgs.SetBuffer(array, 0, array.Length);
			m_ListenSocket.ReceiveFromAsync(socketAsyncEventArgs);
			return true;
		}
		catch (Exception e)
		{
			OnError(e);
			return false;
		}
	}

	private void eventArgs_Completed(object sender, SocketAsyncEventArgs e)
	{
		if (e.SocketError != 0)
		{
			int socketError = (int)e.SocketError;
			if (socketError == 995 || socketError == 10004 || socketError == 10038)
			{
				return;
			}
			OnError(new SocketException(socketError));
		}
		if (e.LastOperation == SocketAsyncOperation.ReceiveFrom)
		{
			try
			{
				OnNewClientAcceptedAsync(m_ListenSocket, new object[2]
				{
					e.Buffer.CloneRange(e.Offset, e.BytesTransferred),
					e.RemoteEndPoint.Serialize()
				});
			}
			catch (Exception e2)
			{
				OnError(e2);
			}
			try
			{
				m_ListenSocket.ReceiveFromAsync(e);
			}
			catch (Exception e3)
			{
				OnError(e3);
			}
		}
	}

	public override void Stop()
	{
		if (m_ListenSocket == null)
		{
			return;
		}
		lock (this)
		{
			if (m_ListenSocket == null)
			{
				return;
			}
			if (!Platform.IsMono)
			{
				try
				{
					m_ListenSocket.Shutdown(SocketShutdown.Both);
				}
				catch
				{
				}
			}
			try
			{
				m_ListenSocket.Close();
			}
			catch
			{
			}
			finally
			{
				m_ListenSocket = null;
			}
		}
		OnStopped();
	}
}
