namespace SuperWebSocket.Protocol;

internal class Rfc6455Processor : DraftHybi10Processor
{
	protected override string OriginKey => "Origin";

	public Rfc6455Processor()
		: base(13, new CloseStatusCodeRfc6455())
	{
	}

	public override bool IsValidCloseCode(int code)
	{
		ICloseStatusCode closeStatusClode = base.CloseStatusClode;
		if (code >= 0 && code <= 999)
		{
			return false;
		}
		if (code >= 1000 && code <= 2999)
		{
			if (code == closeStatusClode.NormalClosure || code == closeStatusClode.GoingAway || code == closeStatusClode.ProtocolError || code == closeStatusClode.NotAcceptableData || code == closeStatusClode.TooLargeFrame || code == closeStatusClode.InvalidUTF8 || code == closeStatusClode.ViolatePolicy || code == closeStatusClode.ExtensionNotMatch || code == closeStatusClode.UnexpectedCondition)
			{
				return true;
			}
			return false;
		}
		if (code >= 3000 && code <= 4999)
		{
			return true;
		}
		return false;
	}
}
