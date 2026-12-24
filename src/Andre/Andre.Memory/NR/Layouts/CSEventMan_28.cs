using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSEventManImp points to at 0x28. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSEventManImp+28")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3D)]
public unsafe struct CSEventMan_28
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x30)] public uint Unk_30;
    [FieldOffset(0x34)] public uint Unk_34;
    [FieldOffset(0x3C)] public byte Unk_3C;
}
