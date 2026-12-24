using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSSoundImp points to at 0x328. It has no vtable, so the game doesn't tell its name. Chooses and plays the background music: map, field battle and boss music</summary>
[GameClass("CS::CSSoundImp+328")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1624)]
public unsafe struct SoundBgmController
{
    [FieldOffset(0x1)]
    public byte Unk_1;

    /// <summary>Dungeon type used for the shared boss music</summary>
    [FieldOffset(0x1C4)]
    [Source("300 catacombs, 310 cave, 320 tunnel and so on; picks the boss music variant")]
    public short DungeonType;

    /// <summary>BGM place requested from outside; it stays until another is requested or it is cleared, 999 = not set</summary>
    [FieldOffset(0x1C6)]
    [Source("DB89F0 copies +1D0 into it and clears it to 999 when 6622E0 is true for the map or FieldArea+C2 is 0; overrides +1CA and +1CC, but not +1C8 and +1CE")]
    public short EventBgmPlace;

    /// <summary>BGM place of the map; 999 = not set</summary>
    [FieldOffset(0x1CA)]
    [Source("MapDefaultInfoParam.BgmPlaceInfo, copied by DB89F0")]
    public short MapBgmPlace;

    /// <summary>BGM place of the open field position; 999 = not set</summary>
    [FieldOffset(0x1CC)]
    [Source("MapNameTexParam_m61.BgmPlaceInfo, copied by DB89F0")]
    public short OpenFieldBgmPlace;

    /// <summary>BGM place of the sound region the player is in; 999 = not set</summary>
    [FieldOffset(0x1CE)]
    [Source("from the sound region man +360; wins over the other places")]
    public short RegionBgmPlace;

    /// <summary>Request for the boss music: -2 and -1 stop, 0 start, 1 and 2 heat up, -9999 none waiting</summary>
    [FieldOffset(0x1F4)]
    [Source("set by EMEVD 2010[10] Set Boss BGM; DB89F0 sets it to -9999 once handled")]
    public int BossBgmState;

    /// <summary>Index of the boss music of the waiting request, -1 = none</summary>
    [FieldOffset(0x1F8)]
    [Source("set by EMEVD 2010[10] Set Boss BGM; DB89F0 sets it to -1 once handled")]
    public int BossBgmIndex;

    /// <summary>Sound object the music plays on</summary>
    [FieldOffset(0x230)]
    [Source("DB65A0 plays on it, DB6640 stops it")]
    public MoWwiseSoundObj* BgmSoundObj;

    [FieldOffset(0x1620)]
    public float Unk_1620;
}
