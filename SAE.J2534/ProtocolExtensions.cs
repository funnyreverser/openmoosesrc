using Common;

namespace SAE.J2534;

public static class ProtocolExtensions
{
	public static string GetDescription(this Protocol protocol)
	{
		return EnumHelper.GetMemberDescription(protocol);
	}
}
