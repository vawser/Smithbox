using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::GameMan points to at 0xC08. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::GameMan+C08")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x54)]
public unsafe struct GameMan_C08
{
    [FieldOffset(0x0)] public Vector4 Unk_0;
    [FieldOffset(0x10)] public Vector4 Unk_10;
    [FieldOffset(0x20)] public Vector4 Unk_20;
    [FieldOffset(0x30)] public Vector4 Unk_30;
    [FieldOffset(0x40)] public Vector4 Unk_40;
    [FieldOffset(0x50)] public uint Unk_50;
}
