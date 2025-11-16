using System;
using System.Runtime.CompilerServices;
using Common;

namespace SAE.J2534;

public class Device : ManagedDisposable
{
	private int int_0;

	private object object_0;

	[CompilerGenerated]
	private readonly API api_0;

	[CompilerGenerated]
	private readonly string string_0;

	[CompilerGenerated]
	private readonly string string_1;

	[CompilerGenerated]
	private readonly string string_2;

	[CompilerGenerated]
	private readonly string string_3;

	public string FirmwareVersion
	{
		[CompilerGenerated]
		get
		{
			return string_0;
		}
	}

	public string DriverVersion
	{
		[CompilerGenerated]
		get
		{
			return string_1;
		}
	}

	public string APIVersion
	{
		[CompilerGenerated]
		get
		{
			return string_2;
		}
	}

	public string DeviceName
	{
		[CompilerGenerated]
		get
		{
			return string_3;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	internal API method_1()
	{
		return api_0;
	}

	internal Device(API API, string DeviceName, int DeviceID, object Sync)
	{
		api_0 = API;
		string_3 = DeviceName;
		int_0 = DeviceID;
		object_0 = Sync;
		using Class5 @class = new Class5(80);
		using Class5 class2 = new Class5(80);
		using Class5 class3 = new Class5(80);
		lock (Sync)
		{
			API.method_2(API.delegate9_0(DeviceID, (nint)@class, (nint)class2, (nint)class3));
		}
		string_0 = @class.ToString();
		string_1 = class2.ToString();
		string_2 = class3.ToString();
	}

	public void SetProgrammingVoltage(Pin PinNumber, int Voltage)
	{
		lock (object_0)
		{
			method_1().method_2(method_1().delegate8_0(int_0, (int)PinNumber, Voltage));
		}
	}

	public int MeasureBatteryVoltage()
	{
		using Class1 @class = new Class1();
		lock (object_0)
		{
			method_1().method_2(method_1().delegate11_0(int_0, 3, IntPtr.Zero, (nint)@class));
		}
		return @class.method_2();
	}

	public int MeasureProgrammingVoltage()
	{
		using Class1 @class = new Class1();
		lock (object_0)
		{
			method_1().method_2(method_1().delegate11_0(int_0, 14, IntPtr.Zero, (nint)@class));
		}
		return @class.method_2();
	}

	public Channel GetChannel(Protocol ProtocolID, Baud Baud, ConnectFlag ConnectFlags, bool ChannelLevelSync = false)
	{
		using Class1 @class = new Class1();
		lock (object_0)
		{
			method_1().method_2(method_1().delegate0_0(int_0, (int)ProtocolID, (int)ConnectFlags, (int)Baud, (nint)@class));
		}
		Channel channel = new Channel(this, ProtocolID, Baud, ConnectFlags, @class.method_2(), ChannelLevelSync ? new object() : object_0);
		base.OnDisposing += channel.Dispose;
		return channel;
	}

	protected override void DisposeManaged()
	{
		method_1().delegate16_0(int_0);
	}
}
