using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
#if DEBUG
using GCHandle = CodeBrix.GraphicsCore.HarfBuzz.GCHandleProxy;
#endif

namespace CodeBrix.GraphicsCore.HarfBuzz; //was previously: HarfBuzzSharp;

/// <summary>The delegate that will be invoked when a resource is ready to be discarded.</summary>
/// <remarks />
public delegate void ReleaseDelegate ();

/// <summary>Represents a callback method that retrieves a font table blob.</summary>
/// <param name="face">The font face being queried.</param>
/// <param name="tag">The table tag to retrieve.</param>
/// <returns>A <see cref="T:CodeBrix.GraphicsCore.HarfBuzz.Blob" /> containing the table data, or <see langword="null" /> if not found.</returns>
/// <remarks />
public delegate Blob GetTableDelegate (Face face, Tag tag);

internal static unsafe partial class DelegateProxies
{
	// Application code that native code calls runs through one of the three methods below, in every callback, a new one
	// too. An exception that leaves a callback runs into the native code that called it, and that ends the process. So the
	// exception goes to the trace (CallbackFailures), and the native code gets the answer for a failure.
	// ApiTests.callbacks_let_no_exception_into_native_code checks it. The trace gets the first exception of each time the
	// application registered a delegate.

	// A delegate that was registered together with the object it is for: a face, or Unicode functions.
	private static TResult CallWithUserData<TDelegate, TUserData, TArgument, TResult> (void* user_data, TArgument argument, Func<TDelegate, TUserData, TArgument, TResult> call, TResult failure)
		where TDelegate : Delegate
	{
		try {
			GetMultiUserData<TDelegate, TUserData> ((IntPtr)user_data, out var del, out var userData, out _);
			return call (del, userData, argument);
		} catch (Exception exception) {
			CallbackFailures.Report (Get<object> ((IntPtr)user_data, out _), typeof (TDelegate).Name, exception);
			return failure;
		}
	}

	// A font function. The font comes from font_data, because fonts can share their functions.
	private static TResult CallFontFunction<TDelegate, TArgument, TResult> (void* user_data, void* font_data, TArgument argument, Func<TDelegate, FontUserData, TArgument, TResult> call, TResult failure)
		where TDelegate : Delegate
	{
		try {
			var del = GetMulti<TDelegate> ((IntPtr)user_data, out _);
			return call (del, GetMultiUserData<FontUserData> ((IntPtr)font_data, out _), argument);
		} catch (Exception exception) {
			CallbackFailures.Report (Get<object> ((IntPtr)user_data, out _), typeof (TDelegate).Name, exception);
			return failure;
		}
	}

	// The handle is freed whatever the delegate does.
	private static void Release (ReleaseDelegate del, GCHandle gch)
	{
		try {
			del?.Invoke ();
		} catch (Exception exception) {
			CallbackFailures.Report (null, nameof (ReleaseDelegate), exception);
		} finally {
			gch.Free ();
		}
	}

	private static partial void DestroyProxyImplementation (void* user_data) =>
		Release (Get<ReleaseDelegate> ((IntPtr)user_data, out var gch), gch);

	private static partial void DestroyProxyImplementationForMulti (void* user_data) =>
		Release (GetMulti<ReleaseDelegate> ((IntPtr)user_data, out var gch), gch);

	// Without a blob HarfBuzz takes the table for one the face does not have.
	private static partial IntPtr ReferenceTableProxyImplementation (IntPtr face, uint tag, void* user_data) =>
		CallWithUserData (user_data, tag,
			static (GetTableDelegate getTable, Face userData, uint t) => getTable.Invoke (userData, t)?.Handle ?? IntPtr.Zero,
			failure: IntPtr.Zero);
}
