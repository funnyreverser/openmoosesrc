using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Common;
using Microsoft.Win32;

namespace SAE.J2534;

public class APIFactory : ManagedDisposable
{
	private static Dictionary<string, API> dictionary_0 = new Dictionary<string, API>();

	public static API GetAPI(string Filename)
	{
		lock (dictionary_0)
		{
			if (!dictionary_0.ContainsKey(Filename))
			{
				if (!File.Exists(Filename))
				{
					throw new DllNotFoundException("DLL Not Found! " + Filename);
				}
				API aPI = new API(Filename);
				if (aPI.method_1().method_0() != (Enum1)4095 && aPI.method_1().method_0() != (Enum1)16383 && aPI.method_1().method_0() != (Enum1)1048575)
				{
					aPI.Dispose();
					throw new MissingMemberException("No compatible export signature was found in DLL " + Filename);
				}
				aPI.OnDisposing += delegate
				{
					dictionary_0.Remove(Filename);
				};
				dictionary_0.Add(Filename, aPI);
			}
			return dictionary_0[Filename];
		}
	}

	public static IEnumerable<APIInfo> smethod_0()
	{
		Dictionary<string, string> protocols = new Dictionary<string, string>
		{
			{
                "CAN",
                "CAN Bus"
            },
			{
                "ISO15765",
                "ISO15765"
			},
			{
                "J1850PWM",
                "J1850PWM"
			},
			{
                "J1850VPW",
                "J1850VPW"
			},
			{
                "ISO9141",
                "ISO9141"
			},
			{
                "ISO14230",
                "ISO14230"
			},
			{
                "SCI_A_ENGINE",
                "SCI-A Engine"
			},
			{
                "SCI_A_TRANS",
                "SCI-A Transmission"
			},
			{
                "SCI_B_ENGINE",
                "SCI-B Engine"
			},
			{
                "SCI_B_TRANS",
                "SCI-B Transmission"
			}
		};
		RegistryKey RootKey = Registry.LocalMachine.OpenSubKey("Software\\PassThruSupport.04.04", writable: false);
		if (RootKey == null)
		{
			RootKey = Registry.LocalMachine.OpenSubKey("Software\\Wow6432Node\\PassThruSupport.04.04", writable: false);
		}
		if (RootKey == null)
		{
			yield break;
		}
		string[] subKeyNames = RootKey.GetSubKeyNames();
		string[] array = subKeyNames;
		string[] array2 = array;
		foreach (string name in array2)
		{
			RegistryKey registryKey = RootKey.OpenSubKey(name);
			if (registryKey == null)
			{
				continue;
			}
			StringBuilder stringBuilder = new StringBuilder();
			string value = (string)registryKey.GetValue("Vendor", "");
			if (!string.IsNullOrWhiteSpace(value))
			{
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder3 = stringBuilder2;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(8, 1, stringBuilder2);
				handler.AppendLiteral("Vendor: ");
				handler.AppendFormatted(value);
				stringBuilder3.AppendLine(ref handler);
			}
			string value2 = (string)registryKey.GetValue("ConfigApplication", "");
			if (!string.IsNullOrWhiteSpace(value2))
			{
				StringBuilder stringBuilder4 = stringBuilder;
				StringBuilder stringBuilder5 = stringBuilder4;
				StringBuilder.AppendInterpolatedStringHandler handler2 = new StringBuilder.AppendInterpolatedStringHandler(27, 1, stringBuilder4);
				handler2.AppendLiteral("Configuration Application: ");
				handler2.AppendFormatted(value2);
				stringBuilder5.AppendLine(ref handler2);
			}
			foreach (KeyValuePair<string, string> item in protocols)
			{
				if ((int)registryKey.GetValue(item.Key, 0) != 0)
				{
					stringBuilder.AppendLine(item.Value);
				}
			}
			yield return new APIInfo((string)registryKey.GetValue("Name", ""), (string)registryKey.GetValue("FunctionLibrary", ""), stringBuilder.ToString());
		}
	}

	public static void StaticDispose()
	{
		API[] array = dictionary_0.Values.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Dispose();
		}
	}

	protected override void DisposeManaged()
	{
		StaticDispose();
	}
}
