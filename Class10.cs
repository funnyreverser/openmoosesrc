using System.Runtime.InteropServices;

internal static class Class10
{
	[DllImport("kernel32.dll", SetLastError = true)]
	public static extern nint LoadLibrary(string string_0);

	[DllImport("kernel32.dll", SetLastError = true)]
	public static extern nint GetProcAddress(nint intptr_0, string string_0);

	[DllImport("kernel32.dll", SetLastError = true)]
	public static extern bool FreeLibrary(nint intptr_0);
}
