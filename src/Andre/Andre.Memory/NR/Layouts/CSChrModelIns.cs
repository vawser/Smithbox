using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrModelIns</summary>
[GameClass("CS::CSChrModelIns", Vtable = 0x2C707E8, Size = 0x130)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x130)]
public unsafe struct CSChrModelIns
{
    [FieldOffset(0x0)]
    public CSModelIns Base;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; tested for 0.</summary>
    [FieldOffset(0x120)]
    public ulong Unk_120;
}
