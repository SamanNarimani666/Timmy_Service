using System.Configuration;
using SuperSocket.Common;
using SuperSocket.SocketBase.Config;

namespace SuperSocket.SocketEngine.Configuration;

[ConfigurationCollection(typeof(Listener))]
public class ListenerConfigCollection : GenericConfigurationElementCollectionBase<Listener, IListenerConfig>
{
}
