using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Common;
using SAE.J2534;

internal class Class3 : UnmanagedDisposable
{
	[CompilerGenerated]
	private readonly nint intptr_0 = Marshal.AllocHGlobal(4152);

	[SpecialName]
	[CompilerGenerated]
	public nint method_1()
	{
		return intptr_0;
	}

	public Class3(Protocol protocol_0)
	{
		method_4(protocol_0);
	}

	public Class3(Protocol protocol_0, Message message_0)
		: this(protocol_0, message_0.TxFlags, message_0.Data)
	{
	}

	public Class3(Protocol protocol_0, TxFlag txFlag_0, IEnumerable<byte> ienumerable_0)
		: this(protocol_0)
	{
		method_8(txFlag_0);
		method_16(ienumerable_0);
	}

	public Message method_2()
	{
		return new Message((byte[])method_15(), method_5(), method_9());
	}

	[SpecialName]
	public Protocol method_3()
	{
		return (Protocol)Marshal.ReadInt32(method_1());
	}

	[SpecialName]
	public void method_4(Protocol protocol_0)
	{
		Marshal.WriteInt32(method_1(), (int)protocol_0);
	}

	[SpecialName]
	public RxFlag method_5()
	{
		return (RxFlag)Marshal.ReadInt32(method_1(), 4);
	}

	[SpecialName]
	public void method_6(RxFlag rxFlag_0)
	{
		Marshal.WriteInt32(method_1(), 4, (int)rxFlag_0);
	}

	[SpecialName]
	public TxFlag method_7()
	{
		return (TxFlag)Marshal.ReadInt32(method_1(), 8);
	}

	[SpecialName]
	public void method_8(TxFlag txFlag_0)
	{
		Marshal.WriteInt32(method_1(), 8, (int)txFlag_0);
	}

	[SpecialName]
	public uint method_9()
	{
		return (uint)Marshal.ReadInt32(method_1(), 12);
	}

	[SpecialName]
	public void method_10(uint uint_0)
	{
		Marshal.WriteInt32(method_1(), 12, (int)uint_0);
	}

	[SpecialName]
	public uint method_11()
	{
		return (uint)Marshal.ReadInt32(method_1(), 20);
	}

	[SpecialName]
	public void method_12(uint uint_0)
	{
		Marshal.WriteInt32(method_1(), 20, (int)uint_0);
	}

	[SpecialName]
	public int method_13()
	{
		return Marshal.ReadInt32(method_1(), 16);
	}

	[SpecialName]
	private void method_14(int int_0)
	{
		if (int_0 > 4152)
		{
			throw new ArgumentException("Message Data.Length is greater than fixed maximum");
		}
		Marshal.WriteInt32(method_1(), 16, int_0);
	}

	[SpecialName]
	public IEnumerable<byte> method_15()
	{
		byte[] array = new byte[Marshal.ReadInt32(method_1(), 16)];
		Marshal.Copy(IntPtr.Add(method_1(), 24), array, 0, array.Length);
		return array;
	}

	[SpecialName]
	public void method_16(IEnumerable<byte> ienumerable_0)
	{
		nint num = IntPtr.Add(method_1(), 24);
		if (ienumerable_0 is byte[])
		{
			byte[] array = (byte[])ienumerable_0;
			method_14(array.Length);
			Marshal.Copy(array, 0, num, array.Length);
		}
		else if (ienumerable_0 is IList<byte>)
		{
			IList<byte> list = (IList<byte>)ienumerable_0;
			int count = list.Count;
			method_14(count);
			for (int i = 0; i < count; i++)
			{
				Marshal.WriteByte(num, i, list[i]);
			}
		}
		else
		{
			if (ienumerable_0 == null)
			{
				return;
			}
			int num2 = 0;
			foreach (byte item in ienumerable_0)
			{
				Marshal.WriteByte(num, num2, item);
				num2++;
			}
			method_14(num2);
		}
	}

	public static explicit operator nint(Class3 class3_0)
	{
		return class3_0.method_1();
	}

	protected override void DisposeUnmanaged()
	{
		Marshal.FreeHGlobal(method_1());
	}
}
