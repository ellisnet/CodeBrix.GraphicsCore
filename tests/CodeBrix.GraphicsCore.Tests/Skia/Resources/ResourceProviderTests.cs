using System;
using System.IO;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.Skia.Resources;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class ResourceProviderTests : GfxTest
{

	[Fact]
	public void can_create_default_data_uri()
	{
		//Act
		using var datauri = new DataUriResourceProvider();

		//Assert
		datauri.Should().NotBeNull();
	}

	[Fact]
	public void can_create_null_data_uri()
	{
		//Act
		using var datauri = new DataUriResourceProvider(null);

		//Assert
		datauri.Should().NotBeNull();
	}

	[Fact]
	public void file_resource_provider_missing_file_returns_null()
	{
		//Act
		using var rp = new FileResourceProvider(PathToImages);

		//Assert
		rp.Load("does-not-exist.png").Should().BeNull();
	}
}
