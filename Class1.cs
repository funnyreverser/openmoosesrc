using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Common;

internal class Class1 : UnmanagedDisposable
{
	[CompilerGenerated]
	private readonly nint intptr_0;

	[SpecialName]
	[CompilerGenerated]
	public nint method_1()
	{
		return intptr_0;
	}

	public Class1()
	{
		intptr_0 = Marshal.AllocHGlobal(4);
	}

	public Class1(int int_0)
		: this()
	{
		Marshal.WriteInt32(method_1(), int_0);
	}

	[SpecialName]
	public int method_2()
	{
		return Marshal.ReadInt32(method_1());
	}

	[SpecialName]
	public void method_3(int int_0)
	{
		Marshal.WriteInt32(method_1(), int_0);
	}

	public static explicit operator nint(Class1 class1_0)
	{
		return class1_0.method_1();
	}

	protected override void DisposeUnmanaged()
	{
		Marshal.FreeHGlobal(method_1());
	}
}
