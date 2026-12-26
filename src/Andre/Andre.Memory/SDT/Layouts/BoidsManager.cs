using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjWorldAiManagerImp points to at 0x4AC10. It has no vtable, so the game doesn't tell its name. Characters that move together as a swarm. Neighbours are linked to chains, called clans, and follow their leader.</summary>
[GameClass("NS_SPRJ::SprjWorldAiManagerImp+4AC10", Size = 0x1A40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1A40)]
public unsafe struct BoidsManager
{
    /// <summary>Slots of the characters in the swarm, UnitCount of them.</summary>
    [FieldOffset(0x0)]
    [Source("5A3CE0 stores the slot of a new unit")]
    public fixed int UsedUnitSlots[32];

    [FieldOffset(0x80)]
    [Source("5A3CE0 takes the last of them for a new unit")]
    public fixed int FreeUnitSlots[32];

    /// <summary>First of the 32 characters.</summary>
    [FieldOffset(0x100)]
    [Source("constructor 5A33F0 builds 32 entries of 0x80 bytes from here")]
    public BoidsUnit FirstUnit;

    [FieldOffset(0x1100)]
    [Source("debug menu text 端末数; 5A3CE0 counts it up, 5A3E30 down")]
    public int UnitCount;

    [FieldOffset(0x1104)]
    [Source("5A3CE0 counts it down, 5A3E30 up")]
    public int FreeUnitCount;

    /// <summary>Slots of the clans in use.</summary>
    [FieldOffset(0x1110)]
    [Source("5A3910 walks the first ClanCount entries")]
    public fixed int UsedClanSlots[32];

    [FieldOffset(0x1190)]
    [Source("5A3910 takes the last of them for a new clan")]
    public fixed int FreeClanSlots[32];

    /// <summary>First of the 32 clans.</summary>
    [FieldOffset(0x1210)]
    [Source("constructor 5A3330 builds 32 entries of 0x40 bytes from here")]
    public BoidsClan FirstClan;

    [FieldOffset(0x1A10)]
    [Source("debug menu text クラン数; 5A3910 counts it up")]
    public int ClanCount;

    [FieldOffset(0x1A14)]
    [Source("5A3910 counts it down")]
    public int FreeClanCount;

    [FieldOffset(0x1A20)]
    [Source("the AI debug menu (64D690) switches it between 1 and 2")]
    public int DebugDrawMode;

    [FieldOffset(0x1A24)]
    [Source("5A3750 gives it to a new clan and adds 1")]
    public int NextClanId;

    /// <summary>Distance at which clans join, in metres; 3.5 by default.</summary>
    [FieldOffset(0x1A28)]
    [Source("AI Lua SetBoidsCohesionRange; 5A23F0 joins two clans when the end of one is closer than this to the other")]
    public float CohesionRange;

    /// <summary>Distance at which a clan breaks apart, in metres; 10 by default.</summary>
    [FieldOffset(0x1A2C)]
    [Source("AI Lua SetBoidsSeparateRange; 5A2710 cuts the link between neighbours farther apart than this")]
    public float SeparateRange;

    /// <summary>Range in which others to connect to are looked for, in metres; 100 by default.</summary>
    [FieldOffset(0x1A30)]
    [Source("AI Lua SetBoidsSearchConnectorRange")]
    public float SearchConnectorRange;

    /// <summary>Speed factor to catch up with, 2 by default.</summary>
    [FieldOffset(0x1A34)]
    [Source("AI Lua SetBoidsSpeedRateRange, second number; 5A4AA0 uses it for a character that has fallen behind")]
    public float SpeedRateMax;

    /// <summary>Speed factor to fall back with, 0.6 by default.</summary>
    [FieldOffset(0x1A38)]
    [Source("AI Lua SetBoidsSpeedRateRange, first number; 5A4AA0 uses it for a character that is too close")]
    public float SpeedRateMin;

    [FieldOffset(0x1A3C)]
    [Source("debug menu text リーダーを描画するか; 5A37A0 draws the clans when set")]
    public bool DrawsLeaders;

    [FieldOffset(0x1A3D)]
    [Source("debug menu text 端末間の接続をデバッグ描画するか; 5A37A0 draws the links when set")]
    public bool DrawsConnections;
}
