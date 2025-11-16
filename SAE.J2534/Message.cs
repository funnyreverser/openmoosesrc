using System.Runtime.CompilerServices;

namespace SAE.J2534;

public class Message
{
	[CompilerGenerated]
	private readonly int int_0;

	[CompilerGenerated]
	private readonly uint uint_0;

	[CompilerGenerated]
	private readonly byte[] byte_0;

	public int FlagsAsInt
	{
		[CompilerGenerated]
		get
		{
			return int_0;
		}
	}

	public uint Timestamp
	{
		[CompilerGenerated]
		get
		{
			return uint_0;
		}
	}

	public byte[] Data
	{
		[CompilerGenerated]
		get
		{
			return byte_0;
		}
	}

	public RxFlag RxStatus => (RxFlag)FlagsAsInt;

	public TxFlag TxFlags => (TxFlag)FlagsAsInt;

	public Message()
	{
	}

	public Message(byte[] Data, TxFlag TxFlags = TxFlag.NONE)
	{
		int_0 = (int)TxFlags;
		byte_0 = Data;
	}

	public Message(byte[] Data, RxFlag RxFlags, uint Timestamp)
	{
		byte_0 = Data;
		int_0 = (int)RxFlags;
		uint_0 = Timestamp;
	}
}
