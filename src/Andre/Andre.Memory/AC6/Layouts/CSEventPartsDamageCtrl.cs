using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSEventPartsDamageCtrl. Its size isn't known: the struct ends at the last field found. Damageable body parts that events made with EMEVD 2004[22].</summary>
[GameClass("CS::CSEventPartsDamageCtrl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x96D)]
public unsafe struct CSEventPartsDamageCtrl
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 0 of CS::CSEventPartsDamageCtrl.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Pointers to the part damage objects, 0 for free entries.</summary>
    [FieldOffset(0x8)]
    [Source("B10190 looks for a free entry among 300")]
    public fixed long PartDamages[300];

    /// <summary>Number of part damage objects made so far.</summary>
    [FieldOffset(0x968)]
    [Source("B10190 adds 1 for each part damage it makes and spreads their work by the count modulo 30")]
    public int CreatedCount;

    /// <summary>Not named yet. Seen: set to FEh.</summary>
    [FieldOffset(0x96C)]
    public byte Unk_96C;
}
