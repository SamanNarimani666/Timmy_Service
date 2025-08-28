using System.Collections.Generic;
using System.Linq;
using SuperSocket.SocketBase;
using SuperSocket.SocketBase.Command;

namespace SuperWebSocket.SubProtocol;

public abstract class SubCommandBase<TWebSocketSession> : ISubCommand<TWebSocketSession>, ICommand, ISubCommandFilterLoader where TWebSocketSession : WebSocketSession<TWebSocketSession>, new()
{
	private SubCommandFilterAttribute[] m_Filters;

	public virtual string Name => GetType().Name;

	void ISubCommand<TWebSocketSession>.ExecuteCommand(TWebSocketSession session, SubRequestInfo requestInfo)
	{
		SubCommandFilterAttribute[] filters = m_Filters;
		if (filters == null || filters.Length == 0)
		{
			ExecuteCommand(session, requestInfo);
			return;
		}
		CommandExecutingContext commandExecutingContext = new CommandExecutingContext(session, requestInfo, this);
		foreach (SubCommandFilterAttribute subCommandFilterAttribute in filters)
		{
			subCommandFilterAttribute.OnCommandExecuting(commandExecutingContext);
			if (commandExecutingContext.Cancel)
			{
				break;
			}
		}
		if (!commandExecutingContext.Cancel)
		{
			ExecuteCommand(session, requestInfo);
			foreach (SubCommandFilterAttribute subCommandFilterAttribute in filters)
			{
				subCommandFilterAttribute.OnCommandExecuted(commandExecutingContext);
			}
		}
	}

	public abstract void ExecuteCommand(TWebSocketSession session, SubRequestInfo requestInfo);

	void ISubCommandFilterLoader.LoadSubCommandFilters(IEnumerable<SubCommandFilterAttribute> globalFilters)
	{
		List<SubCommandFilterAttribute> list = new List<SubCommandFilterAttribute>();
		if (globalFilters.Any())
		{
			list.AddRange(globalFilters);
		}
		SubCommandFilterAttribute[] array = GetType().GetCustomAttributes(inherit: true).OfType<SubCommandFilterAttribute>().ToArray();
		if (array.Any())
		{
			list.AddRange(array);
		}
		m_Filters = list.OrderBy((SubCommandFilterAttribute f) => f.Order).ToArray();
	}
}
public abstract class SubCommandBase : SubCommandBase<WebSocketSession>
{
}
