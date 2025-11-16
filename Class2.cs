using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Common;

internal class Class2 : UnmanagedDisposable
{
	[CompilerGenerated]
	private readonly nint intptr_0;

	[SpecialName]
	[CompilerGenerated]
	public nint method_1()
	{
		return intptr_0;
	}

	public Class2()
	{
		intptr_0 = Marshal.AllocHGlobal(4);
	}

	public static explicit operator nint(Class2 class2_0)
	{
		return Marshal.ReadIntPtr(class2_0.method_1());
	}

	protected override void DisposeUnmanaged()
	{
		Marshal.FreeHGlobal(method_1());
	}
}
