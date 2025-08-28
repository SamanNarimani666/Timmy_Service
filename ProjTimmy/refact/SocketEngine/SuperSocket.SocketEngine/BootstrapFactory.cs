using System;
using System.Configuration;
using Microsoft.Extensions.Configuration;
using SuperSocket.SocketBase;
using SuperSocket.SocketBase.Config;

namespace SuperSocket.SocketEngine;

public static  class BootstrapFactory
{
 

    
    public static IBootstrap CreateBootstrap(SocketBase.Config.IConfigurationSource config)
	{
		if (config.Isolation == IsolationMode.AppDomain)
		{
			return new AppDomainBootstrap(config);
		}
		return new DefaultBootstrap(config);
	}

	public static IBootstrap CreateBootstrap()
	{
		object section = System.Configuration.ConfigurationManager.GetSection("superSocket");
		if (section == null)
		{
			section = System.Configuration.ConfigurationManager.GetSection("socketServer");
		}
		return CreateBootstrap(section as SocketBase.Config.IConfigurationSource);
	}

	public static IBootstrap CreateBootstrap(string configSectionName)
	{
		if (!(System.Configuration.ConfigurationManager.GetSection(configSectionName) is SocketBase.Config.IConfigurationSource config))
		{
			throw new ArgumentException("Invalid section name.");
		}
		return CreateBootstrap(config);
	}

	public static  IBootstrap CreateBootstrapFromConfigFile(string configFile)
	{

        // ExeConfigurationFileMap exeConfigurationFileMap = new ExeConfigurationFileMap();
        //exeConfigurationFileMap.ExeConfigFilename = configFile;
        //System.Configuration.Configuration configuration = System.Configuration.ConfigurationManager.OpenMappedExeConfiguration(exeConfigurationFileMap, ConfigurationUserLevel.None);
       // IConfigurationSection section = CustomProg.Configuration.GetSection("superSocket") ;

		//if (section == null)
		//{
		//	section = configuration.GetSection("socketServer");
		//}

		SocketBase.Config.ConfigurationSource cs = new ConfigurationSource(true);
		// (section as SocketBase.Config.IConfigurationSource);

		

        return CreateBootstrap(cs);
	}
}
