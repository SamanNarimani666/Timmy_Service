using System;

namespace SuperSocket.SocketBase;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
public abstract class CommandFilterAttribute : Attribute
{
	public int Order { get; set; }

	public abstract void OnCommandExecuting(CommandExecutingContext commandContext);

	public abstract void OnCommandExecuted(CommandExecutingContext commandContext);
}
