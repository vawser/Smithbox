using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSSfxImp points to at 0x1B0. It has no vtable, so the game doesn't tell its name. Draws effect IDs, bounding boxes and culling spheres for debugging</summary>
[GameClass("CS::CSSfxImp+1B0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x15C)]
public unsafe struct SfxDebugDrawer
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 0 of CS::CSSfxImp+1B0.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Whether anything is drawn</summary>
    [FieldOffset(0x10)]
    [Source("1E9396E sets it when +243, +244 or +245 of the scene control is on")]
    public bool IsActive;

    /// <summary>What is drawn: 1 effect IDs, 2 bounding boxes, 4 culling spheres</summary>
    [FieldOffset(0x158)]
    [Source("1E939A3 builds it from +243, +244 and +245 of the scene control")]
    public uint DrawFlags;
}
