using System;
using System.IO;
using System.Reflection;

namespace SuperSocket.SocketEngine;

internal class AssemblyImport : MarshalByRefObject
{
	private string m_ImportRoot;

	public AssemblyImport(string importRoot)
	{
		m_ImportRoot = importRoot;
		AppDomain.CurrentDomain.AssemblyResolve += CurrentDomain_AssemblyResolve;
	}

	private Assembly CurrentDomain_AssemblyResolve(object sender, ResolveEventArgs args)
	{
		AssemblyName assemblyName = new AssemblyName(args.Name);
		string text = Path.Combine(m_ImportRoot, assemblyName.Name + ".dll");
		if (!File.Exists(text))
		{
			return null;
		}
		return Assembly.LoadFrom(text);
	}
}
