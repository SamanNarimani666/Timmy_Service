namespace SuperSocket.SocketEngine;

internal static class SocketState
{
	public const int Normal = 0;

	public const int InClosing = 16;

	public const int Closed = 16777216;

	public const int InSending = 1;

	public const int InReceiving = 2;

	public const int InSendingReceivingMask = -4;
}
