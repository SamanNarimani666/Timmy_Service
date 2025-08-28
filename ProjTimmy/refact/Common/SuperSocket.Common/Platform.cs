using System;
using System.Net.Sockets;

namespace SuperSocket.Common;

public static class Platform
{
	public static bool SupportSocketIOControlByCodeEnum { get; private set; }

	public static bool IsMono { get; private set; }

	static Platform()
	{
		try
		{
			Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
			socket.IOControl(IOControlCode.KeepAliveValues, null, null);
			SupportSocketIOControlByCodeEnum = true;
		}
		catch (NotSupportedException)
		{
			SupportSocketIOControlByCodeEnum = false;
		}
		catch (NotImplementedException)
		{
			SupportSocketIOControlByCodeEnum = false;
		}
		catch (Exception)
		{
			SupportSocketIOControlByCodeEnum = true;
		}
		Type type = Type.GetType("Mono.Runtime");
		IsMono = type != null;
	}
}
