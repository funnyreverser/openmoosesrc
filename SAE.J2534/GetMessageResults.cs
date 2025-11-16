using System.Runtime.CompilerServices;

namespace SAE.J2534;

public class GetMessageResults
{
	[CompilerGenerated]
	private readonly ResultCode resultCode_0;

	[CompilerGenerated]
	private readonly Message[] message_0;

	public ResultCode Result
	{
		[CompilerGenerated]
		get
		{
			return resultCode_0;
		}
	}

	public Message[] Messages
	{
		[CompilerGenerated]
		get
		{
			return message_0;
		}
	}

	public GetMessageResults(Message[] Messages, ResultCode Result)
	{
		resultCode_0 = Result;
		message_0 = Messages;
	}
}
