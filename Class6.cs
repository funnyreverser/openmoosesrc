using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Common;

[DefaultMember("Item")]
internal abstract class Class6<T> : UnmanagedDisposable
{
	private readonly int int_0;

	private readonly nint intptr_0;

	[CompilerGenerated]
	private readonly nint intptr_1;

	[SpecialName]
	[CompilerGenerated]
	public nint method_1()
	{
		return intptr_1;
	}

	private Class6(int int_1)
	{
		int_0 = Marshal.SizeOf(typeof(T));
		intptr_1 = Marshal.AllocHGlobal(int_1 * int_0 + 8);
		intptr_0 = IntPtr.Add(method_1(), 8);
		method_3(int_1);
		Marshal.WriteIntPtr(method_1(), 4, intptr_0);
	}

	public Class6(T gparam_0)
		: this(1)
	{
		method_7(0, gparam_0);
	}

	public Class6(T[] gparam_0)
		: this(gparam_0.Length)
	{
		for (int i = 0; i < gparam_0.Length; i++)
		{
			method_7(i, gparam_0[i]);
		}
	}

	[SpecialName]
	public int method_2()
	{
		return Marshal.ReadInt32(method_1());
	}

	[SpecialName]
	private void method_3(int int_1)
	{
		Marshal.WriteInt32(method_1(), int_1);
	}

	[SpecialName]
	public T method_4(int int_1)
	{
		if (int_1 >= method_2() || int_1 < 0)
		{
			throw new IndexOutOfRangeException("Index out of bounds HeapStructArrayPtr!");
		}
		return method_6(int_1);
	}

	[SpecialName]
	public void method_5(int int_1, T gparam_0)
	{
		if (int_1 >= method_2() || int_1 < 0)
		{
			throw new IndexOutOfRangeException("Index out of bounds HeapStructArrayPtr!");
		}
		method_7(int_1, gparam_0);
	}

	private T method_6(int int_1)
	{
		return Marshal.PtrToStructure<T>(IntPtr.Add(intptr_0, int_1 * int_0));
	}

	private void method_7(int int_1, T gparam_0)
	{
		Marshal.StructureToPtr(gparam_0, IntPtr.Add(intptr_0, int_1 * int_0), fDeleteOld: false);
	}

	public T[] method_8()
	{
		T[] array = new T[method_2()];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = method_6(i);
		}
		return array;
	}

	public static explicit operator nint(Class6<T> class6_0)
	{
		return class6_0.method_1();
	}

	protected override void DisposeUnmanaged()
	{
		Marshal.FreeHGlobal(method_1());
	}
}
