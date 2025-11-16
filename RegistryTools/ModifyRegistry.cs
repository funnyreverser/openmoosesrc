using System;
using Microsoft.Win32;

namespace RegistryTools;

public class ModifyRegistry
{
	private bool bool_0;

	private string string_0 = "SOFTWARE\\OpenMooseLogger";

	private RegistryKey registryKey_0 = Registry.LocalMachine;

	public bool ShowError
	{
		get
		{
			return bool_0;
		}
		set
		{
			bool_0 = value;
		}
	}

	public string SubKey
	{
		get
		{
			return string_0;
		}
		set
		{
			string_0 = value;
		}
	}

	public RegistryKey BaseRegistryKey
	{
		get
		{
			return registryKey_0;
		}
		set
		{
			registryKey_0 = value;
		}
	}

	public string Read(string KeyName)
	{
		RegistryKey registryKey = registryKey_0.OpenSubKey(string_0);
		if (registryKey == null)
		{
			return null;
		}
		try
		{
			return (string)registryKey.GetValue(KeyName.ToUpper());
		}
		catch (Exception exception_)
		{
			method_0(exception_, "Reading registry " + KeyName.ToUpper());
			return null;
		}
	}

	public byte[] ReadByte(string KeyName)
	{
		RegistryKey registryKey = registryKey_0.OpenSubKey(string_0);
		if (registryKey == null)
		{
			return null;
		}
		try
		{
			return (byte[])registryKey.GetValue(KeyName.ToUpper());
		}
		catch (Exception exception_)
		{
			method_0(exception_, "Reading registry " + KeyName.ToUpper());
			return null;
		}
	}

	public bool Write(string KeyName, object Value)
	{
		if (Value == null)
		{
			return false;
		}
		try
		{
			registryKey_0.CreateSubKey(string_0).SetValue(KeyName.ToUpper(), Value);
			return true;
		}
		catch (Exception exception_)
		{
			method_0(exception_, "Writing registry " + KeyName.ToUpper());
			return false;
		}
	}

	public bool Write(string KeyName, object Value, RegistryValueKind k)
	{
		try
		{
			registryKey_0.CreateSubKey(string_0).SetValue(KeyName.ToUpper(), Value, k);
			return true;
		}
		catch (Exception exception_)
		{
			method_0(exception_, "Writing registry " + KeyName.ToUpper());
			return false;
		}
	}

	public bool DeleteKey(string KeyName)
	{
		try
		{
			RegistryKey registryKey = registryKey_0.CreateSubKey(string_0);
			if (registryKey == null)
			{
				return true;
			}
			registryKey.DeleteValue(KeyName);
			return true;
		}
		catch (Exception exception_)
		{
			method_0(exception_, "Deleting SubKey " + string_0);
			return false;
		}
	}

	public bool DeleteSubKeyTree()
	{
		try
		{
			RegistryKey registryKey = registryKey_0;
			if (registryKey.OpenSubKey(string_0) != null)
			{
				registryKey.DeleteSubKeyTree(string_0);
			}
			return true;
		}
		catch (Exception exception_)
		{
			method_0(exception_, "Deleting SubKey " + string_0);
			return false;
		}
	}

	public int SubKeyCount()
	{
		try
		{
			return registryKey_0.OpenSubKey(string_0)?.SubKeyCount ?? 0;
		}
		catch (Exception exception_)
		{
			method_0(exception_, "Retriving subkeys of " + string_0);
			return 0;
		}
	}

	public int ValueCount()
	{
		try
		{
			return registryKey_0.OpenSubKey(string_0)?.ValueCount ?? 0;
		}
		catch (Exception exception_)
		{
			method_0(exception_, "Retriving keys of " + string_0);
			return 0;
		}
	}

	private void method_0(Exception exception_0, string string_1)
	{
		if (bool_0)
		{
			Console.WriteLine(exception_0.Message);
		}
	}
}
