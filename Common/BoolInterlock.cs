using System.Threading;

namespace Common;

public class BoolInterlock
{
	private static class Class0
	{
	}

	private int pTyxAsGar;

	public bool IsUnlocked => pTyxAsGar == 0;

	public bool IsLocked => pTyxAsGar == 1;

	public bool Enter()
	{
		return Interlocked.Exchange(ref pTyxAsGar, 1) == 0;
	}

	public void Exit()
	{
		pTyxAsGar = 0;
	}
}
