using System.Runtime.CompilerServices;
using System.Text;
using SAE.J2534;

internal class Class9
{
	[CompilerGenerated]
	private Enum1 enum1_0;

	[CompilerGenerated]
	private DrewTech_API drewTech_API_0;

	public Class9()
	{
		method_1((Enum1)0);
		method_3(DrewTech_API.NONE);
	}

	[SpecialName]
	[CompilerGenerated]
	public Enum1 method_0()
	{
		return enum1_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1(Enum1 enum1_1)
	{
		enum1_0 = enum1_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public DrewTech_API method_2()
	{
		return drewTech_API_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_3(DrewTech_API drewTech_API_1)
	{
		drewTech_API_0 = drewTech_API_1;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (method_2() != DrewTech_API.NONE)
		{
			stringBuilder.Append("DREWTECH ");
		}
		else if (method_0() != 0)
		{
			stringBuilder.Append("SAE ");
		}
		else
		{
			stringBuilder.Append("NO J2534 API DETECTED");
		}
		switch (method_0())
		{
		default:
			stringBuilder.Append("UNKNOWN API");
			break;
		case (Enum1)1048575:
			stringBuilder.Append("J2534 v5.00");
			break;
		case (Enum1)16383:
			stringBuilder.Append("J2534 v4.04");
			break;
		case (Enum1)4095:
			stringBuilder.Append("J2534 v2.02");
			break;
		}
		return stringBuilder.ToString();
	}
}
