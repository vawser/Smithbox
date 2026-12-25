using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSSfxImp points to at 0x1A0. It has no vtable, so the game doesn't tell its name. Draws effect IDs and bounding boxes for debugging</summary>
[GameClass("CS::CSSfxImp+1A0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x13C)]
public unsafe struct SfxDebugDrawer
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 0 of CS::CSSfxImp+1A0.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Whether anything is drawn</summary>
    [FieldOffset(0x10)]
    [Source("1CA7560 sets it when +203 or +204 of the scene control is on")]
    public bool IsActive;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>What is drawn: 1 effect IDs, 2 bounding boxes</summary>
    [FieldOffset(0x138)]
    [Source("built from +203 and +204 of the scene control")]
    public uint DrawFlags;
}
