using System;

namespace SuperSocket.SocketBase.Config;

[Serializable]
public class TypeProviderConfig : ITypeProvider
{
	public string Name { get; set; }

	public string Type { get; set; }
}
