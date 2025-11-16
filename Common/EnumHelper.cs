using System;
using System.ComponentModel;
using System.Linq;

namespace Common;

public class EnumHelper
{
	public static string GetTypeDescription(Enum enumeration)
	{
		Type type = enumeration.GetType();
		DescriptionAttribute descriptionAttribute = (DescriptionAttribute)type.GetCustomAttributes(typeof(DescriptionAttribute), inherit: false).FirstOrDefault();
		object obj;
		if (descriptionAttribute == null)
		{
			obj = null;
		}
		else
		{
			obj = descriptionAttribute.Description;
			if (obj != null)
			{
				goto IL_0051;
			}
		}
		obj = type.ToString();
		goto IL_0051;
		IL_0051:
		return (string)obj;
	}

	public static string GetMemberDescription(Enum enumeration)
	{
		string text = enumeration.ToString();
		DescriptionAttribute descriptionAttribute = (DescriptionAttribute)enumeration.GetType().GetMember(text).First()
			.GetCustomAttributes(typeof(DescriptionAttribute), inherit: false)
			.FirstOrDefault();
		object obj;
		if (descriptionAttribute == null)
		{
			obj = null;
		}
		else
		{
			obj = descriptionAttribute.Description;
			if (obj != null)
			{
				goto IL_005c;
			}
		}
		obj = text;
		goto IL_005c;
		IL_005c:
		return (string)obj;
	}
}
