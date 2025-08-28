using System;

namespace SuperSocket.Common;

public class ErrorEventArgs : EventArgs
{
	public Exception Exception { get; private set; }

	public ErrorEventArgs(string message)
	{
		Exception = new Exception(message);
	}

	public ErrorEventArgs(Exception exception)
	{
		Exception = exception;
	}
}
