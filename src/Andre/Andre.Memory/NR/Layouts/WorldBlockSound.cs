using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::WorldBlockSound</summary>
[GameClass("CS::WorldBlockSound", Vtable = 0x2C83768, Size = 0x70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct WorldBlockSound
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
}
