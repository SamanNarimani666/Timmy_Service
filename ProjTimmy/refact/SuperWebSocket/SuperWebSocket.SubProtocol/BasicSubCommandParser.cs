using SuperSocket.SocketBase.Protocol;

namespace SuperWebSocket.SubProtocol;

public class BasicSubCommandParser : IRequestInfoParser<SubRequestInfo>
{
	public SubRequestInfo ParseRequestInfo(string source)
	{
		string text = source.Trim();
		int num = text.IndexOf(' ');
		string text2;
		string data;
		if (num > 0)
		{
			text2 = text.Substring(0, num);
			data = text.Substring(num + 1);
		}
		else
		{
			text2 = text;
			data = string.Empty;
		}
		num = text2.IndexOf('-');
		string token = string.Empty;
		if (num > 0)
		{
			token = text2.Substring(num + 1);
			text2 = text2.Substring(0, num);
		}
		return new SubRequestInfo(text2, token, data);
	}
}
