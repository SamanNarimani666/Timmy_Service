using System.Configuration;
using SuperSocket.SocketBase.Config;

namespace SuperSocket.SocketEngine.Configuration;

public class CertificateConfig : ConfigurationElement, ICertificateConfig
{
	[ConfigurationProperty("filePath", IsRequired = false)]
	public string FilePath => base["filePath"] as string;

	[ConfigurationProperty("password", IsRequired = false)]
	public string Password => base["password"] as string;

	[ConfigurationProperty("storeName", IsRequired = false)]
	public string StoreName => base["storeName"] as string;

	[ConfigurationProperty("thumbprint", IsRequired = false)]
	public string Thumbprint => base["thumbprint"] as string;
}
