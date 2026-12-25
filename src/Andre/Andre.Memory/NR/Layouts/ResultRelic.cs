using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::ResultTrackData points to at 0xA97C. It has no vtable, so the game doesn't tell its name. One relic of a player.</summary>
[GameClass("CS::ResultTrackData+A97C", Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct ResultRelic
{
    /// <summary>ID of the relic.</summary>
    [FieldOffset(0x0)]
    [Source("BEA100 stores the item ID, -1 without one")]
    public int ItemId;

    /// <summary>Its three effects, as AttachEffectParam rows.</summary>
    [FieldOffset(0x4)]
    [Source("BEA100, from 69E5F0 through 6C16F0")]
    public fixed int EffectIds[3];

    /// <summary>Its three drawbacks, as AttachEffectParam rows; only Deep relics have them.</summary>
    [FieldOffset(0x10)]
    [Source("BEA100, from 69E610 through 6C16F0; E6C7E0 picks these from the attachEffectTableId_curse1 to 3 of EquipParamAntique, only for relics with isDeepRelic")]
    public fixed int CurseIds[3];
}
