namespace SuperSocket.SocketBase.Config;

public interface ICertificateConfig
{
	string FilePath { get; }

	string Password { get; }

	string StoreName { get; }

	string Thumbprint { get; }
}
