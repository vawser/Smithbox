using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrModelIns</summary>
[GameClass("CS::CSChrModelIns", Vtable = 0x2C707E8, Size = 0x130)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x130)]
public unsafe struct CSChrModelIns
{
    [FieldOffset(0x0)]
    public CSModelIns Base;

    [FieldOffset(0x120)]
    public ulong Unk_120;
}
