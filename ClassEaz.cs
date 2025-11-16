//using System;
//using System.Collections.Generic;
//using System.IO;
//using System.Reflection;
//using System.Reflection.Emit;
//using System.Runtime.CompilerServices;
//using System.Security.Cryptography;
//using System.Text;

//public class ClassEaz
//{
//	internal class Class15
//	{
//		private BinaryReader binaryReader_0;

//		public Class15(Stream stream_0)
//		{
//			binaryReader_0 = new BinaryReader(stream_0);
//		}

//		[SpecialName]
//		internal Stream method_0()
//		{
//			return binaryReader_0.BaseStream;
//		}

//		internal byte[] method_1(int int_0)
//		{
//			return binaryReader_0.ReadBytes(int_0);
//		}

//		internal int method_2(byte[] byte_0, int int_0, int int_1)
//		{
//			return binaryReader_0.Read(byte_0, int_0, int_1);
//		}

//		internal int method_3()
//		{
//			return binaryReader_0.ReadInt32();
//		}

//		internal void method_4()
//		{
//			binaryReader_0.Close();
//		}
//	}

//	private delegate void Delegate24(object o);

//	internal class Class16
//	{
//		internal static string smethod_0(string string_0, string string_1)
//		{
//			byte[] bytes = Encoding.Unicode.GetBytes(string_0);
//			byte[] key = new byte[32]
//			{
//				82, 102, 104, 110, 32, 77, 24, 34, 118, 181,
//				51, 17, 18, 51, 12, 109, 10, 32, 77, 24,
//				34, 158, 161, 41, 97, 28, 118, 181, 5, 25,
//				1, 88
//			};
//			byte[] iV = smethod_6(Encoding.Unicode.GetBytes(string_1));
//			MemoryStream memoryStream = new MemoryStream();
//			SymmetricAlgorithm symmetricAlgorithm = smethod_12();
//			symmetricAlgorithm.Key = key;
//			symmetricAlgorithm.IV = iV;
//			CryptoStream cryptoStream = new CryptoStream(memoryStream, symmetricAlgorithm.CreateEncryptor(), CryptoStreamMode.Write);
//			cryptoStream.Write(bytes, 0, bytes.Length);
//			cryptoStream.Close();
//			return Convert.ToBase64String(memoryStream.ToArray());
//		}
//	}

//	private static bool bool_0;

//	private static Assembly assembly_0;

//	private static byte[] byte_0;

//	private static RSACryptoServiceProvider rsacryptoServiceProvider_0;

//	private static List<string> list_0;

//	private static object object_0;

//	private byte[] byte_1;

//	private static byte[] byte_2;

//	private static bool bool_1;

//	private static int int_0;

//	private static uint[] uint_0;

//	private static object object_1;

//	private byte[] byte_3;

//	private static List<int> list_1;

//	private static Dictionary<int, int> dictionary_0;

//	static ClassEaz()
//	{
//		uint_0 = new uint[64]
//		{
//			3614090360u, 3905402710u, 606105819u, 3250441966u, 4118548399u, 1200080426u, 2821735955u, 4249261313u, 1770035416u, 2336552879u,
//			4294925233u, 2304563134u, 1804603682u, 4254626195u, 2792965006u, 1236535329u, 4129170786u, 3225465664u, 643717713u, 3921069994u,
//			3593408605u, 38016083u, 3634488961u, 3889429448u, 568446438u, 3275163606u, 4107603335u, 1163531501u, 2850285829u, 4243563512u,
//			1735328473u, 2368359562u, 4294588738u, 2272392833u, 1839030562u, 4259657740u, 2763975236u, 1272893353u, 4139469664u, 3200236656u,
//			681279174u, 3936430074u, 3572445317u, 76029189u, 3654602809u, 3873151461u, 530742520u, 3299628645u, 4096336452u, 1126891415u,
//			2878612391u, 4237533241u, 1700485571u, 2399980690u, 4293915773u, 2240044497u, 1873313359u, 4264355552u, 2734768916u, 1309151649u,
//			4149444226u, 3174756917u, 718787259u, 3951481745u
//		};
//		bool_1 = false;
//		bool_0 = false;
//		dictionary_0 = null;
//		object_0 = new object();
//		assembly_0 = typeof(ClassEaz).Assembly;
//		byte_0 = new byte[0];
//		rsacryptoServiceProvider_0 = null;
//		byte_2 = new byte[0];
//		object_1 = new object();
//		list_0 = null;
//		list_1 = null;
//		int_0 = 0;
//		try
//		{
//			RSACryptoServiceProvider.UseMachineKeyStore = true;
//		}
//		catch
//		{
//		}
//	}

//	internal ClassEaz()
//	{
//	}

//	private void method_0()
//	{
//	}

//	internal static byte[] smethod_0(byte[] byte_4)
//	{
//		uint[] array = new uint[16];
//		uint num = (uint)((448 - byte_4.Length * 8 % 512 + 512) % 512);
//		if (num == 0)
//		{
//			num = 512u;
//		}
//		uint num2 = (uint)(byte_4.Length + num / 8 + 8);
//		ulong num3 = (ulong)byte_4.Length * 8uL;
//		byte[] array2 = new byte[num2];
//		for (int i = 0; i < byte_4.Length; i++)
//		{
//			array2[i] = byte_4[i];
//		}
//		array2[byte_4.Length] |= 128;
//		for (int num4 = 8; num4 > 0; num4--)
//		{
//			array2[num2 - num4] = (byte)((num3 >> (8 - num4) * 8) & 0xFF);
//		}
//		uint num5 = (uint)(array2.Length * 8) / 32u;
//		uint uint_ = 1732584193u;
//		uint uint_2 = 4023233417u;
//		uint uint_3 = 2562383102u;
//		uint uint_4 = 271733878u;
//		for (uint num6 = 0u; num6 < num5 / 16; num6++)
//		{
//			uint num7 = num6 << 6;
//			for (uint num8 = 0u; num8 < 61; num8 += 4)
//			{
//				array[num8 >> 2] = (uint)((array2[num7 + (num8 + 3)] << 24) | (array2[num7 + (num8 + 2)] << 16) | (array2[num7 + (num8 + 1)] << 8) | array2[num7 + num8]);
//			}
//			uint num9 = uint_;
//			uint num10 = uint_2;
//			uint num11 = uint_3;
//			uint num12 = uint_4;
//			smethod_1(ref uint_, uint_2, uint_3, uint_4, 0u, 7, 1u, array);
//			smethod_1(ref uint_4, uint_, uint_2, uint_3, 1u, 12, 2u, array);
//			smethod_1(ref uint_3, uint_4, uint_, uint_2, 2u, 17, 3u, array);
//			smethod_1(ref uint_2, uint_3, uint_4, uint_, 3u, 22, 4u, array);
//			smethod_1(ref uint_, uint_2, uint_3, uint_4, 4u, 7, 5u, array);
//			smethod_1(ref uint_4, uint_, uint_2, uint_3, 5u, 12, 6u, array);
//			smethod_1(ref uint_3, uint_4, uint_, uint_2, 6u, 17, 7u, array);
//			smethod_1(ref uint_2, uint_3, uint_4, uint_, 7u, 22, 8u, array);
//			smethod_1(ref uint_, uint_2, uint_3, uint_4, 8u, 7, 9u, array);
//			smethod_1(ref uint_4, uint_, uint_2, uint_3, 9u, 12, 10u, array);
//			smethod_1(ref uint_3, uint_4, uint_, uint_2, 10u, 17, 11u, array);
//			smethod_1(ref uint_2, uint_3, uint_4, uint_, 11u, 22, 12u, array);
//			smethod_1(ref uint_, uint_2, uint_3, uint_4, 12u, 7, 13u, array);
//			smethod_1(ref uint_4, uint_, uint_2, uint_3, 13u, 12, 14u, array);
//			smethod_1(ref uint_3, uint_4, uint_, uint_2, 14u, 17, 15u, array);
//			smethod_1(ref uint_2, uint_3, uint_4, uint_, 15u, 22, 16u, array);
//			smethod_2(ref uint_, uint_2, uint_3, uint_4, 1u, 5, 17u, array);
//			smethod_2(ref uint_4, uint_, uint_2, uint_3, 6u, 9, 18u, array);
//			smethod_2(ref uint_3, uint_4, uint_, uint_2, 11u, 14, 19u, array);
//			smethod_2(ref uint_2, uint_3, uint_4, uint_, 0u, 20, 20u, array);
//			smethod_2(ref uint_, uint_2, uint_3, uint_4, 5u, 5, 21u, array);
//			smethod_2(ref uint_4, uint_, uint_2, uint_3, 10u, 9, 22u, array);
//			smethod_2(ref uint_3, uint_4, uint_, uint_2, 15u, 14, 23u, array);
//			smethod_2(ref uint_2, uint_3, uint_4, uint_, 4u, 20, 24u, array);
//			smethod_2(ref uint_, uint_2, uint_3, uint_4, 9u, 5, 25u, array);
//			smethod_2(ref uint_4, uint_, uint_2, uint_3, 14u, 9, 26u, array);
//			smethod_2(ref uint_3, uint_4, uint_, uint_2, 3u, 14, 27u, array);
//			smethod_2(ref uint_2, uint_3, uint_4, uint_, 8u, 20, 28u, array);
//			smethod_2(ref uint_, uint_2, uint_3, uint_4, 13u, 5, 29u, array);
//			smethod_2(ref uint_4, uint_, uint_2, uint_3, 2u, 9, 30u, array);
//			smethod_2(ref uint_3, uint_4, uint_, uint_2, 7u, 14, 31u, array);
//			smethod_2(ref uint_2, uint_3, uint_4, uint_, 12u, 20, 32u, array);
//			smethod_3(ref uint_, uint_2, uint_3, uint_4, 5u, 4, 33u, array);
//			smethod_3(ref uint_4, uint_, uint_2, uint_3, 8u, 11, 34u, array);
//			smethod_3(ref uint_3, uint_4, uint_, uint_2, 11u, 16, 35u, array);
//			smethod_3(ref uint_2, uint_3, uint_4, uint_, 14u, 23, 36u, array);
//			smethod_3(ref uint_, uint_2, uint_3, uint_4, 1u, 4, 37u, array);
//			smethod_3(ref uint_4, uint_, uint_2, uint_3, 4u, 11, 38u, array);
//			smethod_3(ref uint_3, uint_4, uint_, uint_2, 7u, 16, 39u, array);
//			smethod_3(ref uint_2, uint_3, uint_4, uint_, 10u, 23, 40u, array);
//			smethod_3(ref uint_, uint_2, uint_3, uint_4, 13u, 4, 41u, array);
//			smethod_3(ref uint_4, uint_, uint_2, uint_3, 0u, 11, 42u, array);
//			smethod_3(ref uint_3, uint_4, uint_, uint_2, 3u, 16, 43u, array);
//			smethod_3(ref uint_2, uint_3, uint_4, uint_, 6u, 23, 44u, array);
//			smethod_3(ref uint_, uint_2, uint_3, uint_4, 9u, 4, 45u, array);
//			smethod_3(ref uint_4, uint_, uint_2, uint_3, 12u, 11, 46u, array);
//			smethod_3(ref uint_3, uint_4, uint_, uint_2, 15u, 16, 47u, array);
//			smethod_3(ref uint_2, uint_3, uint_4, uint_, 2u, 23, 48u, array);
//			smethod_4(ref uint_, uint_2, uint_3, uint_4, 0u, 6, 49u, array);
//			smethod_4(ref uint_4, uint_, uint_2, uint_3, 7u, 10, 50u, array);
//			smethod_4(ref uint_3, uint_4, uint_, uint_2, 14u, 15, 51u, array);
//			smethod_4(ref uint_2, uint_3, uint_4, uint_, 5u, 21, 52u, array);
//			smethod_4(ref uint_, uint_2, uint_3, uint_4, 12u, 6, 53u, array);
//			smethod_4(ref uint_4, uint_, uint_2, uint_3, 3u, 10, 54u, array);
//			smethod_4(ref uint_3, uint_4, uint_, uint_2, 10u, 15, 55u, array);
//			smethod_4(ref uint_2, uint_3, uint_4, uint_, 1u, 21, 56u, array);
//			smethod_4(ref uint_, uint_2, uint_3, uint_4, 8u, 6, 57u, array);
//			smethod_4(ref uint_4, uint_, uint_2, uint_3, 15u, 10, 58u, array);
//			smethod_4(ref uint_3, uint_4, uint_, uint_2, 6u, 15, 59u, array);
//			smethod_4(ref uint_2, uint_3, uint_4, uint_, 13u, 21, 60u, array);
//			smethod_4(ref uint_, uint_2, uint_3, uint_4, 4u, 6, 61u, array);
//			smethod_4(ref uint_4, uint_, uint_2, uint_3, 11u, 10, 62u, array);
//			smethod_4(ref uint_3, uint_4, uint_, uint_2, 2u, 15, 63u, array);
//			smethod_4(ref uint_2, uint_3, uint_4, uint_, 9u, 21, 64u, array);
//			uint_ += num9;
//			uint_2 += num10;
//			uint_3 += num11;
//			uint_4 += num12;
//		}
//		byte[] array3 = new byte[16];
//		Array.Copy(BitConverter.GetBytes(uint_), 0, array3, 0, 4);
//		Array.Copy(BitConverter.GetBytes(uint_2), 0, array3, 4, 4);
//		Array.Copy(BitConverter.GetBytes(uint_3), 0, array3, 8, 4);
//		Array.Copy(BitConverter.GetBytes(uint_4), 0, array3, 12, 4);
//		return array3;
//	}

//	private static void smethod_1(ref uint uint_1, uint uint_2, uint uint_3, uint uint_4, uint uint_5, ushort ushort_0, uint uint_6, uint[] uint_7)
//	{
//		uint_1 = uint_2 + smethod_5(uint_1 + ((uint_2 & uint_3) | (~uint_2 & uint_4)) + uint_7[uint_5] + uint_0[uint_6 - 1], ushort_0);
//	}

//	private static void smethod_2(ref uint uint_1, uint uint_2, uint uint_3, uint uint_4, uint uint_5, ushort ushort_0, uint uint_6, uint[] uint_7)
//	{
//		uint_1 = uint_2 + smethod_5(uint_1 + ((uint_2 & uint_4) | (uint_3 & ~uint_4)) + uint_7[uint_5] + uint_0[uint_6 - 1], ushort_0);
//	}

//	private static void smethod_3(ref uint uint_1, uint uint_2, uint uint_3, uint uint_4, uint uint_5, ushort ushort_0, uint uint_6, uint[] uint_7)
//	{
//		uint_1 = uint_2 + smethod_5(uint_1 + (uint_2 ^ uint_3 ^ uint_4) + uint_7[uint_5] + uint_0[uint_6 - 1], ushort_0);
//	}

//	private static void smethod_4(ref uint uint_1, uint uint_2, uint uint_3, uint uint_4, uint uint_5, ushort ushort_0, uint uint_6, uint[] uint_7)
//	{
//		uint_1 = uint_2 + smethod_5(uint_1 + (uint_3 ^ (uint_2 | ~uint_4)) + uint_7[uint_5] + uint_0[uint_6 - 1], ushort_0);
//	}

//	private static uint smethod_5(uint uint_1, ushort ushort_0)
//	{
//		return (uint_1 >> 32 - ushort_0) | (uint_1 << (int)ushort_0);
//	}

//	internal static byte[] smethod_6(byte[] byte_4)
//	{
//		if (!smethod_8())
//		{
//			return new MD5CryptoServiceProvider().ComputeHash(byte_4);
//		}
//		return smethod_0(byte_4);
//	}

//	private static void smethod_7()
//	{
//		try
//		{
//			RSACryptoServiceProvider.UseMachineKeyStore = true;
//		}
//		catch
//		{
//		}
//	}

//	internal static bool smethod_8()
//	{
//		if (!bool_1)
//		{
//			smethod_11();
//			bool_1 = true;
//		}
//		return bool_0;
//	}

//	internal byte[] method_1()
//	{
//		_ = "YnZFIzAPIxXKLY4KMtfmz".Length;
//		return new byte[2] { 1, 2 };
//	}

//	internal byte[] method_2()
//	{
//		_ = "jD9WwhTy18l1pDZ".Length;
//		return new byte[2] { 1, 2 };
//	}

//	internal byte[] method_3()
//	{
//		_ = "c6T6YjTs1vOa5ym".Length;
//		return new byte[2] { 1, 2 };
//	}

//	internal byte[] method_4()
//	{
//		_ = "sIa2AJfLKqs0X9C2hgV".Length;
//		return new byte[2] { 1, 2 };
//	}

//	public static void smethod_9(RuntimeTypeHandle runtimeTypeHandle_0)
//	{
//		try
//		{
//			Type typeFromHandle = Type.GetTypeFromHandle(runtimeTypeHandle_0);
//			if (dictionary_0 == null)
//			{
//				lock (object_0)
//				{
//					Dictionary<int, int> dictionary = new Dictionary<int, int>();
//					BinaryReader binaryReader = new BinaryReader(typeof(ClassEaz).Assembly.GetManifestResourceStream("Oh77X5dn4Zs6h37j0u.dpGB9o9xW8QN7061pY"));
//					binaryReader.BaseStream.Position = 0L;
//					byte[] array = binaryReader.ReadBytes((int)binaryReader.BaseStream.Length);
//					binaryReader.Close();
//					if (array.Length != 0)
//					{
//						int num = array.Length % 4;
//						int num2 = array.Length / 4;
//						byte[] array2 = new byte[array.Length];
//						uint num3 = 0u;
//						uint num4 = 0u;
//						if (num > 0)
//						{
//							num2++;
//						}
//						uint num5 = 0u;
//						for (int i = 0; i < num2; i++)
//						{
//							int num6 = i * 4;
//							uint num7 = 255u;
//							int num8 = 0;
//							if (i == num2 - 1 && num > 0)
//							{
//								num4 = 0u;
//								for (int j = 0; j < num; j++)
//								{
//									if (j > 0)
//									{
//										num4 <<= 8;
//									}
//									num4 |= array[^(1 + j)];
//								}
//							}
//							else
//							{
//								num5 = (uint)num6;
//								num4 = (uint)((array[num5 + 3] << 24) | (array[num5 + 2] << 16) | (array[num5 + 1] << 8) | array[num5]);
//							}
//							num3 = num3;
//							num3 = num3;
//							if (i == num2 - 1 && num > 0)
//							{
//								uint num9 = num3 ^ num4;
//								for (int k = 0; k < num; k++)
//								{
//									if (k > 0)
//									{
//										num7 <<= 8;
//										num8 += 8;
//									}
//									array2[num6 + k] = (byte)((num9 & num7) >> num8);
//								}
//							}
//							else
//							{
//								uint num10 = num3 ^ num4;
//								array2[num6] = (byte)(num10 & 0xFF);
//								array2[num6 + 1] = (byte)((num10 & 0xFF00) >> 8);
//								array2[num6 + 2] = (byte)((num10 & 0xFF0000) >> 16);
//								array2[num6 + 3] = (byte)((num10 & 0xFF000000u) >> 24);
//							}
//						}
//						array = array2;
//						array2 = null;
//						int num11 = array.Length / 8;
//						Class15 @class = new Class15(new MemoryStream(array));
//						for (int l = 0; l < num11; l++)
//						{
//							int key = @class.method_3();
//							int value = @class.method_3();
//							dictionary.Add(key, value);
//						}
//						@class.method_4();
//					}
//					dictionary_0 = dictionary;
//				}
//			}
//			FieldInfo[] fields = typeFromHandle.GetFields(BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.GetField);
//			FieldInfo[] array3 = fields;
//			foreach (FieldInfo fieldInfo in array3)
//			{
//				int metadataToken = fieldInfo.MetadataToken;
//				int num12 = dictionary_0[metadataToken];
//				bool flag = (num12 & 0x40000000) > 0;
//				num12 &= 0x3FFFFFFF;
//				MethodInfo methodInfo = (MethodInfo)typeof(ClassEaz).Module.ResolveMethod(num12, typeFromHandle.GetGenericArguments(), new Type[0]);
//				if (methodInfo.IsStatic)
//				{
//					fieldInfo.SetValue(null, Delegate.CreateDelegate(fieldInfo.FieldType, methodInfo));
//					continue;
//				}
//				ParameterInfo[] parameters = methodInfo.GetParameters();
//				int num13 = parameters.Length + 1;
//				Type[] array4 = new Type[num13];
//				if (methodInfo.DeclaringType.IsValueType)
//				{
//					array4[0] = methodInfo.DeclaringType.MakeByRefType();
//				}
//				else
//				{
//					array4[0] = typeof(object);
//				}
//				for (int n = 0; n < parameters.Length; n++)
//				{
//					array4[n + 1] = parameters[n].ParameterType;
//				}
//				DynamicMethod dynamicMethod = new DynamicMethod(string.Empty, methodInfo.ReturnType, array4, typeFromHandle, skipVisibility: true);
//				ILGenerator iLGenerator = dynamicMethod.GetILGenerator();
//				for (int num14 = 0; num14 < num13; num14++)
//				{
//					switch (num14)
//					{
//					default:
//						iLGenerator.Emit(OpCodes.Ldarg_S, num14);
//						break;
//					case 0:
//						iLGenerator.Emit(OpCodes.Ldarg_0);
//						break;
//					case 1:
//						iLGenerator.Emit(OpCodes.Ldarg_1);
//						break;
//					case 2:
//						iLGenerator.Emit(OpCodes.Ldarg_2);
//						break;
//					case 3:
//						iLGenerator.Emit(OpCodes.Ldarg_3);
//						break;
//					}
//				}
//				iLGenerator.Emit(OpCodes.Tailcall);
//				iLGenerator.Emit(flag ? OpCodes.Callvirt : OpCodes.Call, methodInfo);
//				iLGenerator.Emit(OpCodes.Ret);
//				fieldInfo.SetValue(null, dynamicMethod.CreateDelegate(typeFromHandle));
//			}
//		}
//		catch (Exception ex)
//		{
//			throw ex;
//		}
//	}

//	private static int smethod_10()
//	{
//		return 5;
//	}

//	internal static void smethod_11()
//	{
//		try
//		{
//			new MD5CryptoServiceProvider();
//		}
//		catch
//		{
//			bool_0 = true;
//			return;
//		}
//		try
//		{
//			bool_0 = CryptoConfig.AllowOnlyFipsAlgorithms;
//		}
//		catch
//		{
//		}
//	}

//	internal static SymmetricAlgorithm smethod_12()
//	{
//		SymmetricAlgorithm symmetricAlgorithm = null;
//		if (smethod_8())
//		{
//			return new AesCryptoServiceProvider();
//		}
//		try
//		{
//			return new RijndaelManaged();
//		}
//		catch
//		{
//			return new AesCryptoServiceProvider();
//		}
//	}

//	private byte[] method_5()
//	{
//		_ = "KXPTDhJU2FYfzjlrSlub".Length;
//		return new byte[2] { 1, 2 };
//	}

//	private byte[] method_6()
//	{
//		_ = "sVssJjGuIIQS8xviguOq1h".Length;
//		return new byte[2] { 1, 2 };
//	}

//	internal static void smethod_13(HashAlgorithm hashAlgorithm_0, Stream stream_0, uint uint_1, byte[] byte_4)
//	{
//		while (uint_1 != 0)
//		{
//			int num = ((uint_1 > (uint)byte_4.Length) ? byte_4.Length : ((int)uint_1));
//			stream_0.Read(byte_4, 0, num);
//			smethod_14(hashAlgorithm_0, byte_4, 0, num);
//			uint_1 -= (uint)num;
//		}
//	}

//	internal static void smethod_14(HashAlgorithm hashAlgorithm_0, byte[] byte_4, int int_1, int int_2)
//	{
//		hashAlgorithm_0.TransformBlock(byte_4, int_1, int_2, byte_4, int_1);
//	}

//	internal static uint smethod_15(uint uint_1, int int_1, long long_0, BinaryReader binaryReader_0)
//	{
//		int num = 0;
//		uint num3;
//		uint num4;
//		while (true)
//		{
//			if (num < int_1)
//			{
//				binaryReader_0.BaseStream.Position = long_0 + (num * 40 + 8);
//				uint num2 = binaryReader_0.ReadUInt32();
//				num3 = binaryReader_0.ReadUInt32();
//				binaryReader_0.ReadUInt32();
//				num4 = binaryReader_0.ReadUInt32();
//				if (num3 <= uint_1 && uint_1 < num3 + num2)
//				{
//					break;
//				}
//				num++;
//				continue;
//			}
//			return 0u;
//		}
//		return num4 + uint_1 - num3;
//	}

//	private static Stream smethod_16()
//	{
//		return new MemoryStream();
//	}

//	private static byte[] smethod_17(string string_0)
//	{
//		using FileStream fileStream = new FileStream(string_0, FileMode.Open, FileAccess.Read, FileShare.Read);
//		int num = 0;
//		int num2 = (int)fileStream.Length;
//		byte[] array = new byte[num2];
//		while (num2 > 0)
//		{
//			int num3 = fileStream.Read(array, num, num2);
//			num += num3;
//			num2 -= num3;
//		}
//		return array;
//	}

//	internal static object smethod_18(Assembly assembly_1)
//	{
//		try
//		{
//			if (File.Exists(assembly_1.Location))
//			{
//				return assembly_1.Location;
//			}
//		}
//		catch
//		{
//		}
//		try
//		{
//			if (File.Exists(assembly_1.GetName().CodeBase.ToString().Replace("file:///", "")))
//			{
//				return assembly_1.GetName().CodeBase.ToString().Replace("file:///", "");
//			}
//		}
//		catch
//		{
//		}
//		try
//		{
//			if (File.Exists(assembly_1.GetType().GetProperty("Location").GetValue(assembly_1, new object[0])
//				.ToString()))
//			{
//				return assembly_1.GetType().GetProperty("Location").GetValue(assembly_1, new object[0])
//					.ToString();
//			}
//		}
//		catch
//		{
//		}
//		return "";
//	}

//	private static byte[] smethod_19(Stream stream_0)
//	{
//		return ((MemoryStream)stream_0).ToArray();
//	}

//	internal byte[] method_7()
//	{
//		_ = "7Dku7IM1vzJv1gvFKR2bl9".Length;
//		return new byte[2] { 1, 2 };
//	}

//	internal byte[] method_8()
//	{
//		_ = "K6bRyOVuB50QnRxG".Length;
//		return new byte[2] { 1, 2 };
//	}

//	private static void smethod_20(Stream stream_0)
//	{
//		using BinaryReader binaryReader = new BinaryReader(stream_0);
//		binaryReader.BaseStream.Position = 0L;
//		byte[] byte_ = binaryReader.ReadBytes((int)binaryReader.BaseStream.Length);
//		byte[] array = new byte[32];
//		array[0] = 134;
//		array[0] = 130;
//		array[0] = 32;
//		array[0] = 166;
//		array[0] = 137;
//		array[0] = 228;
//		array[1] = 97;
//		array[1] = 69;
//		array[1] = 61;
//		array[2] = 101;
//		array[2] = 94;
//		array[2] = 102;
//		array[2] = 28;
//		array[3] = 134;
//		array[3] = 90;
//		array[3] = 185;
//		array[3] = 225;
//		array[4] = 206;
//		array[4] = 100;
//		array[4] = 74;
//		array[4] = 148;
//		array[5] = 120;
//		array[5] = 130;
//		array[5] = 240;
//		array[6] = 90;
//		array[6] = 154;
//		array[6] = 153;
//		array[7] = 138;
//		array[7] = 132;
//		array[7] = 237;
//		array[8] = 109;
//		array[8] = 97;
//		array[8] = 164;
//		array[8] = 102;
//		array[8] = 105;
//		array[8] = 108;
//		array[9] = 109;
//		array[9] = 131;
//		array[9] = 150;
//		array[10] = 160;
//		array[10] = 157;
//		array[10] = 89;
//		array[10] = 155;
//		array[10] = 132;
//		array[10] = 86;
//		array[11] = 136;
//		array[11] = 34;
//		array[11] = 55;
//		array[11] = 36;
//		array[11] = 91;
//		array[12] = 146;
//		array[12] = 193;
//		array[12] = 24;
//		array[12] = 7;
//		array[13] = 147;
//		array[13] = 89;
//		array[13] = 190;
//		array[14] = 101;
//		array[14] = 143;
//		array[14] = 228;
//		array[15] = 88;
//		array[15] = 217;
//		array[15] = 212;
//		array[16] = 113;
//		array[16] = 123;
//		array[16] = 21;
//		array[17] = 204;
//		array[17] = 32;
//		array[17] = 74;
//		array[17] = 127;
//		array[17] = 15;
//		array[18] = 178;
//		array[18] = 98;
//		array[18] = 150;
//		array[19] = 151;
//		array[19] = 86;
//		array[19] = 85;
//		array[19] = 14;
//		array[20] = 186;
//		array[20] = 84;
//		array[20] = 111;
//		array[20] = 66;
//		array[21] = 109;
//		array[21] = 171;
//		array[21] = 91;
//		array[21] = 26;
//		array[22] = 122;
//		array[22] = 71;
//		array[22] = 126;
//		array[22] = 169;
//		array[22] = 229;
//		array[23] = 100;
//		array[23] = 115;
//		array[23] = 110;
//		array[23] = 155;
//		array[23] = 202;
//		array[24] = 71;
//		array[24] = 164;
//		array[24] = 124;
//		array[24] = 128;
//		array[25] = 118;
//		array[25] = 136;
//		array[25] = 140;
//		array[25] = 129;
//		array[25] = 8;
//		array[26] = 90;
//		array[26] = 70;
//		array[26] = 251;
//		array[27] = 68;
//		array[27] = 119;
//		array[27] = 134;
//		array[27] = 112;
//		array[27] = 91;
//		array[27] = 55;
//		array[28] = 109;
//		array[28] = 97;
//		array[28] = 121;
//		array[28] = 198;
//		array[28] = 206;
//		array[29] = 90;
//		array[29] = 154;
//		array[29] = 117;
//		array[29] = 96;
//		array[29] = 173;
//		array[29] = 153;
//		array[30] = 84;
//		array[30] = 232;
//		array[30] = 216;
//		array[31] = 156;
//		array[31] = 117;
//		array[31] = 142;
//		array[31] = 152;
//		array[31] = 19;
//		array[31] = 179;
//		byte[] array2 = new byte[16];
//		array2[0] = 151;
//		array2[0] = 107;
//		array2[0] = 253;
//		array2[1] = 164;
//		array2[1] = 101;
//		array2[1] = 117;
//		array2[1] = 157;
//		array2[1] = 7;
//		array2[2] = 164;
//		array2[2] = 100;
//		array2[2] = 121;
//		array2[2] = 128;
//		array2[2] = 8;
//		array2[3] = 183;
//		array2[3] = 136;
//		array2[3] = 116;
//		array2[3] = 175;
//		array2[4] = 216;
//		array2[4] = 169;
//		array2[4] = 136;
//		array2[4] = 241;
//		array2[5] = 65;
//		array2[5] = 125;
//		array2[5] = 235;
//		array2[6] = 115;
//		array2[6] = 115;
//		array2[6] = 158;
//		array2[6] = 140;
//		array2[6] = 124;
//		array2[7] = 142;
//		array2[7] = 167;
//		array2[7] = 56;
//		array2[7] = 103;
//		array2[7] = 110;
//		array2[7] = 148;
//		array2[8] = 101;
//		array2[8] = 127;
//		array2[8] = 147;
//		array2[9] = 153;
//		array2[9] = 115;
//		array2[9] = 176;
//		array2[9] = 82;
//		array2[10] = 85;
//		array2[10] = 123;
//		array2[10] = 129;
//		array2[11] = 136;
//		array2[11] = 158;
//		array2[11] = 161;
//		array2[11] = 149;
//		array2[11] = 123;
//		array2[11] = 86;
//		array2[12] = 86;
//		array2[12] = 84;
//		array2[12] = 111;
//		array2[12] = 142;
//		array2[12] = 231;
//		array2[13] = 120;
//		array2[13] = 132;
//		array2[13] = 185;
//		array2[13] = 123;
//		array2[13] = 250;
//		array2[14] = 144;
//		array2[14] = 95;
//		array2[14] = 155;
//		array2[14] = 90;
//		array2[15] = 84;
//		array2[15] = 83;
//		array2[15] = 26;
//		byte[] byte_2 = array2;
//		if (assembly_0.EntryPoint == null)
//		{
//			int_0 = 80;
//		}
//		ClassEaz.byte_2 = new ClassEaz(array, byte_2).method_9(byte_);
//	}

//	internal static string decryptString(int int_1)
//	{
//		if (byte_2.Length == 0)
//		{
//			list_0 = new List<string>();
//			list_1 = new List<int>();
//			smethod_20(typeof(ClassEaz).GetTypeInfo().Assembly.GetManifestResourceStream("HJTFuVsKr9lCPPPbs2.M1sR8x24cdq9WuWfWw"));
//		}
//		lock (object_1)
//		{
//			int num = BitConverter.ToInt32(byte_2, int_1);
//			if (num < list_1.Count && list_1[num] == int_1)
//			{
//				return list_0[num];
//			}
//			try
//			{
//				byte[] array = new byte[num];
//				Array.Copy(byte_2, int_1 + 4, array, 0, num);
//				string text = Encoding.Unicode.GetString(array, 0, array.Length);
//				list_0.Add(text);
//				list_1.Add(int_1);
//				Array.Copy(BitConverter.GetBytes(list_0.Count - 1), 0, byte_2, int_1, 4);
//				return text;
//			}
//			catch
//			{
//			}
//		}
//		return "";
//	}

//	private ClassEaz(byte[] byte_4, byte[] byte_5)
//	{
//		byte_1 = byte_4;
//		byte_3 = byte_5;
//	}

//	private byte[] method_9(byte[] byte_4)
//	{
//		if (byte_4.Length == 0)
//		{
//			return new byte[0];
//		}
//		int num = byte_4.Length % 4;
//		int num2 = byte_4.Length / 4;
//		byte[] array = new byte[byte_4.Length];
//		int num3 = byte_1.Length / 4;
//		uint num4 = 0u;
//		uint num5 = 0u;
//		uint num6 = 0u;
//		if (num > 0)
//		{
//			num2++;
//		}
//		uint num7 = 0u;
//		for (int i = 0; i < num2; i++)
//		{
//			int num8 = i % num3;
//			int num9 = i * 4;
//			num7 = (uint)(num8 * 4);
//			num5 = (uint)((byte_1[num7 + 3] << 24) | (byte_1[num7 + 2] << 16) | (byte_1[num7 + 1] << 8) | byte_1[num7]);
//			if (i == num2 - 1 && num > 0)
//			{
//				num6 = 0u;
//				uint num10 = 255u;
//				int num11 = 0;
//				for (int j = 0; j < num; j++)
//				{
//					if (j > 0)
//					{
//						num6 <<= 8;
//					}
//					num6 |= byte_4[^(1 + j)];
//				}
//				num4 += num5;
//				num4 += method_10(num4);
//				uint num12 = num4 ^ num6;
//				for (int k = 0; k < num; k++)
//				{
//					if (k > 0)
//					{
//						num10 <<= 8;
//						num11 += 8;
//					}
//					array[num9 + k] = (byte)((num12 & num10) >> num11);
//				}
//			}
//			else
//			{
//				num7 = (uint)num9;
//				num6 = (uint)((byte_4[num7 + 3] << 24) | (byte_4[num7 + 2] << 16) | (byte_4[num7 + 1] << 8) | byte_4[num7]);
//				num4 += num5;
//				num4 += method_10(num4);
//				uint num13 = num4 ^ num6;
//				array[num9] = (byte)(num13 & 0xFF);
//				array[num9 + 1] = (byte)((num13 & 0xFF00) >> 8);
//				array[num9 + 2] = (byte)((num13 & 0xFF0000) >> 16);
//				array[num9 + 3] = (byte)((num13 & 0xFF000000u) >> 24);
//			}
//		}
//		return array;
//	}

//	private uint method_10(uint uint_1)
//	{
//		uint num = uint_1;
//		num ^= num << 3;
//		num += 3302414041u;
//		num ^= num << 11;
//		num += 2323220752u;
//		num ^= num >> 27;
//		num += 1568112929;
//		return 319228767 - num;
//	}

//	internal static string smethod_22(string string_0)
//	{
//		"SkyNk14jdvYxmqS2ARDWFv".Trim();
//		byte[] array = Convert.FromBase64String(string_0);
//		return Encoding.Unicode.GetString(array, 0, array.Length);
//	}

//	private static byte[] smethod_23(byte[] byte_4)
//	{
//		return new ClassEaz(new byte[32]
//		{
//			123, 5, 74, 12, 244, 156, 221, 154, 121, 221,
//			183, 41, 121, 65, 9, 43, 67, 81, 23, 43,
//			74, 63, 64, 23, 95, 185, 226, 244, 45, 194,
//			211, 43
//		}, new byte[16]
//		{
//			117, 254, 41, 121, 65, 52, 9, 43, 221, 154,
//			12, 54, 68, 241, 68, 66
//		}).method_9(byte_4);
//	}

//	private byte[] method_11()
//	{
//		return null;
//	}

//	private byte[] method_12()
//	{
//		return null;
//	}

//	internal static bool smethod_24()
//	{
//		return true;
//	}

//	internal static object smethod_25()
//	{
//		return null;
//	}
//}
