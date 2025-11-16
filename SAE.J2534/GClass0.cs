using System.Runtime.CompilerServices;

namespace SAE.J2534;

public class GClass0
{
	[CompilerGenerated]
	private readonly string string_0;

	[CompilerGenerated]
	private readonly string string_1;

	[CompilerGenerated]
	private readonly string string_2;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return string_0;
		}
	}

	public string Version
	{
		[CompilerGenerated]
		get
		{
			return string_1;
		}
	}

	public string Address
	{
		[CompilerGenerated]
		get
		{
			return string_2;
		}
	}

	public GClass0(string Name, string Version, string Address)
	{
		string_0 = Name;
		string_1 = Version;
		string_2 = Address;
	}
}
