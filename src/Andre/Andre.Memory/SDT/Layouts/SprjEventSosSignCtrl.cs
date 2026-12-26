using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjEventSosSignCtrl. The player's own sign as events and items see it. Sekiro places no signs</summary>
[GameClass("NS_SPRJ::SprjEventSosSignCtrl", Vtable = 0x2992900, Size = 0x58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct SprjEventSosSignCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The sign event may start again.</summary>
    [FieldOffset(0x8)]
    [Source("inferred: 66ECF0 sets it when the wait of the sign event is over and clears it when the event has fired, 9B0C80 asks for it")]
    public bool IsReadyForSign;

    /// <summary>Place of the player's own sign.</summary>
    [FieldOffset(0x10)]
    [Source("6DECD0 returns it to the condition for the own sign, 6DE9A0 puts the effect there")]
    public Vector3 SignPosition;

    /// <summary>Direction of the sign, in radians.</summary>
    [FieldOffset(0x20)]
    [Source("6DED10 returns it, 66DF90 turns the sign with it (59E5C0)")]
    public float SignYaw;

    /// <summary>Kind of the player's own sign.</summary>
    [FieldOffset(0x28)]
    [Source("6DED00 returns all four bytes, 6DE9A0 picks RoleParam.mySosSignSfxId with it")]
    public int SignType;

    /// <summary>Second value that picks the look of the sign.</summary>
    [FieldOffset(0x2C)]
    [Source("inferred: 6DE9A0 turns it into the second key for the RoleParam row (BF5100)")]
    public byte SignTeam;

    /// <summary>The effect of the player's own sign is shown.</summary>
    [FieldOffset(0x2D)]
    [Source("6DE9A0 sets it when it has made the effect, 6DF090 clears it, 6DED40 returns it")]
    public bool IsSignPlaced;

    /// <summary>Server ID of the placed sign, 0 for none.</summary>
    [FieldOffset(0x30)]
    [Source("6DEBE0 stores 0, 6DF060 shows the effect while it isn't 0")]
    public ulong SignId;

    /// <summary>Effect of the player's own sign.</summary>
    [FieldOffset(0x40)]
    [Source("6DE9A0 creates it, 6DF090 removes it")]
    public FXHGSfxCtrl* SignSfx;

    /// <summary>Manages the signs in the world.</summary>
    [FieldOffset(0x48)]
    [Source("TestNetStep A7A080 passes its own SosSignMan through 6DF030, 25 functions fetch it with 6DED20")]
    public SosSignMan* SignManager;

    /// <summary>Role of the player's last join.</summary>
    [FieldOffset(0x50)]
    [Source("6DEDC0 stores it when the player joins, 6DEDF0 clears it, 68A200 reads it for the AI")]
    public int JoinRoleId;
}
