using System.Runtime.CompilerServices;

namespace SAE.J2534;

public class PeriodicMessage : Message
{
	[CompilerGenerated]
	private int int_1;

	[CompilerGenerated]
	private readonly int int_2;

	public int MessageID
	{
		[CompilerGenerated]
		get
		{
			return int_1;
		}
		[CompilerGenerated]
		set
		{
			int_1 = value;
		}
	}

	public int Interval
	{
		[CompilerGenerated]
		get
		{
			return int_2;
		}
	}

	public PeriodicMessage(int Interval, byte[] Data)
		: base(Data)
	{
		int_2 = Interval;
	}

	public PeriodicMessage(int Interval, byte[] Data, TxFlag TxFlags)
		: base(Data, TxFlags)
	{
		int_2 = Interval;
	}
}
