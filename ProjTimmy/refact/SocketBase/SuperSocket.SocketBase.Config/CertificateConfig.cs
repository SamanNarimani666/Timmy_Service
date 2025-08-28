using System;

namespace SuperSocket.SocketBase.Config;

[Serializable]
public class CertificateConfig : ICertificateConfig
{
	public string FilePath { get; set; }

	public string Password { get; set; }

	public string StoreName { get; set; }

	public string Thumbprint { get; set; }
}
