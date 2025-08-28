using System;

namespace SuperSocket.Facility.PolicyServer;

public class FlashPolicyServer : PolicyServer
{
	protected override byte[] SetupPolicyResponse(byte[] policyFileData)
	{
		byte[] array = new byte[policyFileData.Length + 1];
		Array.Copy(policyFileData, 0, array, 0, policyFileData.Length);
		array[policyFileData.Length] = 0;
		return array;
	}
}
