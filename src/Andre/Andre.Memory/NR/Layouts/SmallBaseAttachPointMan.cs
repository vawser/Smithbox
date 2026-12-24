using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::SmallBaseAttachPointManImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::SmallBaseAttachPointManImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct SmallBaseAttachPointMan
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x38)] public ulong Unk_38;
    [FieldOffset(0x50)] public ulong Unk_50;
    [FieldOffset(0x60)] public ulong Unk_60;
    [FieldOffset(0x68)] public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;
}
