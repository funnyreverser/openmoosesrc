using System;
using System.Runtime.CompilerServices;

namespace SAE.J2534;

public class J2534Exception : Exception
{
	[CompilerGenerated]
	private readonly ResultCode resultCode_0;

	[CompilerGenerated]
	private readonly string string_0;

	[CompilerGenerated]
	private readonly string string_1;

	[CompilerGenerated]
	private readonly string string_2;

	public ResultCode Result
	{
		[CompilerGenerated]
		get
		{
			return resultCode_0;
		}
	}

	public string GenericDescription
	{
		[CompilerGenerated]
		get
		{
			return string_0;
		}
	}

	public string SpecificDescription
	{
		[CompilerGenerated]
		get
		{
			return string_1;
		}
	}

	public override string Message
	{
		[CompilerGenerated]
		get
		{
			return string_2;
		}
	}

	public J2534Exception(ResultCode Result, string Message = "")
	{
		resultCode_0 = Result;
		string_0 = this.Result.GetDescription();
		string_1 = Message;
		string_2 = (string.IsNullOrWhiteSpace(Message) ? GenericDescription : Message);
	}
}
