using System;
using System.IO;
using System.Text;

namespace Common;

public abstract class UnmanagedDisposable : ManagedDisposable
{
	protected override void DisposeManaged()
	{
	}

	protected abstract void DisposeUnmanaged();

	protected sealed override void CallDisposeMethods(bool Disposing)
	{
		base.CallDisposeMethods(Disposing);
		DisposeUnmanaged();
		if (Disposing)
		{
			GC.SuppressFinalize(this);
		}
	}

	~UnmanagedDisposable()
	{
		try
		{
			Dispose(Disposing: false);
		}
		catch (Exception ex)
		{
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(23, 2, stringBuilder2);
				handler.AppendFormatted(DateTime.Now);
				handler.AppendLiteral(" - Exception in type '");
				handler.AppendFormatted(GetType());
				handler.AppendLiteral("'");
				stringBuilder2.AppendLine(ref handler);
				stringBuilder.Append(ex.StackTrace);
				stringBuilder.Append(ex.Message);
				Exception innerException = ex.InnerException;
				while (innerException != null)
				{
					stringBuilder.Append(innerException.Message);
					innerException = innerException.InnerException;
				}
				File.AppendAllText("FinalizerException.txt", stringBuilder.ToString());
			}
			catch
			{
			}
		}
	}
}
