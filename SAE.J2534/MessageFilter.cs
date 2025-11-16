using System.Linq;

namespace SAE.J2534;

public class MessageFilter
{
	public Filter FilterType;

	public byte[] Mask;

	public byte[] Pattern;

	public byte[] FlowControl;

	public TxFlag TxFlags;

	public int FilterId;

	public MessageFilter()
	{
		TxFlags = TxFlag.NONE;
	}

	public MessageFilter(UserFilterType FilterType, byte[] Match)
	{
		TxFlags = TxFlag.NONE;
		switch (FilterType)
		{
		case UserFilterType.PASS:
			Pass(Match);
			break;
		case UserFilterType.PASSALL:
			PassAll();
			break;
		case UserFilterType.BLOCK:
			Block(Match);
			break;
		case UserFilterType.STANDARDISO15765:
			StandardISO15765(Match);
			break;
		case UserFilterType.NONE:
			break;
		}
	}

	private void method_0(int int_0)
	{
		Mask = new byte[int_0];
		Pattern = new byte[int_0];
		FlowControl = new byte[int_0];
	}

	public void PassAll()
	{
		method_0(1);
		Mask[0] = 0;
		Pattern[0] = 0;
		FilterType = Filter.PASS_FILTER;
	}

	public void Pass(byte[] Match)
	{
		method_1(Match);
		FilterType = Filter.PASS_FILTER;
	}

	public void Block(byte[] Match)
	{
		method_1(Match);
		FilterType = Filter.BLOCK_FILTER;
	}

	private void method_1(byte[] byte_0)
	{
		method_0(byte_0.Length);
		Mask = Enumerable.Repeat(byte.MaxValue, byte_0.Length).ToArray();
		Pattern = byte_0;
	}

	public void StandardISO15765(byte[] SourceAddress)
	{
		if (SourceAddress.Length == 4)
		{
			method_0(4);
			Mask[0] = byte.MaxValue;
			Mask[1] = byte.MaxValue;
			Mask[2] = byte.MaxValue;
			Mask[3] = byte.MaxValue;
			Pattern = SourceAddress.ToArray();
			Pattern[3] += 8;
			FlowControl = SourceAddress;
			TxFlags = TxFlag.ISO15765_FRAME_PAD;
			FilterType = Filter.FLOW_CONTROL_FILTER;
		}
	}
}
