using System.Net.Sockets;

namespace SuperSocket.Common;

public static class SocketEx
{
	public static void SafeClose(this Socket socket)
	{
		if (socket == null || !socket.Connected)
		{
			return;
		}
		try
		{
			socket.Shutdown(SocketShutdown.Both);
		}
		catch
		{
		}
		try
		{
			socket.Close();
		}
		catch
		{
		}
	}

	public static void SendData(this Socket client, byte[] data)
	{
		client.SendData(data, 0, data.Length);
	}

	public static void SendData(this Socket client, byte[] data, int offset, int length)
	{
		int i = 0;
		int num = 0;
		for (; length - i > 0; i += num)
		{
			num = client.Send(data, offset + i, length - i, SocketFlags.None);
		}
	}
}
