using System;
using System.Runtime.CompilerServices;
using System.Threading;

namespace Common;

public abstract class ManagedDisposable : IDisposable
{
	public delegate void OnDisposingPrototype();

	[CompilerGenerated]
	private readonly BoolInterlock boolInterlock_0 = new BoolInterlock();

	[CompilerGenerated]
	private OnDisposingPrototype onDisposingPrototype_0;

	public bool IsDisposed => method_0().IsLocked;

	public event OnDisposingPrototype OnDisposing
	{
		[CompilerGenerated]
		add
		{
			OnDisposingPrototype onDisposingPrototype = onDisposingPrototype_0;
			OnDisposingPrototype onDisposingPrototype2;
			do
			{
				onDisposingPrototype2 = onDisposingPrototype;
				OnDisposingPrototype value2 = (OnDisposingPrototype)Delegate.Combine(onDisposingPrototype2, value);
				onDisposingPrototype = Interlocked.CompareExchange(ref onDisposingPrototype_0, value2, onDisposingPrototype2);
			}
			while ((object)onDisposingPrototype != onDisposingPrototype2);
		}
		[CompilerGenerated]
		remove
		{
			OnDisposingPrototype onDisposingPrototype = onDisposingPrototype_0;
			OnDisposingPrototype onDisposingPrototype2;
			do
			{
				onDisposingPrototype2 = onDisposingPrototype;
				OnDisposingPrototype value2 = (OnDisposingPrototype)Delegate.Remove(onDisposingPrototype2, value);
				onDisposingPrototype = Interlocked.CompareExchange(ref onDisposingPrototype_0, value2, onDisposingPrototype2);
			}
			while ((object)onDisposingPrototype != onDisposingPrototype2);
		}
	}

	[SpecialName]
	[CompilerGenerated]
	private BoolInterlock method_0()
	{
		return boolInterlock_0;
	}

	protected void CheckDisposed()
	{
		if (IsDisposed)
		{
			throw new ObjectDisposedException(GetType().ToString());
		}
	}

	protected abstract void DisposeManaged();

	protected void Dispose(bool Disposing)
	{
		if (method_0().Enter())
		{
			CallDisposeMethods(Disposing);
		}
	}

	protected virtual void CallDisposeMethods(bool Disposing)
	{
		if (Disposing)
		{
			onDisposingPrototype_0?.Invoke();
			DisposeManaged();
		}
	}

	public void Dispose()
	{
		Dispose(Disposing: true);
	}
}
