using Common;

namespace SAE.J2534;

public static class BaudExtensions
{
	public static string GetDescription(this Baud baud)
	{
		return EnumHelper.GetMemberDescription(baud);
	}
}
