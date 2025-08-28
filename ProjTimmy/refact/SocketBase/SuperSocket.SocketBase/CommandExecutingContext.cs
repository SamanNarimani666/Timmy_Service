using SuperSocket.SocketBase.Command;
using SuperSocket.SocketBase.Protocol;

namespace SuperSocket.SocketBase;

public class CommandExecutingContext
{
	public IAppSession Session { get; private set; }

	public IRequestInfo RequestInfo { get; private set; }

	public ICommand CurrentCommand { get; private set; }

	public bool Cancel { get; set; }

	public CommandExecutingContext(IAppSession session, IRequestInfo requestInfo, ICommand command)
	{
		Session = session;
		RequestInfo = requestInfo;
		CurrentCommand = command;
	}
}
