namespace SuperWebSocket;

public interface IBinaryDataConverter
{
	string ToString(byte[] data, int offset, int length);
}
