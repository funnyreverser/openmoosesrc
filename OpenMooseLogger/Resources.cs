using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace OpenMooseLogger;

[CompilerGenerated]
[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "16.0.0.0")]
[DebuggerNonUserCode]
internal class Resources
{
	private static ResourceManager resourceManager_0;

	private static CultureInfo cultureInfo_0;

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static ResourceManager ResourceManager
	{
		get
		{
			if (resourceManager_0 == null)
			{
				resourceManager_0 = new ResourceManager("OpenMooseLogger.Resources", typeof(Resources).Assembly);
			}
			return resourceManager_0;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static CultureInfo Culture
	{
		get
		{
			return cultureInfo_0;
		}
		set
		{
			cultureInfo_0 = value;
		}
	}

	internal static byte[] cemsbl => (byte[])ResourceManager.GetObject("cemsbl", cultureInfo_0);

	internal static byte[] chineseSBL320 => (byte[])ResourceManager.GetObject("chineseSBL320", cultureInfo_0);

	internal static byte[] ecmsbl => (byte[])ResourceManager.GetObject("ecmsbl", cultureInfo_0);

	internal static byte[] ecmsbl2 => (byte[])ResourceManager.GetObject("ecmsbl2", cultureInfo_0);

	internal Resources()
	{
	}
}
