using System.Net;
using System.Text;

namespace SuperSocket.SocketBase.Protocol;

public class TerminatorReceiveFilterFactory : IReceiveFilterFactory<StringRequestInfo>, IReceiveFilterFactory
{
	private readonly Encoding m_Encoding;

	private readonly byte[] m_Terminator;

	private readonly IRequestInfoParser<StringRequestInfo> m_RequestInfoParser;

	public TerminatorReceiveFilterFactory(string terminator)
		: this(terminator, Encoding.ASCII, BasicRequestInfoParser.DefaultInstance)
	{
	}

	public TerminatorReceiveFilterFactory(string terminator, Encoding encoding)
		: this(terminator, encoding, BasicRequestInfoParser.DefaultInstance)
	{
	}

	public TerminatorReceiveFilterFactory(string terminator, Encoding encoding, IRequestInfoParser<StringRequestInfo> requestInfoParser)
	{
		m_Encoding = encoding;
		m_Terminator = encoding.GetBytes(terminator);
		m_RequestInfoParser = requestInfoParser;
	}

	public virtual IReceiveFilter<StringRequestInfo> CreateFilter(IAppServer appServer, IAppSession appSession, IPEndPoint remoteEndPoint)
	{
		return new TerminatorReceiveFilter(m_Terminator, m_Encoding, m_RequestInfoParser);
	}
}
