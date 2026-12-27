using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.HarfBuzz;
using HB = HarfBuzzSharp;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidHarfBuzzApi
{
	// The names of the shapers, closed with a null pointer, as the C function returns them. They are never freed.
	private static readonly Lazy<IntPtr> ShaperNames = new Lazy<IntPtr> (static () => {
		using HB.Font font = new HB.Font (HB.Face.Empty);
		string[] shapers = font.SupportedShapers;
		void** names = (void**)NativeMemory.AllocZeroed ((nuint)(shapers.Length + 1), (nuint)sizeof (void*));
		for (int i = 0; i < shapers.Length; i++)
			names[i] = new NativeText (shapers[i]).Pointer;
		return (IntPtr)names;
	});

	internal override void** hb_shape_list_shapers () =>
		(void**)ShaperNames.Value;

	/// <summary>Shapes the buffer. HarfBuzzSharp does not return whether a shaper was found; without a list there always is one.</summary>
	internal override bool hb_shape_full (IntPtr font, IntPtr buffer, Feature* features, uint num_features, void** shaper_list)
	{
		List<string> shapers = null;
		if (shaper_list != null) {
			shapers = new List<string> ();
			for (void** name = shaper_list; *name != null; name++)
				shapers.Add (Marshal.PtrToStringUTF8 ((IntPtr)(*name)));
		}

		Font (font).Shape (Buffer (buffer), new ReadOnlySpan<HB.Feature> (features, checked ((int)num_features)).ToArray (), shapers);
		return true;
	}

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_shape (IntPtr font, IntPtr buffer, Feature* features, uint num_features) =>
		throw NotOnAndroid.Operation ();
}
