namespace SuperSocket.SocketBase.Command;

public class CommandUpdateInfo<T>
{
	public CommandUpdateAction UpdateAction { get; set; }

	public T Command { get; set; }
}
