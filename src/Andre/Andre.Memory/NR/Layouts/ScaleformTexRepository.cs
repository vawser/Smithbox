using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::ScaleformTexRepositoryImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::ScaleformTexRepositoryImp", Vtable = 0x2CB2C78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD8)]
public unsafe struct ScaleformTexRepository
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x88)] public ulong Unk_88;
    [FieldOffset(0xA0)] public ulong Unk_A0;
    [FieldOffset(0xB8)] public ulong Unk_B8;
    [FieldOffset(0xD0)] public ulong Unk_D0;
}
