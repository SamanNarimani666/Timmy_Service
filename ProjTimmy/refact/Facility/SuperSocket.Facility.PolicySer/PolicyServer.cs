using System;
using System.IO;
using System.Net;
using System.Text;
using SuperSocket.Common;
using SuperSocket.SocketBase;
using SuperSocket.SocketBase.Config;
using SuperSocket.SocketBase.Protocol;

namespace SuperSocket.Facility.PolicyServer;

public abstract class PolicyServer : AppServer<PolicySession, BinaryRequestInfo>
{
	private string m_PolicyFile;

	private string m_PolicyRequest = "<policy-file-request/>";

	private int m_ExpectedReceivedLength;

	protected byte[] PolicyResponse { get; private set; }

	public PolicyServer()
	{
	}

	protected override bool Setup(IRootConfig rootConfig, IServerConfig config)
	{
		string value = config.Options.GetValue("policyRequest");
		if (!string.IsNullOrEmpty(value))
		{
			m_PolicyRequest = value;
		}
		m_ExpectedReceivedLength = Encoding.UTF8.GetByteCount(m_PolicyRequest);
		ReceiveFilterFactory = new PolicyReceiveFilterFactory(m_ExpectedReceivedLength);
		m_PolicyFile = config.Options.GetValue("policyFile");
		if (string.IsNullOrEmpty(m_PolicyFile))
		{
			if (base.Logger.IsErrorEnabled)
			{
				base.Logger.Error("Configuration option policyFile is required!");
			}
			return false;
		}
		if (!Path.IsPathRooted(m_PolicyFile))
		{
			m_PolicyFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, m_PolicyFile);
		}
		if (!File.Exists(m_PolicyFile))
		{
			if (base.Logger.IsErrorEnabled)
			{
				base.Logger.Error("The specified policyFile doesn't exist! " + m_PolicyFile);
			}
			return false;
		}
		PolicyResponse = SetupPolicyResponse(File.ReadAllBytes(m_PolicyFile));
		NewRequestReceived += PolicyServer_NewRequestReceived;
		return true;
	}

	protected virtual byte[] SetupPolicyResponse(byte[] policyFileData)
	{
		return policyFileData;
	}

	protected virtual byte[] GetPolicyFileResponse(IPEndPoint clientEndPoint)
	{
		return PolicyResponse;
	}

	private void PolicyServer_NewRequestReceived(PolicySession session, BinaryRequestInfo requestInfo)
	{
		ProcessRequest(session, requestInfo.Body);
	}

	protected virtual void ProcessRequest(PolicySession session, byte[] data)
	{
		string @string = Encoding.UTF8.GetString(data);
		if (string.Compare(@string, m_PolicyRequest, StringComparison.InvariantCultureIgnoreCase) != 0)
		{
			session.Close();
			return;
		}
		byte[] policyFileResponse = GetPolicyFileResponse(session.RemoteEndPoint);
		session.Send(policyFileResponse, 0, policyFileResponse.Length);
	}
}
