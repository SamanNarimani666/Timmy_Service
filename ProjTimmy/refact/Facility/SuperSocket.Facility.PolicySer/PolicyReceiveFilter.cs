using System;
using SuperSocket.Facility.Protocol;
using SuperSocket.SocketBase.Protocol;

namespace SuperSocket.Facility.PolicyServer;

internal class PolicyReceiveFilter : FixedSizeReceiveFilter<BinaryRequestInfo>
{
	private const string m_DefaultRequestInfoKey = "REQU";

	public PolicyReceiveFilter(int size)
		: base(size)
	{
	}

	protected override BinaryRequestInfo ProcessMatchedRequest(byte[] buffer, int offset, int length, bool toBeCopied)
	{
		byte[] array = new byte[base.Size];
		Buffer.BlockCopy(buffer, offset, array, 0, array.Length);
		return new BinaryRequestInfo("REQU", array);
	}
}
