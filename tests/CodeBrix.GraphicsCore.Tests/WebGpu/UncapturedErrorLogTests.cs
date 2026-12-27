using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Tests;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.WebGpu.Native.Tests;

/// <summary>An error nobody handles, on a device without an uncaptured-error callback, is not lost.</summary>
[Collection(nameof(RunAloneCollection))]
public unsafe class UncapturedErrorLogTests
{
    private static readonly List<(LogLevel Level, string Message)> Logged = new List<(LogLevel, string)>();

    [Fact]
    public void an_error_without_a_callback_goes_to_the_log_callback()
    {
        //Arrange
        using WebGpuDevice device = CreateDevice(new WebGpuDeviceOptions());
        lock (Logged) Logged.Clear();
        WebGpu.SetLogCallback(&OnLog, null);

        //Act
        try
        {
            MakeAnError(device);
        }
        finally
        {
            WebGpu.SetLogCallback(null, null);
        }

        //Assert
        device.HasUncapturedErrorHandler.Should().BeFalse();
        lock (Logged) Logged.Should().ContainSingle(entry => entry.Level == LogLevel.Error && entry.Message.StartsWith("WebGPU Validation error that no error scope caught"));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void an_error_without_a_callback_goes_to_the_trace_when_the_log_does_not_take_it(bool hasLog)
    {
        //Arrange
        using WebGpuDevice device = CreateDevice(new WebGpuDeviceOptions());
        LineListener listener = new LineListener();
        Trace.Listeners.Add(listener);
        if (hasLog) WebGpu.SetLogCallback(&OnLog, null);
        WebGpu.SetLogLevel(LogLevel.Off);

        //Act
        try
        {
            MakeAnError(device);
        }
        finally
        {
            WebGpu.SetLogCallback(null, null);
            WebGpu.SetLogLevel(LogLevel.Warn);
            Trace.Listeners.Remove(listener);
        }

        //Assert
        listener.Lines.Should().ContainSingle(line => line.StartsWith("CodeBrix.GraphicsCore: WebGPU Validation error"));
    }

    [Fact]
    public void an_error_the_application_handles_goes_nowhere_else()
    {
        //Arrange
        List<ErrorType> heard = new List<ErrorType>();
        using WebGpuDevice device = CreateDevice(new WebGpuDeviceOptions { UncapturedError = (type, _) => heard.Add(type) });
        LineListener listener = new LineListener();
        Trace.Listeners.Add(listener);

        //Act
        try
        {
            MakeAnError(device);
            WebGpu.DevicePushErrorScope(device.Device, ErrorFilter.Validation);
            MakeAnError(device);
        }
        finally
        {
            Trace.Listeners.Remove(listener);
        }

        //Assert
        heard.Should().Equal(ErrorType.Validation);
        listener.Lines.Should().NotContain(line => line.Contains("Validation error"));
    }

    private static WebGpuDevice CreateDevice(WebGpuDeviceOptions options)
    {
        NativeLibraryPresence.RequireNative();
        bool created = WebGpuDevice.TryCreate(options, out WebGpuDevice device, out string reason);
        Assert.SkipUnless(created, "This machine has no usable adapter: " + reason);
        return device;
    }

    private static void MakeAnError(WebGpuDevice device)
    {
        // MapRead goes only with CopyDst.
        BufferDescriptor descriptor = new BufferDescriptor { Usage = BufferUsage.MapRead | BufferUsage.Storage, Size = 16 };
        Buffer buffer = WebGpu.DeviceCreateBuffer(device.Device, &descriptor);
        if (!buffer.IsNull) WebGpu.BufferRelease(buffer);
        WebGpu.InstanceProcessEvents(device.Instance);
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void OnLog(LogLevel level, StringView message, void* userdata)
    {
        lock (Logged) Logged.Add((level, WgpuString.ToManaged(message)));
    }

    private sealed class LineListener : TraceListener
    {
        public List<string> Lines { get; } = new List<string>();

        public override void Write(string message)
        {
        }

        public override void WriteLine(string message)
        {
            lock (Lines) Lines.Add(message);
        }
    }
}
