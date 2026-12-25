using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSPS5ActivityImp</summary>
[GameClass("CS::CSPS5ActivityImp", Vtable = 0x3B66928, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct CSPS5ActivityImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: compared with 1; address passed as r9 to 6354D2B; nop.</summary>
    [FieldOffset(0x8)]
    public byte Unk_8;

    /// <summary>Not named yet. Seen: compared with 1; set to 1.</summary>
    [FieldOffset(0x9)]
    public byte Unk_9;
}
