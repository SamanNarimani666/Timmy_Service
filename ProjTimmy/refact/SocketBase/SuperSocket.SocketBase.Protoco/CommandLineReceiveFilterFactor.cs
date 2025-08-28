using System.Text;

namespace SuperSocket.SocketBase.Protocol;

public class CommandLineReceiveFilterFactory : TerminatorReceiveFilterFactory
{
	public CommandLineReceiveFilterFactory()
		: this(Encoding.ASCII)
	{
	}

	public CommandLineReceiveFilterFactory(Encoding encoding)
		: this(encoding, new BasicRequestInfoParser())
	{
	}

	public CommandLineReceiveFilterFactory(Encoding encoding, IRequestInfoParser<StringRequestInfo> requestInfoParser)
		: base("\r\n", encoding, requestInfoParser)
	{
	}
}
