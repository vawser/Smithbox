using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrAimCamAssistManImpl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSChrAimCamAssistManImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x258)]
public unsafe struct CSChrAimCamAssistMan
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x58)] public ulong Unk_58;
    [FieldOffset(0x60)] public ulong Unk_60;
    [FieldOffset(0x68)] public ulong Unk_68;
    [FieldOffset(0x70)] public ulong Unk_70;
    [FieldOffset(0x78)] public ulong Unk_78;
    [FieldOffset(0x80)] public ulong Unk_80;
    [FieldOffset(0x98)] public ulong Unk_98;
    [FieldOffset(0xA0)] public byte Unk_A0;
    [FieldOffset(0xC0)] public float Unk_C0;
    [FieldOffset(0xD0)] public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;
    [FieldOffset(0xF8)] public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_F8;
    [FieldOffset(0x120)] public DLNonCopyable DLNonCopyable;
}
