using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::FaceGenManImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::FaceGenManImp", Vtable = 0x2BDB038)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1F8)]
public unsafe struct FaceGenMan
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x88)] public ulong Unk_88;
    [FieldOffset(0x90)] public ulong Unk_90;
    [FieldOffset(0xA0)] public ulong Unk_A0;
    [FieldOffset(0xA8)] public ulong Unk_A8;
    [FieldOffset(0xC0)] public DLNonCopyable DLNonCopyable;
}
