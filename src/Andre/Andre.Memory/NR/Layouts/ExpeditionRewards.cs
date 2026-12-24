using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::GameDataMan points to at 0x368. It has no vtable, so the game doesn't tell its name. Rewards of the expedition, kept in the save until they are given out.</summary>
[GameClass("CS::GameDataMan+368", Size = 0x70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct ExpeditionRewards
{
    /// <summary>Number of the expedition the rewards belong to, 0 for none.</summary>
    [FieldOffset(0x0)]
    [Source("C3D3A0 copies ResultGameData RunId through 2022F0; 1FEA00")]
    public int RunId;

    /// <summary>Murk earned in the expedition.</summary>
    [FieldOffset(0x4)]
    [Source("1FD620 fills it and hands it to 209730")]
    public ushort MurkEarned;

    /// <summary>Sovereign Sigils earned times 2; the lowest bit is a flag.</summary>
    [FieldOffset(0x6)]
    [Source("1FD620 and 2034F0 use the value shifted right by 1")]
    public ushort SovereignSigilInfo;

    /// <summary>Entries used in RewardGoods.</summary>
    [FieldOffset(0xA)]
    [Source("1FC180 allows 5")]
    public byte RewardGoodsCount;

    /// <summary>Entries used in Relics.</summary>
    [FieldOffset(0xB)]
    [Source("1FD620 allows 20")]
    public byte RelicCount;

    /// <summary>Goods collected in the expedition that give a reward at its end.</summary>
    [FieldOffset(0xC)]
    [Source("1FC180 adds goods with a vagrantItemLotId")]
    public fixed int RewardGoods[5];

    /// <summary>Relics received at the end of the expedition.</summary>
    [FieldOffset(0x20)]
    [Source("1FD620 fills it")]
    public fixed int Relics[20];
}
