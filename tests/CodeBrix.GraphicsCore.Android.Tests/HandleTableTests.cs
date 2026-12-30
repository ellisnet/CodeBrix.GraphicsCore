using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CodeBrix.GraphicsCore.Android.Tests.Scenes;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Android.Tests;

[Collection(nameof(RunAloneCollection))]
public class HandleTableTests
{
    [Theory]
    [InlineData(158, 9, false)]
    [InlineData(159, 0, true)]
    [InlineData(160, 0, true)]
    [InlineData(175, 1, true)]
    public void the_oldest_renderer_and_newer_ones_are_accepted(int milestone, int increment, bool expected)
    {
        NativeBackend.Current.CheckSkiaVersion(new Version(milestone, increment), throwIfIncompatible: false).Should().Be(expected);
        CodeBrix.GraphicsCore.Skia.GfxSkiaVersion.CheckNativeLibraryCompatible(true).Should().BeTrue();
    }

    [Fact]
    public void a_disposed_object_throws()
    {
        //Arrange
        using GfxBitmap bitmap = new GfxBitmap(4, 4);
        using GfxCanvas canvas = new GfxCanvas(bitmap);
        GfxPaint paint = new GfxPaint();
        paint.Dispose();

        //Act
        Action on = () => paint.Color = GfxColors.Red;
        Action with = () => canvas.DrawRect(0, 0, 2, 2, paint);

        //Assert
        on.Should().Throw<ObjectDisposedException>().Which.ObjectName.Should().Be("GfxPaint");
        with.Should().Throw<ObjectDisposedException>();
    }

    [Fact]
    public void the_same_object_has_the_same_handle()
    {
        //Arrange
        Disposable value = new Disposable();

        //Act
        IntPtr first = HandleTable.Own(value);
        IntPtr second = HandleTable.Own(value);
        IntPtr third = HandleTable.Own(value, static of => of);

        //Assert
        second.Should().Be(first);
        third.Should().Be(first);
        HandleTable.ReferenceCount(first).Should().Be(3);
        HandleTable.Get<Disposable>(first).Should().BeSameAs(value);
        for (int i = 0; i < 3; i++) HandleTable.Release(first);
    }

    [Fact]
    public void the_last_release_disposes_the_object_and_ends_the_handle()
    {
        //Arrange
        Disposable value = new Disposable();
        IntPtr handle = HandleTable.Own(value);
        HandleTable.AddReference(handle);

        //Act
        HandleTable.Release(handle);
        int disposedAfterOne = value.Disposed;
        HandleTable.Release(handle);
        Action use = () => HandleTable.Get<Disposable>(handle);

        //Assert
        disposedAfterOne.Should().Be(0);
        value.Disposed.Should().Be(1);
        use.Should().Throw<ObjectDisposedException>();
    }

    [Fact]
    public void a_companion_is_disposed_right_after_the_object()
    {
        //Arrange
        List<string> order = new List<string>();
        IntPtr handle = HandleTable.Own(new Disposable(() => order.Add("object")));
        Disposable companion = new Disposable(() => order.Add("companion"));
        HandleTable.Attach(handle, companion);
        HandleTable.AddReference(handle);

        //Act
        Action another = () => HandleTable.Attach(handle, new Disposable());
        another.Should().Throw<InvalidOperationException>();
        HandleTable.Release(handle);
        object found = HandleTable.Companion<Disposable>(handle);
        object ofAnotherType = HandleTable.Companion<string>(handle);
        HandleTable.Release(handle);

        //Assert
        found.Should().BeSameAs(companion);
        ofAnotherType.Should().BeNull();
        order.Should().Equal("object", "companion");
    }

    [Fact]
    public void an_object_that_somebody_else_takes_is_not_disposed_but_its_companion_is()
    {
        //Arrange
        Disposable value = new Disposable();
        Disposable companion = new Disposable();
        IntPtr handle = HandleTable.Own(value);
        HandleTable.Attach(handle, companion);
        HandleTable.AddReference(handle);

        //Act
        bool first = HandleTable.ReleaseUndisposed(handle);
        bool last = HandleTable.ReleaseUndisposed(handle);

        //Assert
        (first, last).Should().Be((false, true));
        (value.Disposed, companion.Disposed).Should().Be((0, 1));
        HandleTable.Find(value).Should().Be(IntPtr.Zero);
    }

    [Fact]
    public void a_handle_that_ended_is_not_given_to_another_object()
    {
        //Arrange
        IntPtr handle = HandleTable.Own(new Disposable());
        HandleTable.Release(handle);

        //Act
        IntPtr next = HandleTable.Own(new Disposable());

        //Assert
        next.Should().NotBe(handle);
        HandleTable.Release(next);
    }

    [Fact]
    public void null_is_zero_and_zero_is_null()
    {
        //Act + Assert
        HandleTable.Own(null).Should().Be(IntPtr.Zero);
        HandleTable.Own(0, static _ => null).Should().Be(IntPtr.Zero);
        HandleTable.Lend(null, IntPtr.Zero).Should().Be(IntPtr.Zero);
        HandleTable.Find((object)null).Should().Be(IntPtr.Zero);
        HandleTable.Get<object>(IntPtr.Zero).Should().BeNull();
        HandleTable.Release(IntPtr.Zero);
        HandleTable.AddReference(IntPtr.Zero);
    }

    [Fact]
    public void a_shared_object_never_ends()
    {
        //Arrange
        Disposable value = new Disposable();
        IntPtr handle = HandleTable.OwnShared(() => value);

        //Act
        for (int i = 0; i < 3; i++) HandleTable.Release(handle);

        //Assert
        HandleTable.Get<Disposable>(handle).Should().BeSameAs(value);
        HandleTable.OwnShared(() => value).Should().Be(handle);
        value.Disposed.Should().Be(0);
    }

    [Fact]
    public void a_replaced_object_is_disposed_and_the_handle_stays()
    {
        //Arrange
        Disposable old = new Disposable();
        Disposable value = new Disposable();
        IntPtr handle = HandleTable.Own(old);

        //Act
        HandleTable.Replace(handle, value);

        //Assert
        old.Disposed.Should().Be(1);
        HandleTable.Get<Disposable>(handle).Should().BeSameAs(value);
        HandleTable.Release(handle);
        value.Disposed.Should().Be(1);
    }

    [Fact]
    public void a_lent_object_ends_with_its_owner_and_is_not_disposed_here()
    {
        //Arrange
        Disposable owner = new Disposable();
        Disposable lent = new Disposable();
        IntPtr ownerHandle = HandleTable.Own(owner);

        //Act
        IntPtr first = HandleTable.Lend(lent, ownerHandle);
        IntPtr second = HandleTable.Lend(lent, ownerHandle);
        int references = HandleTable.ReferenceCount(first);
        HandleTable.Release(ownerHandle);
        Action use = () => HandleTable.Get<Disposable>(first);

        //Assert
        second.Should().Be(first);
        references.Should().Be(1);
        use.Should().Throw<ObjectDisposedException>();
        lent.Disposed.Should().Be(0);
    }

    [Fact]
    public void a_reference_that_is_given_away_ends_with_the_new_owner()
    {
        //Arrange
        Disposable stream = new Disposable();
        IntPtr handle = HandleTable.Own(stream);
        IntPtr owner = HandleTable.Own(new Disposable());

        //Act
        HandleTable.GiveTo(handle, owner);
        Disposable before = HandleTable.Get<Disposable>(handle);
        HandleTable.Release(owner);
        Action use = () => HandleTable.Get<Disposable>(handle);

        //Assert
        before.Should().BeSameAs(stream);
        use.Should().Throw<ObjectDisposedException>();
        stream.Disposed.Should().Be(0);
    }

    [Fact]
    public void a_borrowed_handle_ends_with_its_block_unless_the_object_had_one()
    {
        //Arrange
        Disposable value = new Disposable();
        Disposable known = new Disposable();
        IntPtr knownHandle = HandleTable.Own(known);
        IntPtr borrowedHandle;
        IntPtr knownBorrowed;

        //Act
        using (HandleTable.BorrowedHandle borrowed = HandleTable.Borrow(value)) borrowedHandle = borrowed.Handle;
        using (HandleTable.BorrowedHandle borrowed = HandleTable.Borrow(known)) knownBorrowed = borrowed.Handle;
        Action use = () => HandleTable.Get<Disposable>(borrowedHandle);

        //Assert
        use.Should().Throw<ObjectDisposedException>();
        value.Disposed.Should().Be(0);
        knownBorrowed.Should().Be(knownHandle);
        HandleTable.Get<Disposable>(knownHandle).Should().BeSameAs(known);
        HandleTable.Release(knownHandle);
    }

    [Fact]
    public void swapped_handles_have_each_others_objects()
    {
        //Arrange
        Disposable one = new Disposable();
        Disposable other = new Disposable();
        IntPtr first = HandleTable.Own(one);
        IntPtr second = HandleTable.Own(other);

        //Act
        HandleTable.Swap(first, second);

        //Assert
        HandleTable.Get<Disposable>(first).Should().BeSameAs(other);
        HandleTable.Find(one).Should().Be(second);
        HandleTable.Release(first);
        other.Disposed.Should().Be(1);
        one.Disposed.Should().Be(0);
        HandleTable.Release(second);
    }

    [Fact]
    public void an_object_that_calls_back_while_it_is_disposed_finds_the_table_free()
    {
        //Arrange
        IntPtr other = HandleTable.Own(new Disposable());
        bool finished = false;
        IntPtr handle = HandleTable.Own(new Disposable(() =>
        {
            // Another thread, because a lock lets its own thread in again.
            Thread thread = new Thread(() => HandleTable.Release(other));
            thread.Start();
            finished = thread.Join(TimeSpan.FromSeconds(10));
        }));

        //Act
        HandleTable.Release(handle);

        //Assert
        finished.Should().BeTrue();
    }

    [Fact]
    public async Task many_threads_can_own_and_release_shared_objects()
    {
        //Arrange
        int before = ObjectsAfterCollection().Count(static value => value is Shared);
        ConcurrentDictionary<int, Shared> current = new ConcurrentDictionary<int, Shared>();
        int errors = 0;

        //Act
        await Task.WhenAll(Enumerable.Range(0, 8).Select(seed => Task.Run(
            () =>
            {
                Random random = new Random(seed);
                for (int i = 0; i < 20_000; i++)
                {
                    int slot = random.Next(4);

                    // Like SkiaSharp: the object there is, or a new one when that is disposed.
                    IntPtr handle = HandleTable.Own((current, slot), static of => of.current.AddOrUpdate(of.slot, static _ => new Shared(), static (_, old) => old.Handle == IntPtr.Zero ? new Shared() : old));
                    if (HandleTable.Get<Shared>(handle).Handle == IntPtr.Zero) Interlocked.Increment(ref errors);
                    HandleTable.Release(handle);
                }
            },
            TestContext.Current.CancellationToken)));

        //Assert
        errors.Should().Be(0);
        HandleTable.Objects().Count(static value => value is Shared).Should().Be(before);
    }

    [Fact]
    public void drawing_again_and_again_leaves_no_handles_behind()
    {
        //Arrange
        DrawAll();
        string[] before = NamesOf(ObjectsAfterCollection());

        //Act
        for (int i = 0; i < 5; i++) DrawAll();
        string[] after = NamesOf(ObjectsAfterCollection());

        //Assert
        after.Should().Equal(before);
    }

    [Fact]
    public async Task drawing_on_many_threads_gives_the_same_pictures()
    {
        //Arrange
        Scene[] scenes = Scene.All.Where(scene => scene.Name.StartsWith("PaintScenes", StringComparison.Ordinal) || scene.Name.StartsWith("TextScenes", StringComparison.Ordinal)).ToArray();
        byte[][] expected = scenes.Select(scene => scene.Draw()).ToArray();

        //Act
        bool[] same = await Task.WhenAll(Enumerable.Range(0, 48).Select(i => Task.Run(
            () => scenes[i % scenes.Length].Draw().AsSpan().SequenceEqual(expected[i % scenes.Length]), TestContext.Current.CancellationToken)));

        //Assert
        same.Should().NotContain(false);
    }

    [Fact]
    public async Task a_shared_object_can_be_read_while_another_thread_disposes_it()
    {
        //Arrange
        using GfxPaint paint = new GfxPaint();
        using (GfxShader shader = GfxShader.CreateColor(GfxColors.Red)) paint.Shader = shader;

        //Act
        await Task.WhenAll(Enumerable.Range(0, 8).Select(_ => Task.Run(
            () =>
            {
                for (int i = 0; i < 20_000; i++)
                {
                    IntPtr handle = SkiaApi.sk_paint_get_shader(paint.Handle);
                    if (HandleTable.Get<SkiaSharp.SKShader>(handle).Handle == IntPtr.Zero) throw new InvalidOperationException("The shader is disposed.");
                    SkiaApi.sk_refcnt_safe_unref(handle);
                }
            },
            TestContext.Current.CancellationToken)));

        //Assert
        using GfxShader last = paint.Shader;
        last.Should().NotBeNull();
    }

    private static void DrawAll()
    {
        foreach (Scene scene in Scene.All) scene.Draw();
    }

    private static string[] NamesOf(object[] objects) =>
        objects.GroupBy(value => value.GetType().Name, (name, group) => group.Count() + " " + name).Order(StringComparer.Ordinal).ToArray();

    private static object[] ObjectsAfterCollection()
    {
        for (int i = 0; i < 4; i++)
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }

        return HandleTable.Objects();
    }

    private sealed class Disposable(Action whenDisposed = null) : IDisposable
    {
        public int Disposed { get; private set; }

        public void Dispose()
        {
            Disposed++;
            whenDisposed?.Invoke();
        }
    }

    // Any SkiaSharp object that can be made here; the table asks it whether it is disposed.
    private sealed class Shared : SkiaSharp.SKAbstractManagedWStream
    {
        protected override bool OnWrite(IntPtr buffer, IntPtr size) => false;

        protected override void OnFlush()
        {
        }

        protected override IntPtr OnBytesWritten() => IntPtr.Zero;
    }
}
