using System;
using System.Linq;

namespace SuperSocket.SocketBase;

public static class Extensions
{
	public static IWorkItem GetServerByName(this IBootstrap bootstrap, string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentNullException("name");
		}
		return bootstrap.AppServers.FirstOrDefault((IWorkItem s) => name.Equals(s.Name, StringComparison.OrdinalIgnoreCase));
	}
}
