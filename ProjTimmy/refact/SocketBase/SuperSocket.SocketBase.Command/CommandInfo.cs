using System.Collections.Generic;
using System.Linq;
using SuperSocket.SocketBase.Protocol;

namespace SuperSocket.SocketBase.Command;

internal class CommandInfo<TCommand> where TCommand : ICommand
{
	public TCommand Command { get; private set; }

	public CommandFilterAttribute[] Filters { get; private set; }

	public CommandInfo(TCommand command, IEnumerable<CommandFilterAttribute> globalFilters)
	{
		Command = command;
		List<CommandFilterAttribute> list = new List<CommandFilterAttribute>();
		if (globalFilters != null && globalFilters.Any())
		{
			list.AddRange(globalFilters);
		}
		CommandFilterAttribute[] commandFilterAttributes = AppServerBase<AppSession, StringRequestInfo>.GetCommandFilterAttributes(command.GetType());
		if (commandFilterAttributes.Any())
		{
			list.AddRange(commandFilterAttributes);
		}
		if (list.Any())
		{
			Filters = list.OrderBy((CommandFilterAttribute f) => f.Order).ToArray();
		}
	}
}
