using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Common;

namespace SAE.J2534;

public class Channel : ManagedDisposable
{
	[CompilerGenerated]
	private readonly object object_0;

	private int int_0;

	[CompilerGenerated]
	private readonly HeapMessageArray heapMessageArray_0;

	[CompilerGenerated]
	private readonly List<PeriodicMessage> list_0 = new List<PeriodicMessage>();

	[CompilerGenerated]
	private readonly List<MessageFilter> list_1 = new List<MessageFilter>();

	[CompilerGenerated]
	private readonly API api_0;

	[CompilerGenerated]
	private readonly Device device_0;

	[CompilerGenerated]
	private readonly Protocol protocol_0;

	[CompilerGenerated]
	private readonly ConnectFlag connectFlag_0;

	[CompilerGenerated]
	private int int_1;

	[CompilerGenerated]
	private int int_2;

	[CompilerGenerated]
	private TxFlag txFlag_0;

	public Protocol ProtocolID
	{
		[CompilerGenerated]
		get
		{
			return protocol_0;
		}
	}

	public ConnectFlag ConnectFlags
	{
		[CompilerGenerated]
		get
		{
			return connectFlag_0;
		}
	}

	public IList<PeriodicMessage> PeriodicMsgList => method_3().AsReadOnly();

	public IList<MessageFilter> FilterList => method_4().AsReadOnly();

	public int DefaultTxTimeout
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

	public int DefaultRxTimeout
	{
		[CompilerGenerated]
		get
		{
			return int_2;
		}
		[CompilerGenerated]
		set
		{
			int_2 = value;
		}
	}

	public TxFlag DefaultTxFlag
	{
		[CompilerGenerated]
		get
		{
			return txFlag_0;
		}
		[CompilerGenerated]
		set
		{
			txFlag_0 = value;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	private object method_1()
	{
		return object_0;
	}

	[SpecialName]
	[CompilerGenerated]
	private HeapMessageArray method_2()
	{
		return heapMessageArray_0;
	}

	[SpecialName]
	[CompilerGenerated]
	private List<PeriodicMessage> method_3()
	{
		return list_0;
	}

	[SpecialName]
	[CompilerGenerated]
	private List<MessageFilter> method_4()
	{
		return list_1;
	}

	[SpecialName]
	[CompilerGenerated]
	internal API method_5()
	{
		return api_0;
	}

	[SpecialName]
	[CompilerGenerated]
	internal Device method_6()
	{
		return device_0;
	}

	internal Channel(Device Device, Protocol ProtocolID, Baud Baud, ConnectFlag ConnectFlags, int ChannelID, object Sync)
	{
		object_0 = Sync;
		int_0 = ChannelID;
		heapMessageArray_0 = new HeapMessageArray(ProtocolID, 256);
		api_0 = Device.method_1();
		device_0 = Device;
		protocol_0 = ProtocolID;
		connectFlag_0 = ConnectFlags;
		DefaultTxTimeout = 100;
		DefaultRxTimeout = 300;
		DefaultTxFlag = TxFlag.NONE;
	}

	public GetMessageResults GetMessage()
	{
		return GetMessages(1, DefaultRxTimeout);
	}

	public GetMessageResults GetMessages(int NumMsgs)
	{
		return GetMessages(NumMsgs, DefaultRxTimeout);
	}

	public GetMessageResults GetMessages(int NumMsgs, int Timeout)
	{
		lock (method_1())
		{
			method_2().Length = NumMsgs;
			ResultCode resultCode = method_5().delegate2_0(int_0, (nint)method_2(), method_2().LengthPtr, Timeout);
			if (resultCode != ResultCode.TIMEOUT && resultCode != ResultCode.BUFFER_EMPTY)
			{
				method_5().method_2(resultCode);
			}
			return new GetMessageResults(method_2().ToMessageArray(), resultCode);
		}
	}

	public void SendMessage(IEnumerable<byte> Message)
	{
		lock (method_1())
		{
			method_2().FromDataBytes(Message, DefaultTxFlag);
			SendMessages(method_2());
		}
	}

	public void SendMessages(IEnumerable<byte>[] Messages)
	{
		lock (method_1())
		{
			method_2().FromDataBytesArray(Messages, DefaultTxFlag);
			SendMessages(method_2());
		}
	}

	public void SendMessage(Message Message)
	{
		lock (method_1())
		{
			method_2().FromMessage(Message);
			SendMessages(method_2());
		}
	}

	public void SendMessages(Message[] Messages)
	{
		lock (method_1())
		{
			method_2().FromMessageArray(Messages);
			SendMessages(method_2());
		}
	}

	public void SendMessages(HeapMessageArray hJ2534MessageArray_Local)
	{
		lock (method_1())
		{
			method_5().method_2(method_5().delegate3_0(int_0, (nint)method_2(), hJ2534MessageArray_Local.LengthPtr, DefaultTxTimeout));
		}
	}

	public int StartPeriodicMessage(PeriodicMessage PeriodicMessage)
	{
		return StartPeriodicMessage(PeriodicMessage, ProtocolID);
	}

	public int StartPeriodicMessage(PeriodicMessage PeriodicMessage, Protocol PeriodicMessageProtocolID)
	{
		using Class1 @class = new Class1();
		using Class3 class2 = new Class3(PeriodicMessageProtocolID, PeriodicMessage);
		lock (method_1())
		{
			method_5().method_2(method_5().delegate4_0(int_0, (nint)class2, (nint)@class, PeriodicMessage.Interval));
			PeriodicMessage.MessageID = @class.method_2();
			method_3().Add(PeriodicMessage);
		}
		return PeriodicMessage.MessageID;
	}

	public void StopPeriodicMsg(int MessageId)
	{
		lock (method_1())
		{
			method_5().method_2(method_5().delegate5_0(int_0, MessageId));
			method_3().RemoveAll((PeriodicMessage m) => m.MessageID == MessageId);
		}
	}

	public int StartMsgFilter(MessageFilter Filter)
	{
		return StartMsgFilter(Filter, ProtocolID);
	}

	public int StartMsgFilter(MessageFilter Filter, Protocol FilterProtocolID)
	{
		using Class1 @class = new Class1();
		using Class3 class2 = new Class3(FilterProtocolID, Filter.TxFlags, Filter.Mask);
		using Class3 class3 = new Class3(FilterProtocolID, Filter.TxFlags, Filter.Pattern);
		using Class3 class4 = new Class3(FilterProtocolID, Filter.TxFlags, Filter.FlowControl);
		lock (method_1())
		{
			method_5().method_2(method_5().delegate6_0(int_0, (int)Filter.FilterType, (nint)class2, (nint)class3, (Filter.FilterType == SAE.J2534.Filter.FLOW_CONTROL_FILTER) ? ((nint)class4) : IntPtr.Zero, (nint)@class));
			Filter.FilterId = @class.method_2();
			method_4().Add(Filter);
		}
		return Filter.FilterId;
	}

	public void StopMsgFilter(int FilterId)
	{
		lock (method_1())
		{
			method_5().method_2(method_5().delegate7_0(int_0, FilterId));
			method_4().RemoveAll((MessageFilter f) => f.FilterId == FilterId);
		}
	}

	public void StopAllMsgFilters()
	{
		lock (method_1())
		{
			foreach (int item in (from f in method_4()
				select f.FilterId).ToList())
			{
				StopMsgFilter(item);
			}
		}
	}

	public int GetConfig(Parameter Parameter)
	{
		using Class7 @class = new Class7(new SConfig(Parameter, 0));
		lock (method_1())
		{
			method_5().method_2(method_5().delegate11_0(int_0, 1, (nint)@class, IntPtr.Zero));
		}
		return @class.method_4(0).Value;
	}

	public void SetConfig(Parameter Parameter, int Value)
	{
		using Class7 @class = new Class7(new SConfig(Parameter, Value));
		lock (method_1())
		{
			method_5().method_2(method_5().delegate11_0(int_0, 2, (nint)@class, IntPtr.Zero));
		}
	}

	public SConfig[] GetConfig(SConfig[] SConfig)
	{
		using Class7 @class = new Class7(SConfig);
		lock (method_1())
		{
			method_5().method_2(method_5().delegate11_0(int_0, 1, (nint)@class, IntPtr.Zero));
		}
		return @class.method_8();
	}

	public void SetConfig(SConfig[] SConfig)
	{
		using Class7 @class = new Class7(SConfig);
		lock (method_1())
		{
			method_5().method_2(method_5().delegate11_0(int_0, 2, (nint)@class, IntPtr.Zero));
		}
	}

	public void ClearTxBuffer()
	{
		lock (method_1())
		{
			method_5().method_2(method_5().delegate11_0(int_0, 7, IntPtr.Zero, IntPtr.Zero));
		}
	}

	public void ClearRxBuffer()
	{
		lock (method_1())
		{
			method_5().method_2(method_5().delegate11_0(int_0, 8, IntPtr.Zero, IntPtr.Zero));
		}
	}

	public void ClearPeriodicMsgs()
	{
		lock (method_1())
		{
			method_5().method_2(method_5().delegate11_0(int_0, 9, IntPtr.Zero, IntPtr.Zero));
		}
	}

	public void ClearMsgFilters()
	{
		lock (method_1())
		{
			method_5().method_2(method_5().delegate11_0(int_0, 10, IntPtr.Zero, IntPtr.Zero));
			method_4().Clear();
		}
	}

	public void ClearFunctMsgLookupTable()
	{
		lock (method_1())
		{
			method_5().method_2(method_5().delegate11_0(int_0, 11, IntPtr.Zero, IntPtr.Zero));
		}
	}

	public void AddToFunctMsgLookupTable(byte Addr)
	{
		using Class4 @class = new Class4(Addr);
		lock (method_1())
		{
			method_5().method_2(method_5().delegate11_0(int_0, 12, (nint)@class, IntPtr.Zero));
		}
	}

	public void AddToFunctMsgLookupTable(List<byte> AddressList)
	{
		using Class4 @class = new Class4(AddressList.ToArray());
		lock (method_1())
		{
			method_5().method_2(method_5().delegate11_0(int_0, 12, (nint)@class, IntPtr.Zero));
		}
	}

	public void DeleteFromFunctMsgLookupTable(byte Addr)
	{
		using Class4 @class = new Class4(Addr);
		lock (method_1())
		{
			method_5().method_2(method_5().delegate11_0(int_0, 13, (nint)@class, IntPtr.Zero));
		}
	}

	public void DeleteFromFunctMsgLookupTable(IEnumerable<byte> AddressList)
	{
		using Class4 @class = new Class4(AddressList.ToArray());
		lock (method_1())
		{
			method_5().method_2(method_5().delegate11_0(int_0, 13, (nint)@class, IntPtr.Zero));
		}
	}

	public byte[] FiveBaudInit(byte TargetAddress)
	{
		using Class4 @class = new Class4(new byte[1] { TargetAddress });
		using Class4 class2 = new Class4(new byte[2]);
		lock (method_1())
		{
			method_5().method_2(method_5().delegate11_0(int_0, 4, (nint)@class, (nint)class2));
		}
		return class2.method_5();
	}

	public Message FastInit(Message TxMessage)
	{
		using Class3 @class = new Class3(ProtocolID, TxMessage.TxFlags, TxMessage.Data);
		using Class3 class2 = new Class3(ProtocolID);
		lock (method_1())
		{
			method_5().method_2(method_5().delegate11_0(int_0, 5, (nint)@class, (nint)class2));
		}
		return class2.method_2();
	}

	public void SetProgrammingVoltage(Pin PinNumber, int Voltage)
	{
		method_6().SetProgrammingVoltage(PinNumber, Voltage);
	}

	public int MeasureProgrammingVoltage()
	{
		return method_6().MeasureProgrammingVoltage();
	}

	public int MeasureBatteryVoltage()
	{
		return method_6().MeasureBatteryVoltage();
	}

	protected override void DisposeManaged()
	{
		method_5().delegate1_0(int_0);
		method_2()?.Dispose();
	}
}
