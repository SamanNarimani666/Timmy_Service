using System.Configuration;
using SuperSocket.Common;
using SuperSocket.SocketBase.Config;

namespace SuperSocket.SocketEngine.Configuration;

[ConfigurationCollection(typeof(Server), AddItemName = "server")]
public class ServerCollection : GenericConfigurationElementCollection<Server, IServerConfig>
{
}
