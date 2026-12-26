using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::NPCSpEffectEquipCtrl. Keeps the SpEffects that NpcParam gives a character</summary>
[GameClass("NS_SPRJ::NPCSpEffectEquipCtrl", Vtable = 0x2A2E668, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct NpcSpEffectEquipCtrl
{
    [FieldOffset(0x0)]
    public SpEffectEquipCtrl Base;

    /// <summary>Holds the NpcParam ID and, at +8, the row</summary>
    [FieldOffset(0x28)]
    [Source("A14F90 gets it from the enemy's NpcParam call; A3E4F0 reads the effect of slot i through it")]
    public nint NpcParamHolder;
}
