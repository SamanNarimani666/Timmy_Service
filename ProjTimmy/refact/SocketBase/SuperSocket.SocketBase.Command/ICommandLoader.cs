using System;
using System.Collections.Generic;
using SuperSocket.Common;
using SuperSocket.SocketBase.Config;

namespace SuperSocket.SocketBase.Command;

public interface ICommandLoader
{
	event EventHandler<CommandUpdateEventArgs<ICommand>> Updated;

	event EventHandler<Common.ErrorEventArgs> Error;

	bool Initialize<TCommand>(IRootConfig rootConfig, IAppServer appServer) where TCommand : ICommand;

	bool TryLoadCommands(out IEnumerable<ICommand> commands);
}
