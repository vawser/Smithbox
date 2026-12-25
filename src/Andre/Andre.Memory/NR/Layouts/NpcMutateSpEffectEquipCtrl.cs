using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::NpcMutateSpEffectEquipCtrl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::NpcMutateSpEffectEquipCtrl", Vtable = 0x2C1B378)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct NpcMutateSpEffectEquipCtrl
{
    [FieldOffset(0x0)]
    public SpEffectEquipCtrl Base;

    /// <summary>Not named yet. Seen: compared with 0; points to an object: reads its +0 (UInt64); set to argument rdx.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;
}
