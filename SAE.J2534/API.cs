using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Common;

namespace SAE.J2534;

public class API : UnmanagedDisposable
{
	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	internal delegate ResultCode Delegate0(int DeviceID, int ProtocolID, int ConnectFlags, int Baud, nint ChannelID);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	internal delegate ResultCode Delegate1(int channelId);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	internal delegate ResultCode Delegate2(int ChannelID, nint intptr_0, nint NumMsgs, int Timeout);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	internal delegate ResultCode Delegate3(int ChannelID, nint intptr_0, nint NumMsgs, int Timeout);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	internal delegate ResultCode Delegate4(int ChannelID, nint Msg, nint MsgID, int Interval);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	internal delegate ResultCode Delegate5(int ChannelID, int MsgID);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	internal delegate ResultCode Delegate6(int ChannelID, int FilterType, nint pMaskMsg, nint PatternMsg, nint pFlowControlMsg, nint FilterID);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	internal delegate ResultCode Delegate7(int ChannelID, int FilterID);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	internal delegate ResultCode Delegate8(int DeviceID, int Pin, int Voltage);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	internal delegate ResultCode Delegate9(int DeviceID, nint pFirmwareVer, nint pDllVer, nint pAPIVer);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	internal delegate ResultCode Delegate10(nint pErr);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	internal delegate ResultCode Delegate11(int HandleID, int IOCtlID, nint Input, nint Output);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	internal delegate ResultCode Delegate12(int ProtocolID, int ConnectFlags, nint ChannelID);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	internal delegate ResultCode Delegate13(int Pin, int Voltage);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	internal delegate ResultCode Delegate14(nint pFirmwareVer, nint pDllVer, nint pAPIVer);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	internal delegate ResultCode Delegate15(nint pDeviceName, nint DeviceID);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	internal delegate ResultCode Delegate16(int DeviceID);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	internal delegate ResultCode Delegate17(ref int DeviceCount);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	internal delegate ResultCode Delegate18(nint pSDevice);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	internal delegate ResultCode Delegate19(int PhysicalChannelID, int ProtocolID, int ConnectFlags, nint ChannelDescriptor, ref int int_0);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	internal delegate ResultCode Delegate20(int int_0);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	internal delegate ResultCode Delegate21(nint pSChannelSet, int SelectType, int Timeout);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	internal delegate ResultCode Delegate22(int ChannelID, nint pMsgArray, ref int NumMsgs);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	internal delegate ResultCode Delegate23(nint pName, nint pVer, nint pAddress);

	private object object_0 = new object();

	private nint intptr_0;

	[CompilerGenerated]
	private readonly Class9 class9_0;

	internal Delegate0 delegate0_0 = (int DeviceID, int ProtocolID, int ConnectFlags, int Baud, nint ChannelID) => ResultCode.FUNCTION_NOT_ASSIGNED;

	internal Delegate1 delegate1_0 = (int channelId) => ResultCode.FUNCTION_NOT_ASSIGNED;

	internal Delegate2 delegate2_0 = (int ChannelID, nint pMsgArray, nint NumMsgs, int Timeout) => ResultCode.FUNCTION_NOT_ASSIGNED;

	internal Delegate3 delegate3_0 = (int ChannelID, nint pMsgArray, nint NumMsgs, int Timeout) => ResultCode.FUNCTION_NOT_ASSIGNED;

	internal Delegate4 delegate4_0 = (int ChannelID, nint pMsg, nint MsgID, int Interval) => ResultCode.FUNCTION_NOT_ASSIGNED;

	internal Delegate5 delegate5_0 = (int ChannelID, int MsgID) => ResultCode.FUNCTION_NOT_ASSIGNED;

	internal Delegate6 delegate6_0 = (int ChannelID, int FilterType, nint pMaskMsg, nint pPatternMsg, nint pFlowControlMsg, nint FilterID) => ResultCode.FUNCTION_NOT_ASSIGNED;

	internal Delegate7 delegate7_0 = (int ChannelID, int FilterID) => ResultCode.FUNCTION_NOT_ASSIGNED;

	internal Delegate8 delegate8_0 = (int DeviceID, int Pin, int Voltage) => ResultCode.FUNCTION_NOT_ASSIGNED;

	internal Delegate9 delegate9_0 = (int DeviceID, nint pFirmwareVer, nint pDllVer, nint pAPIVer) => ResultCode.FUNCTION_NOT_ASSIGNED;

	internal Delegate10 delegate10_0 = (nint pErr) => ResultCode.FUNCTION_NOT_ASSIGNED;

	internal Delegate11 delegate11_0 = (int HandleID, int IoctlID, nint Input, nint Output) => ResultCode.FUNCTION_NOT_ASSIGNED;

	internal Delegate12 delegate12_0 = (int ProtocolID, int ConnectFlags, nint ChannelID) => ResultCode.FUNCTION_NOT_ASSIGNED;

	internal Delegate13 delegate13_0 = (int Pin, int Voltage) => ResultCode.FUNCTION_NOT_ASSIGNED;

	internal Delegate14 delegate14_0 = (nint pFirmwareVer, nint pDllVer, nint pAPIVer) => ResultCode.FUNCTION_NOT_ASSIGNED;

	internal Delegate15 delegate15_0 = (nint pDeviceName, nint DeviceID) => ResultCode.FUNCTION_NOT_ASSIGNED;

	internal Delegate16 delegate16_0 = (int DeviceID) => ResultCode.FUNCTION_NOT_ASSIGNED;

	internal Delegate17 delegate17_0 = delegate
	{
		return ResultCode.FUNCTION_NOT_ASSIGNED;
	};

	internal Delegate18 delegate18_0 = (nint pSDevice) => ResultCode.FUNCTION_NOT_ASSIGNED;

	internal Delegate19 delegate19_0 = delegate
	{
		return ResultCode.FUNCTION_NOT_ASSIGNED;
	};

	internal Delegate20 delegate20_0 = (int int_0) => ResultCode.FUNCTION_NOT_ASSIGNED;

	internal Delegate21 delegate21_0 = (nint pSChannelSet, int SelectType, int Timeout) => ResultCode.FUNCTION_NOT_ASSIGNED;

	internal Delegate22 delegate22_0 = delegate
	{
		return ResultCode.FUNCTION_NOT_ASSIGNED;
	};

	internal Delegate23 delegate23_0 = (nint pName, nint pVer, nint pAddress) => ResultCode.FUNCTION_NOT_ASSIGNED;

	private string string_0 = string.Empty;

	private int int_0;

	private bool bool_0;

	[SpecialName]
	[CompilerGenerated]
	internal Class9 method_1()
	{
		return class9_0;
	}

	internal API(string FileName)
	{
		class9_0 = new Class9();
		intptr_0 = Class10.LoadLibrary(FileName);
		class9_0 = method_4();
	}

	public Device GetDevice(string DeviceName = "")
	{
		using Class1 @class = new Class1();
		using Class5 class2 = new Class5(DeviceName);
		lock (object_0)
		{
			method_2(delegate15_0(string.IsNullOrWhiteSpace(DeviceName) ? IntPtr.Zero : ((nint)class2), (nint)@class));
		}
		Device device = new Device(this, class2.ToString(), @class.method_2(), object_0);
		base.OnDisposing += device.Dispose;
		return device;
	}

	public void GetNextCarDAQ_RESET()
	{
		lock (object_0)
		{
			method_2(delegate23_0(IntPtr.Zero, IntPtr.Zero, IntPtr.Zero));
		}
	}

	public GClass0 GetNextCarDAQ()
	{
		using Class2 @class = new Class2();
		using Class2 class2 = new Class2();
		using Class2 class3 = new Class2();
		lock (object_0)
		{
			method_2(delegate23_0((nint)@class, (nint)class3, (nint)class2));
		}
		if (@class.method_1() == IntPtr.Zero)
		{
			return null;
		}
		byte[] array = new byte[3];
		Marshal.Copy((nint)class3, array, 0, 3);
		string name = Marshal.PtrToStringAnsi((nint)@class);
		return new GClass0(name, $"{array[2]}.{array[1]}.{array[0]}", Marshal.PtrToStringAnsi((nint)class2));
	}

	internal void method_2(ResultCode resultCode_0)
	{
		if (resultCode_0.IsNotOK())
		{
			throw new J2534Exception(resultCode_0, method_3());
		}
	}

	internal string method_3()
	{
		using Class5 @class = new Class5(80);
		lock (object_0)
		{
			if (delegate10_0((nint)@class) == ResultCode.STATUS_NOERROR)
			{
				return @class.ToString();
			}
			return null;
		}
	}

	protected override void DisposeUnmanaged()
	{
		Class10.FreeLibrary(intptr_0);
	}

	private Class9 method_4()
	{
		if (intptr_0 == IntPtr.Zero)
		{
			return method_1();
		}
		nint procAddress = Class10.GetProcAddress(intptr_0, "PassThruOpen");
		if (procAddress != IntPtr.Zero)
		{
			delegate15_0 = Marshal.GetDelegateForFunctionPointer<Delegate15>(procAddress);
			Class9 @class = method_1();
			@class.method_1(@class.method_0() | (Enum1)4096);
		}
		else
		{
			delegate15_0 = method_5;
		}
		procAddress = Class10.GetProcAddress(intptr_0, "PassThruClose");
		if (procAddress != IntPtr.Zero)
		{
			delegate16_0 = Marshal.GetDelegateForFunctionPointer<Delegate16>(procAddress);
			Class9 class2 = method_1();
			class2.method_1(class2.method_0() | (Enum1)8192);
		}
		else
		{
			delegate16_0 = method_6;
		}
		procAddress = Class10.GetProcAddress(intptr_0, "PassThruConnect");
		if (procAddress != IntPtr.Zero)
		{
			if (method_1().method_0().HasFlag((Enum1)4096))
			{
				delegate0_0 = Marshal.GetDelegateForFunctionPointer<Delegate0>(procAddress);
			}
			else
			{
				delegate12_0 = Marshal.GetDelegateForFunctionPointer<Delegate12>(procAddress);
				delegate0_0 = method_7;
			}
			Class9 class3 = method_1();
			class3.method_1(class3.method_0() | (Enum1)1);
		}
		procAddress = Class10.GetProcAddress(intptr_0, "PassThruDisconnect");
		if (procAddress != IntPtr.Zero)
		{
			delegate1_0 = Marshal.GetDelegateForFunctionPointer<Delegate1>(procAddress);
			Class9 class4 = method_1();
			class4.method_1(class4.method_0() | (Enum1)2);
		}
		procAddress = Class10.GetProcAddress(intptr_0, "PassThruReadMsgs");
		if (procAddress != IntPtr.Zero)
		{
			delegate2_0 = Marshal.GetDelegateForFunctionPointer<Delegate2>(procAddress);
			Class9 class5 = method_1();
			class5.method_1(class5.method_0() | (Enum1)4);
		}
		procAddress = Class10.GetProcAddress(intptr_0, "PassThruWriteMsgs");
		if (procAddress != IntPtr.Zero)
		{
			delegate3_0 = Marshal.GetDelegateForFunctionPointer<Delegate3>(procAddress);
			Class9 class6 = method_1();
			class6.method_1(class6.method_0() | (Enum1)8);
		}
		procAddress = Class10.GetProcAddress(intptr_0, "PassThruStartPeriodicMsg");
		if (procAddress != IntPtr.Zero)
		{
			delegate4_0 = Marshal.GetDelegateForFunctionPointer<Delegate4>(procAddress);
			Class9 class7 = method_1();
			class7.method_1(class7.method_0() | (Enum1)16);
		}
		procAddress = Class10.GetProcAddress(intptr_0, "PassThruStopPeriodicMsg");
		if (procAddress != IntPtr.Zero)
		{
			delegate5_0 = Marshal.GetDelegateForFunctionPointer<Delegate5>(procAddress);
			Class9 class8 = method_1();
			class8.method_1(class8.method_0() | (Enum1)32);
		}
		procAddress = Class10.GetProcAddress(intptr_0, "PassThruStartMsgFilter");
		if (procAddress != IntPtr.Zero)
		{
			delegate6_0 = Marshal.GetDelegateForFunctionPointer<Delegate6>(procAddress);
			Class9 class9 = method_1();
			class9.method_1(class9.method_0() | (Enum1)64);
		}
		procAddress = Class10.GetProcAddress(intptr_0, "PassThruStopMsgFilter");
		if (procAddress != IntPtr.Zero)
		{
			delegate7_0 = Marshal.GetDelegateForFunctionPointer<Delegate7>(procAddress);
			Class9 class10 = method_1();
			class10.method_1(class10.method_0() | (Enum1)128);
		}
		procAddress = Class10.GetProcAddress(intptr_0, "PassThruSetProgrammingVoltage");
		if (procAddress != IntPtr.Zero)
		{
			if (method_1().method_0().HasFlag((Enum1)4096))
			{
				delegate8_0 = Marshal.GetDelegateForFunctionPointer<Delegate8>(procAddress);
			}
			else
			{
				delegate13_0 = Marshal.GetDelegateForFunctionPointer<Delegate13>(procAddress);
				delegate8_0 = method_8;
			}
			Class9 class11 = method_1();
			class11.method_1(class11.method_0() | (Enum1)256);
		}
		procAddress = Class10.GetProcAddress(intptr_0, "PassThruReadVersion");
		if (procAddress != IntPtr.Zero)
		{
			if (method_1().method_0().HasFlag((Enum1)4096))
			{
				delegate9_0 = Marshal.GetDelegateForFunctionPointer<Delegate9>(procAddress);
			}
			else
			{
				delegate14_0 = Marshal.GetDelegateForFunctionPointer<Delegate14>(procAddress);
				delegate9_0 = method_9;
			}
			Class9 class12 = method_1();
			class12.method_1(class12.method_0() | (Enum1)512);
		}
		procAddress = Class10.GetProcAddress(intptr_0, "PassThruGetLastError");
		if (procAddress != IntPtr.Zero)
		{
			delegate10_0 = Marshal.GetDelegateForFunctionPointer<Delegate10>(procAddress);
			Class9 class13 = method_1();
			class13.method_1(class13.method_0() | (Enum1)1024);
		}
		procAddress = Class10.GetProcAddress(intptr_0, "PassThruIoctl");
		if (procAddress != IntPtr.Zero)
		{
			delegate11_0 = Marshal.GetDelegateForFunctionPointer<Delegate11>(procAddress);
			Class9 class14 = method_1();
			class14.method_1(class14.method_0() | (Enum1)2048);
		}
		procAddress = Class10.GetProcAddress(intptr_0, "PassThruScanForDevices");
		if (procAddress != IntPtr.Zero)
		{
			delegate17_0 = Marshal.GetDelegateForFunctionPointer<Delegate17>(procAddress);
			Class9 class15 = method_1();
			class15.method_1(class15.method_0() | (Enum1)16384);
		}
		procAddress = Class10.GetProcAddress(intptr_0, "PassThruGetNextDevice");
		if (procAddress != IntPtr.Zero)
		{
			delegate18_0 = Marshal.GetDelegateForFunctionPointer<Delegate18>(procAddress);
			Class9 class16 = method_1();
			class16.method_1(class16.method_0() | (Enum1)32768);
		}
		procAddress = Class10.GetProcAddress(intptr_0, "PassThruLogicalConnect");
		if (procAddress != IntPtr.Zero)
		{
			delegate19_0 = Marshal.GetDelegateForFunctionPointer<Delegate19>(procAddress);
			Class9 class17 = method_1();
			class17.method_1(class17.method_0() | (Enum1)65536);
		}
		procAddress = Class10.GetProcAddress(intptr_0, "PassThruLogicalDisconnect");
		if (procAddress != IntPtr.Zero)
		{
			delegate20_0 = Marshal.GetDelegateForFunctionPointer<Delegate20>(procAddress);
			Class9 class18 = method_1();
			class18.method_1(class18.method_0() | (Enum1)131072);
		}
		procAddress = Class10.GetProcAddress(intptr_0, "PassThruSelect");
		if (procAddress != IntPtr.Zero)
		{
			delegate21_0 = Marshal.GetDelegateForFunctionPointer<Delegate21>(procAddress);
			Class9 class19 = method_1();
			class19.method_1(class19.method_0() | (Enum1)262144);
		}
		procAddress = Class10.GetProcAddress(intptr_0, "PassThruQueueMsgs");
		if (procAddress != IntPtr.Zero)
		{
			delegate22_0 = Marshal.GetDelegateForFunctionPointer<Delegate22>(procAddress);
			Class9 class20 = method_1();
			class20.method_1(class20.method_0() | (Enum1)524288);
		}
		procAddress = Class10.GetProcAddress(intptr_0, "PassThruGetNextCarDAQ");
		if (procAddress != IntPtr.Zero)
		{
			delegate23_0 = Marshal.GetDelegateForFunctionPointer<Delegate23>(procAddress);
			Class9 class21 = method_1();
			class21.method_3(class21.method_2() | DrewTech_API.GETNEXTCARDAQ);
		}
		return method_1();
	}

	public List<string> GetDeviceList()
	{
		List<string> list = new List<string>();
		if (method_1().method_0() == (Enum1)1048575)
		{
			throw new NotImplementedException("J2534 v5 support is not complete!");
		}
		if (method_1().method_2().HasFlag(DrewTech_API.GETNEXTCARDAQ))
		{
			GetNextCarDAQ_RESET();
			for (GClass0 nextCarDAQ = GetNextCarDAQ(); nextCarDAQ != null; nextCarDAQ = GetNextCarDAQ())
			{
				list.Add(nextCarDAQ.Name);
			}
		}
		return list;
	}

	private ResultCode method_5(nint intptr_1, nint intptr_2)
	{
		string text = ((intptr_1 == IntPtr.Zero) ? string.Empty : Marshal.PtrToStringAnsi(intptr_1));
		if (!bool_0)
		{
			string_0 = text;
			bool_0 = true;
			return ResultCode.STATUS_NOERROR;
		}
		if (bool_0 && text == string_0)
		{
			return ResultCode.DEVICE_IN_USE;
		}
		return ResultCode.INVALID_DEVICE_ID;
	}

	private ResultCode method_6(int int_1)
	{
		if (bool_0 && int_1 == int_0)
		{
			return ResultCode.STATUS_NOERROR;
		}
		return ResultCode.INVALID_DEVICE_ID;
	}

	private ResultCode method_7(int int_1, int int_2, int int_3, int int_4, nint intptr_1)
	{
		if (int_1 != int_0)
		{
			return ResultCode.INVALID_DEVICE_ID;
		}
		return delegate12_0(int_2, int_3, intptr_1);
	}

	private ResultCode method_8(int int_1, int int_2, int int_3)
	{
		if (int_1 != int_0)
		{
			return ResultCode.INVALID_DEVICE_ID;
		}
		return delegate13_0(int_2, int_3);
	}

	private ResultCode method_9(int int_1, nint intptr_1, nint intptr_2, nint intptr_3)
	{
		if (int_1 != int_0)
		{
			return ResultCode.INVALID_DEVICE_ID;
		}
		return delegate14_0(intptr_1, intptr_2, intptr_3);
	}
}
