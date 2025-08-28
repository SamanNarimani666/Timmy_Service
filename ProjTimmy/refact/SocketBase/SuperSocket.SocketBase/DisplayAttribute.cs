using System;

namespace SuperSocket.SocketBase;

public class DisplayAttribute : Attribute
{
	public string Name { get; set; }

	public string ShortName { get; set; }

	public string Format { get; set; }

	public int Order { get; set; }

	public bool OutputInPerfLog { get; set; }

	public DisplayAttribute()
	{
	}

	public DisplayAttribute(string name)
	{
		Name = name;
		OutputInPerfLog = true;
	}
}
