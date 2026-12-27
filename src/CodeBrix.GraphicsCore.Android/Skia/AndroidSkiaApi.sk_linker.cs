using System;
using CodeBrix.GraphicsCore.Skia;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidSkiaApi
{
	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void sk_linker_keep_alive () =>
		throw NotOnAndroid.Operation ();
}
