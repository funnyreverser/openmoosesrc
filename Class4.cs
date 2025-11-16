using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Common;

[DefaultMember("Item")]
internal class Class4 : UnmanagedDisposable
{
	[CompilerGenerated]
	private readonly nint intptr_0;

	[SpecialName]
	[CompilerGenerated]
	public nint method_1()
	{
		return intptr_0;
	}

	public Class4(byte byte_0)
	{
		intptr_0 = Marshal.AllocHGlobal(9);
		method_3(1);
		Marshal.WriteIntPtr(method_1(), 4, IntPtr.Add(method_1(), 8));
		Marshal.WriteByte(IntPtr.Add(method_1(), 8), byte_0);
	}

	public Class4(byte[] byte_0)
	{
		intptr_0 = Marshal.AllocHGlobal(byte_0.Length + 8);
		method_3(byte_0.Length);
		Marshal.WriteIntPtr(method_1(), 4, IntPtr.Add(method_1(), 8));
		Marshal.Copy(byte_0, 0, IntPtr.Add(method_1(), 8), byte_0.Length);
	}

	[SpecialName]
	public int method_2()
	{
		return Marshal.ReadInt32(method_1());
	}

	[SpecialName]
	private void method_3(int int_0)
	{
		Marshal.WriteInt32(method_1(), int_0);
	}

	[SpecialName]
	public byte method_4(int int_0)
	{
		if (int_0 >= method_2() || int_0 < 0)
		{
			throw new IndexOutOfRangeException("Index is greater than array bound");
		}
		return Marshal.ReadByte(IntPtr.Add(method_1(), int_0 + 8));
	}

	public byte[] method_5()
	{
		byte[] array = new byte[method_2()];
		Marshal.Copy(IntPtr.Add(method_1(), 8), array, 0, array.Length);
		return array;
	}

	public static explicit operator nint(Class4 class4_0)
	{
		return class4_0.method_1();
	}

	protected override void DisposeUnmanaged()
	{
		Marshal.FreeHGlobal(method_1());
	}
}
