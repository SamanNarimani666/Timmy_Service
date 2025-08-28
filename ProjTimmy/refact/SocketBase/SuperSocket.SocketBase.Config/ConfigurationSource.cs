using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using SuperSocket.Common;

namespace SuperSocket.SocketBase.Config;

[Serializable]
public class ConfigurationSource : RootConfig, IConfigurationSource, IRootConfig
{
    public IEnumerable<IServerConfig> Servers { get; set; }

    public IEnumerable<ITypeProvider> ServerTypes { get; set; }

    public IEnumerable<ITypeProvider> ConnectionFilters { get; set; }

    public IEnumerable<ITypeProvider> LogFactories { get; set; }

    public IEnumerable<ITypeProvider> ReceiveFilterFactories { get; set; }

    public IEnumerable<ITypeProvider> CommandLoaders { get; set; }

    public ConfigurationSource()
    {
    }

    public ConfigurationSource(bool intr)
    {
            Servers = new List<IServerConfig>() { new ServerConfig() {
            Name="SecureSuperWebSocket",
            ServerTypeName="SuperWebSocket",
            Ip="Any",
            Port=7788,
            Mode=SocketMode.Tcp,
            ListenBacklog=10000,
            MaxConnectionNumber=100000,
            MaxRequestLength=2048000
        }
        };

        ServerTypes=new List<ITypeProvider>() { new TypeProvider() {
            Name="SuperWebSocket",
            Type="SuperWebSocket.WebSocketServer, SuperWebSocket"
        }
        };

    }

    public ConfigurationSource(IConfigurationSource source)
        : base(source)
    {
        if (source.Servers != null && source.Servers.Any())
        {
            Servers = source.Servers.Select((IServerConfig s) => new ServerConfig(s)).ToArray();
        }
        if (source.ServerTypes != null && source.ServerTypes.Any())
        {
            ServerTypes = source.ServerTypes.Select((ITypeProvider s) => s.CopyPropertiesTo(new TypeProviderConfig())).ToArray();
        }
        if (source.ConnectionFilters != null && source.ConnectionFilters.Any())
        {
            ConnectionFilters = source.ConnectionFilters.Select((ITypeProvider s) => s.CopyPropertiesTo(new TypeProviderConfig())).ToArray();
        }
        if (source.LogFactories != null && source.LogFactories.Any())
        {
            LogFactories = source.LogFactories.Select((ITypeProvider s) => s.CopyPropertiesTo(new TypeProviderConfig())).ToArray();
        }
        if (source.ReceiveFilterFactories != null && source.ReceiveFilterFactories.Any())
        {
            ReceiveFilterFactories = source.ReceiveFilterFactories.Select((ITypeProvider s) => s.CopyPropertiesTo(new TypeProviderConfig())).ToArray();
        }
        if (source.CommandLoaders != null && source.CommandLoaders.Any())
        {
            CommandLoaders = source.CommandLoaders.Select((ITypeProvider s) => s.CopyPropertiesTo(new TypeProviderConfig())).ToArray();
        }
    }
}
