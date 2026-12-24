using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrModelIns. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSChrModelIns", Vtable = 0x2B37D58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x158)]
public unsafe struct CSChrModelIns
{
    [FieldOffset(0x0)]
    public CSModelIns Base;

    [FieldOffset(0x150)]
    public ulong Unk_150;
}
