using System;
using System.Collections.Generic;
using System.IO;

namespace OpenMooseLogger;

public class VolvoChecksumUpdater
{
	private string string_0;

	private byte[] byte_0;

	private bool bool_0;

	private bool bool_1;

	private bool bool_2;

	public VolvoChecksumUpdater(string binFilePath)
	{
		string_0 = binFilePath;
		string[] array = binFilePath.Split('.');
		long num = new FileInfo(binFilePath).Length / 1024;
		if ((num != 512 && num != 1024) || !(array[^1].ToLower() == "bin"))
		{
			throw new Exception();
		}
		byte_0 = File.ReadAllBytes(binFilePath);
		bool_2 = num == 512;
		bool_0 = false;
		bool_1 = false;
		method_3();
		method_2();
	}

	public VolvoChecksumUpdater(byte[] binFile)
	{
		string_0 = "";
		long num = binFile.Length / 1024;
		if (num != 512 && num != 1024)
		{
			throw new Exception();
		}
		byte_0 = binFile;
		bool_2 = num == 512;
		bool_0 = false;
		bool_1 = false;
		method_3();
		method_2();
	}

	public bool updateChecksums(bool checkOnly)
	{
		if (string_0.Equals(""))
		{
			checkOnly = true;
		}
		bool flag = method_1(checkOnly);
		if (!bool_2)
		{
			flag &= method_0(checkOnly);
		}
		return flag;
	}

	private bool method_0(bool bool_3)
	{
		Console.WriteLine("Starting endChecksum Routine");
		uint num;
		uint num2;
		uint num3;
		uint num4;
		uint num5;
		uint num6;
		uint num7;
		uint num8;
		if (bool_0)
		{
			num = 49152u;
			num2 = 57344u;
			num3 = 68352u;
			num4 = 129024u;
			num5 = 130048u;
			num6 = 1048560u;
			num7 = 0u;
			num8 = 0u;
		}
		else
		{
			if (bool_0 || !bool_1)
			{
				return true;
			}
			num = 49152u;
			num2 = 57344u;
			num3 = 67840u;
			num4 = 129024u;
			num5 = 130048u;
			num6 = 851968u;
			num7 = 0u;
			num8 = 0u;
		}
		uint num9 = 0u;
		uint num10 = 0u;
		if (num != 0 && num2 != 0)
		{
			for (uint num11 = num; num11 < num2; num11 += 2)
			{
				num9 += byte_0[num11];
				num10 += byte_0[num11 + 1];
			}
		}
		if (num3 != 0 && num4 != 0)
		{
			for (uint num12 = num3; num12 < num4; num12 += 2)
			{
				num9 += byte_0[num12];
				num10 += byte_0[num12 + 1];
			}
		}
		if (num5 != 0 && num6 != 0)
		{
			for (uint num13 = num5; num13 < num6; num13 += 2)
			{
				num9 += byte_0[num13];
				num10 += byte_0[num13 + 1];
			}
		}
		if (num7 != 0 && num8 != 0)
		{
			for (uint num14 = num7; num14 < num8; num14 += 2)
			{
				num9 += byte_0[num14];
				num10 += byte_0[num14 + 1];
			}
		}
		uint num15 = (num9 >> 8) + num10;
		uint num16 = num15 >> 8;
		uint num17 = num16 >> 8;
		byte b = (byte)num9;
		byte b2 = (byte)num15;
		byte b3 = (byte)num16;
		byte b4 = (byte)num17;
		if (!bool_3)
		{
			try
			{
				smethod_0(1048560, b, string_0);
				smethod_0(1048561, b2, string_0);
				smethod_0(1048562, b3, string_0);
				smethod_0(1048563, b4, string_0);
				smethod_0(1048564, (byte)(~b), string_0);
				smethod_0(1048565, (byte)(~b2), string_0);
				smethod_0(1048566, (byte)(~b3), string_0);
				smethod_0(1048567, (byte)(~b4), string_0);
				return true;
			}
			catch (Exception ex)
			{
				ex.ToString();
				return false;
			}
		}
		return b == byte_0[1048560] && b2 == byte_0[1048561] && b3 == byte_0[1048562] && b4 == byte_0[1048563];
	}

	private bool method_1(bool bool_3)
	{
		Console.WriteLine("Starting MiddleChecksum Routine: checkOnly=" + bool_3);
		uint num = 129024u;
		uint num2 = 0u;
		for (uint num3 = 129024u; num3 < 130304; num3 += 16)
		{
			num2 = num3;
			Console.WriteLine(num3.ToString());
			if (num3 > 130304 || byte_0[num3] > 0)
			{
				break;
			}
		}
		Console.WriteLine("num1 decided: " + num2.ToString("X"));
		bool result = true;
		do
		{
			int num4 = (byte_0[num + 3] << 24) + (byte_0[num + 2] << 16) + (byte_0[num + 1] << 8) + byte_0[num];
			uint num5 = (uint)((byte_0[num + 7] << 24) + (byte_0[num + 6] << 16) + (byte_0[num + 5] << 8) + byte_0[num + 4]);
			uint num6 = 0u;
			for (uint num7 = (uint)num4; num7 < num5 && num7 <= 1048575; num7 += 2)
			{
				num6 += (uint)((byte_0[num7 + 1] << 8) + byte_0[num7]);
			}
			uint num8 = (uint)((byte_0[num + 11] << 24) + (byte_0[num + 10] << 16) + (byte_0[num + 9] << 8) + byte_0[num + 8]);
			int num9 = (byte_0[num + 15] << 24) + (byte_0[num + 14] << 16) + (byte_0[num + 13] << 8) + byte_0[num + 12];
			if (num6 != num8)
			{
				result = false;
			}
			int num10 = (int)(~num6);
			if (num9 != num10)
			{
				result = false;
			}
			Console.WriteLine("Looping: num2 = " + num4.ToString("X"));
			if (!bool_3)
			{
				try
				{
					Console.WriteLine("Corrected File Written to Disk");
					smethod_0((int)(num + 8), (byte)(num6 & 0xFF), string_0);
					smethod_0((int)(num + 9), (byte)((num6 & 0xFF00) >> 8), string_0);
					smethod_0((int)(num + 10), (byte)((num6 & 0xFF0000) >> 16), string_0);
					smethod_0((int)(num + 11), (byte)((num6 & 0xFF000000u) >> 24), string_0);
					uint num11 = ~num6;
					smethod_0((int)(num + 12), (byte)(num11 & 0xFF), string_0);
					smethod_0((int)(num + 13), (byte)((num11 & 0xFF00) >> 8), string_0);
					smethod_0((int)(num + 14), (byte)((num11 & 0xFF0000) >> 16), string_0);
					smethod_0((int)(num + 15), (byte)((num11 & 0xFF000000u) >> 24), string_0);
					result = true;
				}
				catch (Exception ex)
				{
					ex.ToString();
					result = false;
					break;
				}
			}
			num += 16;
		}
		while (num < num2);
		Console.WriteLine("Routine Complete");
		return result;
	}

	private static void smethod_0(int int_0, byte byte_1, string string_1)
	{
		FileStream fileStream = File.OpenWrite(string_1);
		BinaryWriter binaryWriter = new BinaryWriter(fileStream);
		fileStream.Position = int_0;
		binaryWriter.Write(byte_1);
		fileStream.Flush();
		binaryWriter.Close();
		fileStream.Close();
		fileStream.Dispose();
	}

	private void method_2()
	{
		foreach (long item in method_4(byte_0, new byte[7] { 77, 69, 55, 95, 53, 48, 48 }))
		{
			if (item > 98304 && item < 101376)
			{
				bool_0 = true;
			}
		}
	}

	private void method_3()
	{
		foreach (long item in method_4(byte_0, new byte[7] { 66, 53, 50, 53, 52, 82, 84 }))
		{
			if (item > 98304 && item < 101376)
			{
				bool_1 = true;
			}
		}
	}

	private List<long> method_4(byte[] byte_1, byte[] byte_2)
	{
		if (byte_1 == null)
		{
			throw new ArgumentNullException("value");
		}
		if (byte_2 == null)
		{
			throw new ArgumentNullException("pattern");
		}
		long num = byte_1.Length;
		long num2 = byte_2.Length;
		if (num != 0L && num2 != 0L && num2 <= num)
		{
			long[] array = new long[256];
			for (long num3 = 0L; num3 < 256; num3++)
			{
				array[num3] = num2;
			}
			long num4 = num2 - 1;
			for (long num5 = 0L; num5 < num4; num5++)
			{
				array[byte_2[num5]] = num4 - num5;
			}
			long num6 = 0L;
			List<long> list = new List<long>();
			for (; num6 <= num - num2; num6 += array[byte_1[num6 + num4]])
			{
				long num7 = num4;
				while (byte_1[num6 + num7] == byte_2[num7])
				{
					if (num7 != 0)
					{
						num7--;
						continue;
					}
					list.Add(num6);
					break;
				}
			}
			return list;
		}
		return new List<long>();
	}
}
