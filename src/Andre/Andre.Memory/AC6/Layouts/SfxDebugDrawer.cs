using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSSfxImp points to at 0x238. It has no vtable, so the game doesn't tell its name. Draws effect IDs and bounding boxes for debugging</summary>
[GameClass("CS::CSSfxImp+238")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x15C)]
public unsafe struct SfxDebugDrawer
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 0 of CS::CSSfxImp+238.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Whether anything is drawn</summary>
    [FieldOffset(0x10)]
    [Source("26A0CA0 sets it when +243 or +244 of the scene control is on; 1625A60 tests it")]
    public bool IsActive;

    /// <summary>Not named yet. Seen: passed as rdx to 26923A4.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>What is drawn: 1 effect IDs, 2 bounding boxes</summary>
    [FieldOffset(0x158)]
    [Source("26A0CA0 builds it from +243 and +244 of the scene control")]
    public uint DrawFlags;
}
