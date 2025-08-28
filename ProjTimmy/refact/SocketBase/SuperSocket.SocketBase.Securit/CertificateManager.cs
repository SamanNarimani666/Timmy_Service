using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using SuperSocket.SocketBase.Config;

namespace SuperSocket.SocketBase.Security;

internal static class CertificateManager
{
	internal static X509Certificate Initialize(ICertificateConfig cerConfig)
	{
		if (!string.IsNullOrEmpty(cerConfig.FilePath))
		{
			string fileName = ((!Path.IsPathRooted(cerConfig.FilePath)) ? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, cerConfig.FilePath) : cerConfig.FilePath);
			return new X509Certificate2(fileName, cerConfig.Password);
		}
		string text = cerConfig.StoreName;
		if (string.IsNullOrEmpty(text))
		{
			text = "Root";
		}
		X509Store x509Store = new X509Store(text);
		x509Store.Open(OpenFlags.ReadOnly);
		X509Certificate2 result = (from c in x509Store.Certificates.OfType<X509Certificate2>()
			where c.Thumbprint.Equals(cerConfig.Thumbprint, StringComparison.OrdinalIgnoreCase)
			select c).FirstOrDefault();
		x509Store.Close();
		return result;
	}
}
