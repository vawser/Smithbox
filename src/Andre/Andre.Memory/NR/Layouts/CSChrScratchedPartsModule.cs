using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrScratchedPartsModule</summary>
[GameClass("CS::CSChrScratchedPartsModule", Vtable = 0x2C14148, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct CSChrScratchedPartsModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    [FieldOffset(0x10)]
    public nint Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;
}
