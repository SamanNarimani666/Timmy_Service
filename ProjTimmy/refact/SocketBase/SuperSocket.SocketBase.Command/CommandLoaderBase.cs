using System;
using System.Collections.Generic;
using SuperSocket.Common;
using SuperSocket.SocketBase.Config;

namespace SuperSocket.SocketBase.Command;

public abstract class CommandLoaderBase : ICommandLoader
{
	public event EventHandler<CommandUpdateEventArgs<ICommand>> Updated;

	public event EventHandler<Common.ErrorEventArgs> Error;



    public abstract bool Initialize<TCommand>(IRootConfig rootConfig, IAppServer appServer) where TCommand : ICommand;

	public abstract bool TryLoadCommands(out IEnumerable<ICommand> commands);

	protected void OnUpdated(IEnumerable<CommandUpdateInfo<ICommand>> commands)
	{
		this.Updated?.Invoke(this, new CommandUpdateEventArgs<ICommand>(commands));
	}

	protected void OnError(string message)
	{
		OnError(new Exception(message));
	}

	protected void OnError(Exception e)
	{
		this.Error?.Invoke(this, new Common.ErrorEventArgs(e));
	}
}
