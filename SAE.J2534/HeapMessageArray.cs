using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Common;

namespace SAE.J2534;

public class HeapMessageArray : UnmanagedDisposable
{
	private int int_0;

	private int int_1;

	[CompilerGenerated]
	private readonly nint intptr_0;

	[CompilerGenerated]
	private readonly nint intptr_1;

	public nint MessagePtr
	{
		[CompilerGenerated]
		get
		{
			return intptr_0;
		}
	}

	public nint LengthPtr
	{
		[CompilerGenerated]
		get
		{
			return intptr_1;
		}
	}

	public nint Ptr => MessagePtr;

	public int Length
	{
		get
		{
			return Marshal.ReadInt32(LengthPtr);
		}
		set
		{
			if (value > int_1)
			{
				throw new IndexOutOfRangeException("Length is greater than array bound (HEAPMessageArray)");
			}
			Marshal.WriteInt32(LengthPtr, value);
		}
	}

	public Message this[int index]
	{
		get
		{
			if (index >= int_1 || index < 0)
			{
				throw new IndexOutOfRangeException("Index out of range in J2534HeapMessageArray get[]");
			}
			return method_1(index);
		}
		set
		{
			if (index >= int_1 || index < 0)
			{
				throw new IndexOutOfRangeException("Index out of range in J2534HeapMessageArray set[]");
			}
			method_2(index, value);
		}
	}

	public HeapMessageArray(Protocol ProtocolID, int Length)
	{
		if (Length < 1)
		{
			throw new ArgumentException("Length must be at least 1 (HEAPMessageArray");
		}
		int_1 = Length;
		intptr_1 = Marshal.AllocHGlobal(4152 * Length + 4);
		intptr_0 = IntPtr.Add(LengthPtr, 4);
		int_0 = (int)ProtocolID;
	}

	private Message method_1(int int_2)
	{
		nint num = IntPtr.Add(MessagePtr, int_2 * 4152);
		return new Message(method_3(num), (RxFlag)Marshal.ReadInt32(num, 4), (uint)Marshal.ReadInt32(num, 12));
	}

	private void method_2(int int_2, Message message_0)
	{
		nint num = IntPtr.Add(MessagePtr, int_2 * 4152);
		Marshal.WriteInt32(num, int_0);
		Marshal.WriteInt32(num, 8, message_0.FlagsAsInt);
		method_4(num, message_0.Data);
	}

	private byte[] method_3(nint intptr_2)
	{
		int num = Marshal.ReadInt32(intptr_2, 16);
		byte[] array = new byte[num];
		Marshal.Copy(IntPtr.Add(intptr_2, 24), array, 0, num);
		return array;
	}

	private void method_4(nint intptr_2, IEnumerable<byte> ienumerable_0)
	{
		if (ienumerable_0 is byte[])
		{
			byte[] array = (byte[])ienumerable_0;
			Marshal.WriteInt32(intptr_2, 16, array.Length);
			Marshal.Copy(array, 0, IntPtr.Add(intptr_2, 24), array.Length);
		}
		else if (ienumerable_0 is ArraySegment<byte> arraySegment)
		{
			Marshal.WriteInt32(intptr_2, 16, arraySegment.Count);
			Marshal.Copy(arraySegment.Array, arraySegment.Offset, IntPtr.Add(intptr_2, 24), arraySegment.Count);
		}
		else if (ienumerable_0 is IList<byte>)
		{
			IList<byte> list = (IList<byte>)ienumerable_0;
			int count = list.Count;
			nint ptr = IntPtr.Add(intptr_2, 24);
			Marshal.WriteInt32(intptr_2, 16, count);
			for (int i = 0; i < count; i++)
			{
				Marshal.WriteByte(ptr, i, list[i]);
			}
		}
		else
		{
			if (ienumerable_0 == null)
			{
				return;
			}
			nint ptr2 = IntPtr.Add(intptr_2, 24);
			int num = 0;
			foreach (byte item in ienumerable_0)
			{
				Marshal.WriteByte(ptr2, num, item);
				num++;
			}
			Marshal.WriteInt32(intptr_2, 16, num);
		}
	}

	public void FromMessage(Message Message)
	{
		Length = 1;
		method_2(0, Message);
	}

	public Message ToMessage()
	{
		return method_1(0);
	}

	public Message[] ToMessageArray()
	{
		int length = Length;
		Message[] array = new Message[length];
		for (int i = 0; i < length; i++)
		{
			array[i] = method_1(i);
		}
		return array;
	}

	public void FromMessageArray(Message[] Messages)
	{
		Length = Messages.Length;
		for (int i = 0; i < Messages.Length; i++)
		{
			method_2(i, Messages[i]);
		}
	}

	public void FromDataBytes(IEnumerable<byte> Data, TxFlag TxFlags = TxFlag.NONE)
	{
		Length = 1;
		Marshal.WriteInt32(MessagePtr, int_0);
		Marshal.WriteInt32(MessagePtr, 8, (int)TxFlags);
		method_4(MessagePtr, Data);
	}

	public void FromDataBytesArray(IEnumerable<byte>[] Data, TxFlag TxFlags = TxFlag.NONE)
	{
		Length = Data.Length;
		for (int i = 0; i < Data.Length; i++)
		{
			nint num = IntPtr.Add(MessagePtr, i * 4152);
			Marshal.WriteInt32(num, int_0);
			Marshal.WriteInt32(num, 8, (int)TxFlags);
			method_4(num, Data[i]);
		}
	}

	public static explicit operator nint(HeapMessageArray HeapMessageArray)
	{
		return HeapMessageArray.Ptr;
	}

	protected override void DisposeUnmanaged()
	{
		Marshal.FreeHGlobal(LengthPtr);
	}
}
