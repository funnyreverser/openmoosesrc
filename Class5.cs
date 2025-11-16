using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Common;

internal class Class5 : UnmanagedDisposable
{
	[CompilerGenerated]
	private readonly nint intptr_0;

	[SpecialName]
	[CompilerGenerated]
	public nint method_1()
	{
		return intptr_0;
	}

	public Class5(string string_0)
	{
		intptr_0 = Marshal.StringToHGlobalAnsi(string_0);
	}

	public Class5(int int_0)
	{
		intptr_0 = Marshal.AllocHGlobal(int_0);
	}

	public override string ToString()
	{
		return Marshal.PtrToStringAnsi(method_1());
	}

	public static explicit operator nint(Class5 class5_0)
	{
		return class5_0.method_1();
	}

	protected override void DisposeUnmanaged()
	{
		Marshal.FreeHGlobal(method_1());
	}
}
