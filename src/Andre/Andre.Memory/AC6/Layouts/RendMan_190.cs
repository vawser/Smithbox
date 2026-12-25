using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::RendManImp points to at 0x190. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::RendManImp+190")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct RendMan_190
{
    [FieldOffset(0x0)]
    [Source("1312DE0 makes it (23A93A0) from the first ready-made blend description of the graphics system, slightly changed")]
    public nint BlendState0;

    [FieldOffset(0x8)]
    [Source("1312DE0 makes it from the second ready-made description")]
    public nint BlendState1;

    [FieldOffset(0x10)]
    [Source("1312DE0 makes it from the ready-made description at E8, with its own blend factors")]
    public nint BlendState2;

    [FieldOffset(0x18)]
    [Source("1312DE0 makes it from the same description as BlendState2, with other blend factors")]
    public nint BlendState3;
}
