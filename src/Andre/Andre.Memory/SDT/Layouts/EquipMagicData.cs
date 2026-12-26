using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::EquipMagicData. Magic slots left over from Dark Souls.</summary>
[GameClass("NS_SPRJ::EquipMagicData", Vtable = 0x29C7110, Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct EquipMagicData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Equipment this belongs to.</summary>
    [FieldOffset(0x10)]
    [Source("constructor argument")]
    public EquipGameData* EquipGameData;

    /// <summary>The 14 slots, each a magic ID followed by an amount.</summary>
    [FieldOffset(0x18)]
    [Source("constructor clears 14 slots of 8 bytes; 7ACD10 reads them")]
    public fixed int MagicSlots[28];

    /// <summary>Slot that is selected.</summary>
    [FieldOffset(0x88)]
    [Source("debug text for the selected array index in 7AC890; read by 7ACD10")]
    public int SelectedSlot;
}
