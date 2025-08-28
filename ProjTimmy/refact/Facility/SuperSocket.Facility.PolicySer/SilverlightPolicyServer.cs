namespace SuperSocket.Facility.PolicyServer;

public class SilverlightPolicyServer : PolicyServer
{
	protected override void ProcessRequest(PolicySession session, byte[] data)
	{
		base.ProcessRequest(session, data);
		session.Close();
	}
}
