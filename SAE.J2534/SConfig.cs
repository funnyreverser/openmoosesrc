using System.Runtime.InteropServices;

namespace SAE.J2534;

[StructLayout(LayoutKind.Explicit)]
public struct SConfig
{
	[FieldOffset(0)]
	[MarshalAs(UnmanagedType.U4)]
	public Parameter Parameter;

	[FieldOffset(4)]
	[MarshalAs(UnmanagedType.U4)]
	public int Value;

	public SConfig(Parameter Parameter, int Value)
	{
		this.Parameter = Parameter;
		this.Value = Value;
	}
}
