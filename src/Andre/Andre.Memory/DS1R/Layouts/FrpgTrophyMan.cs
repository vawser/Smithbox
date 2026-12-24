using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::FrpgTrophyManImp</summary>
[GameClass("NS_FRPG::FrpgTrophyManImp", Vtable = 0x12DBBC8, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct FrpgTrophyMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public FrpgTrophyMan_forWIN32* TrophyMan_forWIN32;
}
