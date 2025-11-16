using System.Runtime.InteropServices;

namespace SAE.J2534;

[StructLayout(LayoutKind.Explicit)]
public struct SParam
{
	[FieldOffset(0)]
	[MarshalAs(UnmanagedType.U4)]
	public DeviceInfo Parameter;

	[FieldOffset(4)]
	[MarshalAs(UnmanagedType.U4)]
	public int Value;

	[FieldOffset(8)]
	[MarshalAs(UnmanagedType.U4)]
	public int Supported;

	public int Length => 12;

	public SParam(DeviceInfo Parameter, int Value, int Supported)
	{
		this.Parameter = Parameter;
		this.Value = Value;
		this.Supported = Supported;
	}
}
