using System;
using System.Runtime.ExceptionServices;
using CodeBrix.GraphicsCore.Skia;

namespace CodeBrix.GraphicsCore.Android;

/// <summary>
/// Skia's way to the application's Vulkan function lookup. An exception must not get into native code: it is kept, Skia
/// gets no function, and the caller gets the exception once Skia has returned. Skia then makes no context, because it
/// checks that it has every function it needs.
/// </summary>
/// <remarks>
/// It does not check the first two that it calls (skgpu::MakeInterface): without them it would end the process. So they are
/// looked up here, before Skia is called.
/// </remarks>
internal sealed class VulkanLookup (GfxGpuVkGetProcedureAddressDelegate lookup)
{
	private const string InstanceVersion = "vkEnumerateInstanceVersion";
	private const string DeviceProperties = "vkGetPhysicalDeviceProperties";

	private IntPtr instanceVersion;
	private IntPtr deviceProperties;
	private ExceptionDispatchInfo failure;

	/// <summary>Looks up what Skia calls unchecked. An exception of the lookup goes to the caller.</summary>
	/// <param name="instance">The Vulkan instance.</param>
	/// <returns>False when the lookup does not have the functions.</returns>
	internal bool Prepare (IntPtr instance)
	{
		instanceVersion = lookup (InstanceVersion, IntPtr.Zero, IntPtr.Zero);
		if (instanceVersion == IntPtr.Zero)
			return false;
		deviceProperties = lookup (DeviceProperties, instance, IntPtr.Zero);
		return deviceProperties != IntPtr.Zero;
	}

	/// <summary>The lookup that Skia gets. It never throws.</summary>
	/// <param name="name">The name of the function.</param>
	/// <param name="instance">The Vulkan instance, or zero.</param>
	/// <param name="device">The Vulkan device, or zero.</param>
	/// <returns>The function, or zero.</returns>
	internal IntPtr Resolve (string name, IntPtr instance, IntPtr device)
	{
		if (name == InstanceVersion)
			return instanceVersion;
		if (name == DeviceProperties)
			return deviceProperties;
		if (failure != null)
			return IntPtr.Zero;
		try {
			return lookup (name, instance, device);
		} catch (Exception exception) {
			failure = ExceptionDispatchInfo.Capture (exception);
			return IntPtr.Zero;
		}
	}

	/// <summary>Throws the first exception of the lookup, if there was one.</summary>
	internal void ThrowFailure () => failure?.Throw ();
}
