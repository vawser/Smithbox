using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::ChrIns points to at 0x18. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::ChrIns+18")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct ChrIns_18
{
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x40)] public float Unk_40;
    [FieldOffset(0x44)] public float Unk_44;
    [FieldOffset(0x48)] public float Unk_48;
    [FieldOffset(0x4C)] public float Unk_4C;
}
