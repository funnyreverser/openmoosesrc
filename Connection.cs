using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Threading;
using System.Xml;
using SAE.J2534;

internal class Connection
{
	public struct Struct0
	{
		public string string_0;

		public string string_1;

		public string string_2;

		public string string_3;
	}

	internal class Class12
	{
		[CompilerGenerated]
		private string string_0;

		[CompilerGenerated]
		private string string_1;

		[CompilerGenerated]
		private double double_0;

		[CompilerGenerated]
		private string string_2;

		[CompilerGenerated]
		private double QkrdquAecP;

		[CompilerGenerated]
		private int int_0;

		[CompilerGenerated]
		private bool bool_0;

		[CompilerGenerated]
		private string string_3;

		[CompilerGenerated]
		private bool bool_1;

		[CompilerGenerated]
		private double double_1;

		[CompilerGenerated]
		private string string_4;

		[CompilerGenerated]
		private double double_2;

		[DataMember]
		public string PXBpQF2LKB
		{
			[CompilerGenerated]
			get
			{
				return string_0;
			}
			[CompilerGenerated]
			set
			{
				string_0 = value;
			}
		}

		[DataMember]
		public string PSmp4DskEN
		{
			[CompilerGenerated]
			get
			{
				return string_1;
			}
			[CompilerGenerated]
			set
			{
				string_1 = value;
			}
		}

		[DataMember]
		public double dvqpH6bvIB
		{
			[CompilerGenerated]
			get
			{
				return double_0;
			}
			[CompilerGenerated]
			set
			{
				double_0 = value;
			}
		}

		[DataMember]
		public string jDcp0UVQ5l
		{
			[CompilerGenerated]
			get
			{
				return string_2;
			}
			[CompilerGenerated]
			set
			{
				string_2 = value;
			}
		}

		[DataMember]
		public double EOApzn4GRI
		{
			[CompilerGenerated]
			get
			{
				return QkrdquAecP;
			}
			[CompilerGenerated]
			set
			{
				QkrdquAecP = value;
			}
		}

		[DataMember]
		public int Mkud2s4Wfn
		{
			[CompilerGenerated]
			get
			{
				return int_0;
			}
			[CompilerGenerated]
			set
			{
				int_0 = value;
			}
		}

		[DataMember]
		public bool PNFdK9YKjD
		{
			[CompilerGenerated]
			get
			{
				return bool_0;
			}
			[CompilerGenerated]
			set
			{
				bool_0 = value;
			}
		}

		[DataMember]
		public string units
		{
			[CompilerGenerated]
			get
			{
				return string_3;
			}
			[CompilerGenerated]
			set
			{
				string_3 = value;
			}
		}

		[DataMember]
		public bool dTfdpipAGR
		{
			[CompilerGenerated]
			get
			{
				return bool_1;
			}
			[CompilerGenerated]
			set
			{
				bool_1 = value;
			}
		}

		[DataMember]
		public double value
		{
			[CompilerGenerated]
			get
			{
				return double_1;
			}
			[CompilerGenerated]
			set
			{
				double_1 = value;
			}
		}

		[DataMember]
		public string xnFdrMiiFp
		{
			[CompilerGenerated]
			get
			{
				return string_4;
			}
			[CompilerGenerated]
			set
			{
				string_4 = value;
			}
		}

		[DataMember]
		public double IggdSawnDi
		{
			[CompilerGenerated]
			get
			{
				return double_2;
			}
			[CompilerGenerated]
			set
			{
				double_2 = value;
			}
		}

		public Class12(string string_5, string string_6, string string_7, string string_8, bool bool_2, bool bool_3, double double_3, double double_4, int int_1, double double_5, string string_9, double double_6)
		{
			jDcp0UVQ5l = string_5;
			PSmp4DskEN = string_6;
			PXBpQF2LKB = string_7;
			units = string_8;
			dTfdpipAGR = bool_2;
			PNFdK9YKjD = bool_3;
			dvqpH6bvIB = double_3;
			EOApzn4GRI = double_4;
			Mkud2s4Wfn = int_1;
			value = double_5;
			xnFdrMiiFp = string_9;
			IggdSawnDi = double_6;
		}
	}

	public int hsChannelId;

	public int lsChannelId = 1;

	private MessageFilter lsMessageFilter;

	private MessageFilter hsMessageFilter;

	private Channel channelLS;

	private Channel channelHS;

	private Channel channelKline;

	private Device device_0;

	private int baudrate;

	public byte[] testerCANID = new byte[4] { 0, 15, 255, 254 };

	public byte[] byte_1 = new byte[4];

	private byte[] byte_2 = new byte[4] { 1, 32, 0, 33 };

	private byte[] byte_3 = new byte[4] { 0, 0, 255, 255 };

	private byte[] byte_4 = new byte[4] { 0, 0, 0, 33 };

	public byte[] goToSleepReq = new byte[8] { 255, 134, 0, 0, 0, 0, 0, 0 };

	public byte[] wakeUpReq = new byte[8] { 255, 200, 0, 0, 0, 0, 0, 0 };

	public byte[] byte_7 = new byte[512];

	public bool bool_0;

	public bool isDebugEnabled;

	public int int_3;

	private int int_4;

	public Struct0 struct0_0;

	[CompilerGenerated]
	private bool isDisconnected;

	internal List<Class12> list_0 = new List<Class12>();

	[SpecialName]
	[CompilerGenerated]
	public bool disconnected()
	{
		return isDisconnected;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void setDisconnected(bool disconnected)
	{
		isDisconnected = disconnected;
	}

	internal void method_2(string string_0)
	{
		list_0.Clear();
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(string_0);
		XmlNodeList xmlNodeList = xmlDocument.DocumentElement.SelectNodes("*/*");
		int num = 0;
		try
		{
			foreach (XmlNode item in xmlNodeList)
			{
				string innerXml = item.InnerXml;
				XmlDocument xmlDocument2 = new XmlDocument();
				xmlDocument2.LoadXml("<root>" + innerXml + "</root>");
				string innerText = xmlDocument2.DocumentElement.ChildNodes[0].InnerText;
				string innerText2 = xmlDocument2.DocumentElement.ChildNodes[1].InnerText;
				double double_ = Convert.ToDouble(xmlDocument2.DocumentElement.ChildNodes[2].InnerText);
				string innerText3 = xmlDocument2.DocumentElement.ChildNodes[3].InnerText;
				double double_2 = Convert.ToDouble(xmlDocument2.DocumentElement.ChildNodes[4].InnerText);
				int num2 = Convert.ToUInt16(xmlDocument2.DocumentElement.ChildNodes[5].InnerText);
				bool bool_ = Convert.ToBoolean(xmlDocument2.DocumentElement.ChildNodes[6].InnerText);
				string innerText4 = xmlDocument2.DocumentElement.ChildNodes[7].InnerText;
				bool flag = Convert.ToBoolean(xmlDocument2.DocumentElement.ChildNodes[8].InnerText);
				num++;
				if (flag)
				{
					num++;
				}
				list_0.Add(new Class12(innerText3, innerText2, innerText, innerText4, flag, bool_, double_, double_2, num2, 0.0, "", 0.0));
			}
		}
		catch
		{
			list_0.Clear();
		}
	}

	internal void method_3()
	{
		bool flag = false;
		PeriodicMessage periodicMessage = new PeriodicMessage(1000, new byte[12]
		{
			0, 15, 255, 254, 216, 0, 0, 0, 0, 0,
			0, 0
		}, TxFlag.CAN_29BIT_ID);
		int_4 = channelHS.StartPeriodicMessage(periodicMessage);
		startFilters();
		sendMessage(hsChannelId, testerCANID, new byte[8] { 203, 122, 170, 0, 0, 0, 0, 0 });
		Thread.Sleep(100);
		foreach (Class12 item in list_0)
		{
			int num = int.Parse(item.PXBpQF2LKB.Replace("0x", ""), NumberStyles.HexNumber);
			int num2 = (byte)((num & 0xFF0000) >> 16);
			int num3 = (byte)((num & 0xFF00) >> 8);
			int num4 = (byte)(num & 0xFF);
			int num5 = 1;
			if (item.dTfdpipAGR)
			{
				num5 = 2;
			}
			do
			{
				flag = false;
				cleanRxBufer();
				int channel = hsChannelId;
				byte[] byte_ = testerCANID;
				byte[] array = new byte[8] { 207, 122, 170, 80, 0, 0, 0, 0 };
				array[4] = (byte)num2;
				array[5] = (byte)num3;
				array[6] = (byte)num4;
				array[7] = (byte)num5;
				sendMessage(channel, byte_, array);
				GetMessageResults getMessageResults = readMessages(hsChannelId, 1, 500);
				if (getMessageResults.Messages.Count() == 0)
				{
					flag = true;
				}
				if (getMessageResults.Messages.Count() > 0 && getMessageResults.Messages[0].Data[6] != 234)
				{
					flag = true;
				}
			}
			while (flag);
		}
	}

	internal void method_4()
	{
		new Thread(method_5).Start();
	}

	internal void method_5()
	{
		method_6();
	}

	public void method_6()
	{
		try
		{
			bool_0 = true;
			string text = "";
			int num = 0;
			foreach (Class12 item in list_0)
			{
				num++;
				if (item.dTfdpipAGR)
				{
					num++;
				}
			}
			int int_ = (int)Math.Ceiling((double)(num + 4) / 7.0);
			cleanRxBufer();
			sendMessage(hsChannelId, testerCANID, new byte[8] { 205, 122, 166, 240, 0, 1, 0, 0 });
			Message[] messages = readMessages(hsChannelId, int_, 500).Messages;
			Message[] array = messages;
			foreach (Message message_ in array)
			{
				text += method_8(message_);
			}
			if (text == "")
			{
				bool_0 = false;
				return;
			}
			string text2 = text.Split(new string[1] { "7AE6F000" }, StringSplitOptions.None)[1];
			foreach (Class12 item2 in list_0)
			{
				if (item2.dTfdpipAGR)
				{
					string text3 = text2.Substring(0, 4);
					text2 = text2.Substring(4);
					if (!item2.PNFdK9YKjD)
					{
						item2.IggdSawnDi = (int)method_9(text3);
					}
					if (item2.PNFdK9YKjD)
					{
						item2.IggdSawnDi = Convert.ToInt16(text3, 16);
					}
					item2.value = item2.IggdSawnDi * item2.dvqpH6bvIB + item2.EOApzn4GRI;
					item2.xnFdrMiiFp = item2.value.ToString();
					if (item2.jDcp0UVQ5l.Contains("."))
					{
						string value = item2.jDcp0UVQ5l.Split(".")[1];
						item2.value = method_7((ushort)item2.IggdSawnDi, Convert.ToInt16(value));
					}
				}
				else
				{
					string text4 = text2.Substring(0, 2);
					text2 = text2.Substring(2);
					if (!item2.PNFdK9YKjD)
					{
						item2.IggdSawnDi = (int)method_9(text4);
					}
					if (item2.PNFdK9YKjD)
					{
						item2.IggdSawnDi = Convert.ToSByte(text4, 16);
					}
					item2.value = item2.IggdSawnDi * item2.dvqpH6bvIB + item2.EOApzn4GRI;
					item2.xnFdrMiiFp = item2.value.ToString();
					if (item2.jDcp0UVQ5l.Contains("."))
					{
						string value2 = item2.jDcp0UVQ5l.Split(".")[1];
						item2.value = method_7((ushort)item2.IggdSawnDi, Convert.ToInt16(value2));
					}
				}
			}
			bool_0 = false;
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.ToString());
			bool_0 = false;
		}
		bool_0 = false;
	}

	private int method_7(ushort ushort_0, int int_5)
	{
		string text = Convert.ToString(ushort_0, 2).PadLeft(16, char.Parse("0"));
		return Convert.ToUInt16(text.Substring(text.Length - int_5, 1));
	}

	private string method_8(Message message_0)
	{
		string text = "";
		for (int i = 5; i < 12; i++)
		{
			if (message_0.Data[i] < 16)
			{
				text += "0";
			}
			text += $"{message_0.Data[i]:X}";
		}
		return text;
	}

	public ushort method_9(string string_0)
	{
		return Convert.ToUInt16(string_0, 16);
	}

	private void method_10()
	{
		List<Class12> list = new List<Class12>();
		List<byte> list2 = new List<byte>();
		for (int i = 5; i < 9; i++)
		{
			list2.Add(byte_7[i]);
		}
		for (int j = 8; j < byte_7.Length; j += 8)
		{
			list2.Add(byte_7[j + 1]);
			list2.Add(byte_7[j + 2]);
			list2.Add(byte_7[j + 3]);
			list2.Add(byte_7[j + 4]);
			list2.Add(byte_7[j + 5]);
			list2.Add(byte_7[j + 6]);
			list2.Add(byte_7[j + 7]);
		}
		byte[] array = list2.ToArray();
		int num = 0;
		foreach (Class12 item in list_0)
		{
			if (!item.dTfdpipAGR)
			{
				item.value = Math.Round((double)(int)array[num] * item.dvqpH6bvIB + item.EOApzn4GRI, item.Mkud2s4Wfn);
				item.IggdSawnDi = (int)array[num];
				num++;
			}
			else
			{
				int num2 = array[num] << 8;
				num2 += array[num + 1];
				item.value = Math.Round((double)num2 * item.dvqpH6bvIB + item.EOApzn4GRI, item.Mkud2s4Wfn);
				item.IggdSawnDi = num2;
				num += 2;
			}
			list.Add(item);
		}
		list_0 = list;
	}

	internal void method_11()
	{
		while (bool_0)
		{
		}
		sendMessage(hsChannelId, testerCANID, new byte[8] { 203, 122, 170, 0, 0, 0, 0, 0 });
		if (int_4 != 0)
		{
			channelHS.StopPeriodicMsg(int_4);
		}
	}

	private void method_12()
	{
		lsMessageFilter = new MessageFilter
		{
			FilterType = Filter.PASS_FILTER,
			Mask = new byte[4] { 0, 0, 0, 1 },
			Pattern = new byte[4] { 0, 0, 0, 1 },
			TxFlags = TxFlag.CAN_29BIT_ID
		};
		hsMessageFilter = new MessageFilter
		{
			FilterType = Filter.PASS_FILTER,
			Mask = new byte[4] { 0, 0, 0, 1 },
			Pattern = new byte[4] { 0, 0, 0, 1 },
			TxFlags = TxFlag.CAN_29BIT_ID
		};
	}

	internal void method_13(string string_0)
	{
		List<APIInfo> list = APIFactory.smethod_0().ToList();
		int index = 0;
		for (int i = 0; i < list.Count(); i++)
		{
			if (list[i].Name.Contains(string_0))
			{
				index = i;
				break;
			}
		}
		API aPI = APIFactory.GetAPI(APIFactory.smethod_0().ElementAt(index).Filename);
		try
		{
			device_0 = aPI.GetDevice();
		}
		catch
		{
			throw new Exception("Device is not connected to the PC");
		}
	}

	internal bool connect(Baud baud_0, bool bool_3)
	{
		method_12();
		method_13("DiCE");
		baudrate = (int)baud_0;
		MessageFilter messageFilter = new MessageFilter();
		messageFilter.FilterType = Filter.PASS_FILTER;
		messageFilter.Mask = new byte[4] { 0, 0, 0, 1 };
		messageFilter.Pattern = new byte[4] { 0, 0, 0, 1 };
		messageFilter.TxFlags = TxFlag.CAN_29BIT_ID;
		MessageFilter filter = messageFilter;
		messageFilter = new MessageFilter();
		messageFilter.FilterType = Filter.PASS_FILTER;
		messageFilter.Mask = new byte[4] { 0, 0, 0, 1 };
		messageFilter.Pattern = new byte[4] { 0, 0, 0, 1 };
		messageFilter.TxFlags = TxFlag.CAN_29BIT_ID;
		MessageFilter filter2 = messageFilter;
		channelLS = device_0.GetChannel(Protocol.CAN, Baud.CAN_125000, ConnectFlag.CAN_29BIT_ID | ConnectFlag.ISO9141_FORD_HEADER);
		channelLS.SetConfig(Parameter.DATA_RATE, 125000);
		channelLS.StartMsgFilter(filter);
		channelHS = device_0.GetChannel(Protocol.CAN, baud_0, ConnectFlag.CAN_29BIT_ID);
		channelHS.SetConfig(Parameter.DATA_RATE, (int)baud_0);
		channelHS.StartMsgFilter(filter2);
		if (bool_3)
		{
			channelKline = device_0.GetChannel(Protocol.ISO9141, Baud.ISO9141, ConnectFlag.ISO9141_K_LINE_ONLY);
			byte[] data = new byte[6] { 132, 64, 19, 178, 240, 3 };
			PeriodicMessage periodicMessage = new PeriodicMessage(1000, data);
			channelKline.StartPeriodicMessage(periodicMessage);
			debugOutput("Start Periodic Message: KLINE KeepAlive");
		}
		setDisconnected(disconnected: true);
		return true;
	}

	internal bool Connect(Baud HSBaud, bool useKLINE)
	{
		method_12();
		baudrate = (int)HSBaud;
		try
		{
			method_13("Mongoose");
			channelLS = device_0.GetChannel(Protocol.CAN_PS, Baud.CAN_125000, ConnectFlag.CAN_29BIT_ID);
			channelLS.SetConfig(Parameter.J1962_PINS, 779);
			channelLS.SetConfig(Parameter.LOOP_BACK, 0);
			channelLS.SetConfig(Parameter.DATA_RATE, 125000);
			channelLS.SetConfig(Parameter.BIT_SAMPLE_POINT, 68);
			channelLS.StartMsgFilter(lsMessageFilter);
			channelHS = device_0.GetChannel(Protocol.CAN_PS, HSBaud, ConnectFlag.CAN_29BIT_ID);
			channelHS.SetConfig(Parameter.J1962_PINS, 1550);
			channelHS.SetConfig(Parameter.LOOP_BACK, 0);
			channelHS.SetConfig(Parameter.DATA_RATE, (int)HSBaud);
			channelHS.SetConfig(Parameter.BIT_SAMPLE_POINT, 68);
			channelHS.StartMsgFilter(hsMessageFilter);
			if (useKLINE)
			{
				channelKline = device_0.GetChannel(Protocol.ISO9141, Baud.ISO9141, ConnectFlag.ISO9141_K_LINE_ONLY);
				byte[] data = new byte[6] { 132, 64, 19, 178, 240, 3 };
				PeriodicMessage periodicMessage = new PeriodicMessage(1000, data);
				channelKline.StartPeriodicMessage(periodicMessage);
				debugOutput("Start Periodic Message: KLINE KeepAlive");
			}
			setDisconnected(disconnected: true);
		}
		catch
		{
			return false;
		}
		return true;
	}

	internal GetMessageResults readMessages(int busIndex, int numMessages, int timeout)
	{
		switch (busIndex)
		{
		case 0:
		{
			GetMessageResults messages3 = channelHS.GetMessages(numMessages, timeout);
			Message[] messages4 = messages3.Messages;
			Message[] array2 = messages4;
			foreach (Message message_2 in array2)
			{
				debugOutput("HS REC", message_2);
			}
			return messages3;
		}
		case 1:
		{
			GetMessageResults messages = channelLS.GetMessages(numMessages, timeout);
			Message[] messages2 = messages.Messages;
			Message[] array = messages2;
			foreach (Message message_ in array)
			{
				debugOutput("MS REC", message_);
			}
			return messages;
		}
		default:
			return null;
		}
	}

	internal void sendMessage(int busIndex, byte[] byte_8, byte[] byte_9)
	{
		byte[] array = new byte[12];
		Buffer.BlockCopy(byte_8, 0, array, 0, 4);
		Buffer.BlockCopy(byte_9, 0, array, 4, 8);
		Message message = new Message(array, TxFlag.CAN_29BIT_ID);
		try
		{
			if (busIndex == 0)
			{
				channelHS.SendMessage(message);
				debugOutput("HS SND", message);
			}
			if (busIndex == 1)
			{
				channelLS.SendMessage(message);
				debugOutput("MS SND", message);
			}
		}
		catch
		{
		}
	}

	internal void cleanRxBufer()
	{
		channelHS.ClearRxBuffer();
		channelLS.ClearRxBuffer();
	}

	internal void Disconnect()
	{
		device_0.Dispose();
		setDisconnected(disconnected: false);
	}

	internal void startFilters()
	{
		startLSPassFilter(new byte[4] { 0, 0, 0, 1 }, new byte[4] { 0, 0, 0, 1 });
		startHSPassFilter(new byte[4] { 0, 0, 0, 1 }, new byte[4] { 0, 0, 0, 1 });
	}

	internal void startLSPassFilter(byte[] byte_8, byte[] byte_9)
	{
		lsMessageFilter = new MessageFilter
		{
			FilterType = Filter.PASS_FILTER,
			Mask = byte_8,
			Pattern = byte_9,
			TxFlags = TxFlag.CAN_29BIT_ID
		};
		channelLS.StopAllMsgFilters();
		channelLS.ClearMsgFilters();
		channelLS.StartMsgFilter(lsMessageFilter);
	}

	internal void startHSPassFilter(byte[] byte_8, byte[] byte_9)
	{
		hsMessageFilter = new MessageFilter
		{
			FilterType = Filter.PASS_FILTER,
			Mask = byte_8,
			Pattern = byte_9,
			TxFlags = TxFlag.CAN_29BIT_ID
		};
		channelHS.StopAllMsgFilters();
		channelHS.ClearMsgFilters();
		channelHS.StartMsgFilter(hsMessageFilter);
	}

	internal void Sleep(bool Lite = false)
	{
		int num = 300;
		if (Lite)
		{
			num = 1;
		}
		for (int i = 0; i < num; i++)
		{
			sendMessage(hsChannelId, testerCANID, goToSleepReq);
			sendMessage(lsChannelId, testerCANID, goToSleepReq);
			Thread.Sleep(5);
		}
	}

	internal void sleepHS()
	{
		for (int i = 0; i < 300; i++)
		{
			sendMessage(hsChannelId, testerCANID, goToSleepReq);
			Thread.Sleep(5);
		}
	}

	internal void sleepMS()
	{
		for (int i = 0; i < 300; i++)
		{
			sendMessage(lsChannelId, testerCANID, goToSleepReq);
			Thread.Sleep(5);
		}
	}

	internal void Wake()
	{
		Thread.Sleep(500);
		for (int i = 0; i < 20; i++)
		{
			sendMessage(hsChannelId, testerCANID, wakeUpReq);
			sendMessage(lsChannelId, testerCANID, wakeUpReq);
			Thread.Sleep(10);
		}
	}

	internal void method_22()
	{
		Thread.Sleep(500);
		for (int i = 0; i < 20; i++)
		{
			sendMessage(hsChannelId, testerCANID, wakeUpReq);
			Thread.Sleep(10);
		}
	}

	internal void method_23()
	{
		Thread.Sleep(500);
		for (int i = 0; i < 20; i++)
		{
			sendMessage(lsChannelId, testerCANID, wakeUpReq);
			Thread.Sleep(10);
		}
	}

	internal string getECUInfo(int channelId, byte byte_8)
	{
		byte[] array = new byte[8] { 203, 0, 185, 240, 0, 0, 0, 0 };
		array[1] = byte_8;
		byte[] byte_9 = array;
		channelLS.ClearRxBuffer();
		channelHS.ClearRxBuffer();
		sendMessage(channelId, testerCANID, byte_9);
		GetMessageResults getMessageResults = readMessages(channelId, 3, 1500);
		byte[] array2 = new byte[0];
		int num = 0;
		if (getMessageResults.Messages.Count() == 0)
		{
			return "Not Present";
		}
		Message[] messages = getMessageResults.Messages;
		Message[] array3 = messages;
		foreach (Message message in array3)
		{
			if ((message.Data[3] & 1) == 1)
			{
				Array.Resize(ref array2, array2.Length + 7);
				array2[num] = message.Data[5];
				array2[num + 1] = message.Data[6];
				array2[num + 2] = message.Data[7];
				array2[num + 3] = message.Data[8];
				array2[num + 4] = message.Data[9];
				array2[num + 5] = message.Data[10];
				array2[num + 6] = message.Data[11];
				num += 7;
			}
		}
		string text = method_25(array2);
		if (text.Length == 0)
		{
			return "Not Present";
		}
		string text2 = text.Substring(text.IndexOf("000") + 3, text.IndexOf("20") - text.IndexOf("000") - 3);
		if (text2.Length > 10)
		{
			return "Not Present";
		}
		return text2;
	}

	internal string method_25(byte[] byte_8)
	{
		string text = "";
		for (int i = 0; i < byte_8.Length; i++)
		{
			text += byte_8[i].ToString("X2");
		}
		return text;
	}

	internal byte[] method_26(int int_5, byte byte_8, byte byte_9)
	{
		byte[] byte_10 = new byte[8] { 203, byte_8, 185, byte_9, 0, 0, 0, 0 };
		channelHS.ClearRxBuffer();
		sendMessage(int_5, testerCANID, byte_10);
		GetMessageResults getMessageResults = readMessages(0, 20, 1000);
		byte[] array = new byte[0];
		int num = 0;
		if (getMessageResults.Messages.Count() == 0)
		{
			return new byte[1];
		}
		Message[] messages = getMessageResults.Messages;
		Message[] array2 = messages;
		foreach (Message message in array2)
		{
			if ((message.Data[3] & 1) == 1)
			{
				Array.Resize(ref array, array.Length + 7);
				array[num] = message.Data[5];
				array[num + 1] = message.Data[6];
				array[num + 2] = message.Data[7];
				array[num + 3] = message.Data[8];
				array[num + 4] = message.Data[9];
				array[num + 5] = message.Data[10];
				array[num + 6] = message.Data[11];
				num += 7;
			}
		}
		return array;
	}

	internal List<Message> method_27(byte[] byte_8)
	{
		List<Message> list = new List<Message>();
		for (int i = 0; i < byte_8.Length; i += 8)
		{
			Message message = new Message();
			byte[] array = new byte[8];
			int num = byte_8.Length - i;
			for (int j = 0; j < 8; j++)
			{
				array[j] = (byte)((num >= j + 1) ? byte_8[i + j] : 0);
			}
			message = new Message(array);
			list.Add(message);
		}
		return list;
	}

	internal List<Message> method_28(byte[] byte_8)
	{
		List<Message> list = new List<Message>();
		for (int i = 0; i < byte_8.Length; i += 6)
		{
			Message message = new Message();
			byte[] array = new byte[6];
			int num = byte_8.Length - i;
			for (int j = 0; j < 6; j++)
			{
				array[j] = (byte)((num >= j + 1) ? byte_8[i + j] : 0);
			}
			message = new Message(array);
			list.Add(message);
		}
		return list;
	}

	internal void GrwByraesO(int busIndex, byte byte_8, byte byte_9, byte byte_10, byte byte_11)
	{
		int num = 0;
		while (true)
		{
			cleanRxBufer();
			sendMessage(busIndex, testerCANID, new byte[8] { byte_8, 156, 0, byte_9, byte_10, byte_11, 0, 0 });
			GetMessageResults getMessageResults = readMessages(busIndex, 1, 1000);
			if (getMessageResults.Messages.Count() != 0)
			{
				if (getMessageResults.Messages[0].Data[5] == 156)
				{
					break;
				}
				num++;
				if (num == 5)
				{
					break;
				}
			}
		}
	}

	internal void method_29(int int_5, byte byte_8)
	{
		sendMessage(int_5, testerCANID, new byte[8] { byte_8, 160, 0, 0, 0, 0, 0, 0 });
	}

	internal byte[] method_30(byte byte_8, byte[] byte_9)
	{
		return new byte[8]
		{
			byte_8,
			174,
			byte_9[0],
			byte_9[1],
			byte_9[2],
			byte_9[3],
			byte_9[4],
			byte_9[5]
		};
	}

	internal void method_31(int int_5, byte byte_8)
	{
		sendMessage(int_5, testerCANID, new byte[8] { byte_8, 248, 0, 0, 0, 0, 0, 0 });
	}

	internal byte method_32(int int_5, byte byte_8, byte byte_9, byte byte_10, byte byte_11)
	{
		cleanRxBufer();
		sendMessage(int_5, testerCANID, new byte[8] { byte_8, 180, 0, byte_9, byte_10, byte_11, 0, 0 });
		GetMessageResults getMessageResults = readMessages(int_5, 1, 5000);
		if (getMessageResults.Messages.Count() == 0)
		{
			Thread.Sleep(100);
			sendMessage(int_5, testerCANID, new byte[8] { byte_8, 180, 0, byte_9, byte_10, byte_11, 0, 0 });
			readMessages(int_5, 1, 5000).Messages.Count();
			return 0;
		}
		return getMessageResults.Messages[0].Data[6];
	}

	private void debugOutput(string string_0, Message message_0)
	{
		if (isDebugEnabled)
		{
			StreamWriter streamWriter = File.AppendText("comms.log");
			if (message_0.Data[5] == 174)
			{
				string text = message_0.Data[0].ToString("X2") + message_0.Data[1].ToString("X2") + message_0.Data[2].ToString("X2") + message_0.Data[3].ToString("X2");
				text = text + " " + message_0.Data[4].ToString("X2") + " " + message_0.Data[5].ToString("X2") + " 00 00 00 00 00 00";
				streamWriter.WriteLine(string_0 + " : " + text);
			}
			else
			{
				string text2 = message_0.Data[0].ToString("X2") + message_0.Data[1].ToString("X2") + message_0.Data[2].ToString("X2") + message_0.Data[3].ToString("X2");
				text2 = text2 + " " + message_0.Data[4].ToString("X2") + " " + message_0.Data[5].ToString("X2") + " " + message_0.Data[6].ToString("X2") + " " + message_0.Data[7].ToString("X2") + " " + message_0.Data[8].ToString("X2") + " " + message_0.Data[9].ToString("X2") + " " + message_0.Data[10].ToString("X2") + " " + message_0.Data[11].ToString("X2");
				streamWriter.WriteLine(string_0 + " : " + text2);
			}
			streamWriter.Close();
		}
	}

	private void debugOutput(string string_0)
	{
		if (isDebugEnabled)
		{
			StreamWriter streamWriter = File.AppendText("comms.log");
			streamWriter.WriteLine(string_0);
			streamWriter.Close();
		}
	}
}
