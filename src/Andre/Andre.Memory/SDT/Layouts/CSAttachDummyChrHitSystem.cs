using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSAttachDummyChrHitSystemImp. Hit shapes attached to the dummy points of characters</summary>
[GameClass("NS_SPRJ::CSAttachDummyChrHitSystemImp", Vtable = 0x2A91320, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct CSAttachDummyChrHitSystem
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of the memory at EntriesBegin</summary>
    [FieldOffset(0x8)]
    [Source("BF0840 grows the memory, BF06C0 goes through the entries")]
    public nint EntriesAllocator;

    /// <summary>The attached shapes, 48 bytes each</summary>
    [FieldOffset(0x10)]
    [Source("BF0840 grows the memory, BF06C0 goes through the entries")]
    public nint EntriesBegin;

    /// <summary>End of the used entries at EntriesBegin</summary>
    [FieldOffset(0x18)]
    [Source("BF0840 grows the memory, BF06C0 goes through the entries")]
    public nint EntriesEnd;

    /// <summary>End of the memory at EntriesBegin</summary>
    [FieldOffset(0x20)]
    [Source("BF0840 grows the memory, BF06C0 goes through the entries")]
    public nint EntriesCapacityEnd;

    /// <summary>True to draw the shapes</summary>
    [FieldOffset(0x28)]
    [Source("debug menu text デバッグ描画するか in BF0710; BF06C0 draws only while it is set")]
    public bool IsDebugDrawEnabled;

    /// <summary>Its page in the debug menu</summary>
    [FieldOffset(0x30)]
    [Source("BF0710 makes the page ChrAttachDummyHit")]
    public FD4DebugMenuItem* DebugMenu;
}
