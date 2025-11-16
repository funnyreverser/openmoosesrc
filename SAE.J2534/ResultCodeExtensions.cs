using Common;

namespace SAE.J2534;

public static class ResultCodeExtensions
{
	public static bool IsOK(this ResultCode code)
	{
		return code == ResultCode.STATUS_NOERROR;
	}

	public static bool IsNotOK(this ResultCode code)
	{
		return code != ResultCode.STATUS_NOERROR;
	}

	public static string GetDescription(this ResultCode code)
	{
		return EnumHelper.GetMemberDescription(code);
	}
}
