using System;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class SKMeshBufferTests : SKTest
{
	[Fact]
	public void can_create_vertex_buffer()
	{
		//Arrange
		var vertices = new float[] { 0, 0, 100, 0, 50, 100 };
		var data = MemoryMarshal.AsBytes(vertices.AsSpan());

		//Act
		using var vb = SKMeshVertexBuffer.Create(data);

		//Assert
		vb.Should().NotBeNull();
		vb.Size.Should().Be(vertices.Length * sizeof(float));
	}

	[Fact]
	public void can_create_zero_initialized_vertex_buffer()
	{
		//Act
		using var vb = SKMeshVertexBuffer.Create(24);

		//Assert
		vb.Should().NotBeNull();
		vb.Size.Should().Be(24);
	}

	[Fact]
	public void can_create_index_buffer()
	{
		//Arrange
		var indices = new ushort[] { 0, 1, 2 };
		var data = MemoryMarshal.AsBytes(indices.AsSpan());

		//Act
		using var ib = SKMeshIndexBuffer.Create(data);

		//Assert
		ib.Should().NotBeNull();
		ib.Size.Should().Be(indices.Length * sizeof(ushort));
	}

	[Fact]
	public void buffer_creation_validates_arguments()
	{
		//Act + Assert
		FluentActions.Invoking(() => SKMeshVertexBuffer.Create(ReadOnlySpan<byte>.Empty)).Should().ThrowExactly<ArgumentException>();
		FluentActions.Invoking(() => SKMeshVertexBuffer.Create(IntPtr.Zero, 8)).Should().ThrowExactly<ArgumentNullException>();
		FluentActions.Invoking(() => SKMeshVertexBuffer.Create((IntPtr)1, 0)).Should().ThrowExactly<ArgumentOutOfRangeException>();
		FluentActions.Invoking(() => SKMeshVertexBuffer.Create((IntPtr)1, -4)).Should().ThrowExactly<ArgumentOutOfRangeException>();
		FluentActions.Invoking(() => SKMeshVertexBuffer.Create(0)).Should().ThrowExactly<ArgumentOutOfRangeException>();
		FluentActions.Invoking(() => SKMeshVertexBuffer.Create(-1)).Should().ThrowExactly<ArgumentOutOfRangeException>();

		FluentActions.Invoking(() => SKMeshIndexBuffer.Create(ReadOnlySpan<byte>.Empty)).Should().ThrowExactly<ArgumentException>();
		FluentActions.Invoking(() => SKMeshIndexBuffer.Create(IntPtr.Zero, 8)).Should().ThrowExactly<ArgumentNullException>();
		FluentActions.Invoking(() => SKMeshIndexBuffer.Create((IntPtr)1, 0)).Should().ThrowExactly<ArgumentOutOfRangeException>();
		FluentActions.Invoking(() => SKMeshIndexBuffer.Create((IntPtr)1, -4)).Should().ThrowExactly<ArgumentOutOfRangeException>();
		FluentActions.Invoking(() => SKMeshIndexBuffer.Create(0)).Should().ThrowExactly<ArgumentOutOfRangeException>();
		FluentActions.Invoking(() => SKMeshIndexBuffer.Create(-1)).Should().ThrowExactly<ArgumentOutOfRangeException>();

		using var vb = SKMeshVertexBuffer.Create(4);

		using var ib = SKMeshIndexBuffer.Create(4);
	}

	[Fact]
	public void can_copy_and_update_cpu_buffers()
	{
		//Arrange
		var vertices = new float[] { 0, 0, 100, 0, 50, 100 };
		//Act
		using var vb = SKMeshVertexBuffer.Create(MemoryMarshal.AsBytes(vertices.AsSpan()));
		//Act + Assert
		vb.Should().NotBeNull();

		using var vbCopy = vb.Copy();
		vbCopy.Should().NotBeNull();
		vbCopy.Size.Should().Be(vb.Size);

		var updatedVertex = new float[] { 25, 75 };
		vbCopy.Update(MemoryMarshal.AsBytes(updatedVertex.AsSpan()), 16).Should().BeTrue();
		vbCopy.Update(MemoryMarshal.AsBytes(updatedVertex.AsSpan()), 2).Should().BeFalse(); // unaligned offset

		var indices = new ushort[] { 0, 1, 2, 0 };
		using var ib = SKMeshIndexBuffer.Create(MemoryMarshal.AsBytes(indices.AsSpan()));
		ib.Should().NotBeNull();

		using var ibCopy = ib.Copy();
		ibCopy.Should().NotBeNull();
		ibCopy.Size.Should().Be(ib.Size);
		ibCopy.Update(MemoryMarshal.AsBytes(new ushort[] { 2, 3 }.AsSpan()), 4).Should().BeTrue();
	}
}
