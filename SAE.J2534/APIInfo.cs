using System.Runtime.CompilerServices;

namespace SAE.J2534;

public class APIInfo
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

	public string Filename
	{
		[CompilerGenerated]
		get
		{
			return string_1;
		}
	}

	public string Details
	{
		[CompilerGenerated]
		get
		{
			return string_2;
		}
	}

	public APIInfo(string Name, string Filename, string Details)
	{
		string_0 = Name;
		string_1 = Filename;
		string_2 = Details;
	}
}
