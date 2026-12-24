using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::FrpgTrophyManImp</summary>
[GameClass("NS_FRPG::FrpgTrophyManImp", Vtable = 0xD6A574, Size = 0x8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct FrpgTrophyMan
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x4)]
    public uint TrophyMan_forWIN32Address;
    public readonly FrpgTrophyMan_forWIN32* TrophyMan_forWIN32 => (FrpgTrophyMan_forWIN32*)TrophyMan_forWIN32Address;
}
