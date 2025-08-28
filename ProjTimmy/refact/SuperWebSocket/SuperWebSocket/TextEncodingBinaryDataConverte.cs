using System.Text;

namespace SuperWebSocket;

public class TextEncodingBinaryDataConverter : IBinaryDataConverter
{
	public Encoding Encoding { get; private set; }

	public TextEncodingBinaryDataConverter(Encoding encoding)
	{
		Encoding = encoding;
	}

	public string ToString(byte[] data, int offset, int length)
	{
		return Encoding.GetString(data, offset, length);
	}
}
