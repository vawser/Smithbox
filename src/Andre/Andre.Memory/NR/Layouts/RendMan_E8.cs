using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::RendManImp points to at 0xE8. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::RendManImp+E8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct RendMan_E8
{
    [FieldOffset(0x0)]
    [Source("C98220 makes it from the renderer's first ready-made description through 1B8E420")]
    public nint BlendState0;

    [FieldOffset(0x8)]
    [Source("C98220 makes it from the second ready-made description, with its own blend factors")]
    public nint BlendState1;

    [FieldOffset(0x10)]
    [Source("C98220 makes it from the ready-made description at 110, with its own blend factors")]
    public nint BlendState2;

    [FieldOffset(0x18)]
    [Source("C98220 makes it from the same description as BlendState2, with other blend factors")]
    public nint BlendState3;
}
