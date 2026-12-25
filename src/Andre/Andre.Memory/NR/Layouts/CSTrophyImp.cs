using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSTrophyImp</summary>
[GameClass("CS::CSTrophyImp", Vtable = 0x2CDA0C8, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSTrophyImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The part that talks to the trophy service of the platform.</summary>
    [FieldOffset(0x8)]
    [Source("FA3330 creates it, FA3780 passes its work on to it")]
    public CSTrophyPlatformImp* PlatformImp;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (cmove CS::CSTrophyImp+10); compared with 0; set to 0.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;
}
