using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEventSosSignCtrl. The player's own sign as events and items see it: where it is, its kind and its effect</summary>
[GameClass("CS::CSEventSosSignCtrl", Vtable = 0x2A7A448, Size = 0x58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct CSEventSosSignCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: returned by 60C210; tested for 0; set to 0.</summary>
    [FieldOffset(0x8)]
    public byte Unk_8;

    [FieldOffset(0x10)]
    [Source("60C330 copies it from the sign info, 60BB00 puts the effect there")]
    public Vector3 SignPosition;

    /// <summary>Radians.</summary>
    [FieldOffset(0x1C)]
    [Source("60C330 copies it from the sign info, 60BB00 turns the effect by its Y part")]
    public Vector3 SignRotation;

    /// <summary>Kind of the placed sign: 0 white summon, 2 red summon.</summary>
    [FieldOffset(0x28)]
    [Source("60C330 copies the first byte of the sign info, 60BB00 finds the RoleParam effect by it")]
    public byte MultiplayType;

    [FieldOffset(0x2A)]
    [Source("60C330 sets it, 60BE40 clears it when the sign is withdrawn, the sign items check it")]
    public bool IsSignPlaced;

    /// <summary>The player's sign was sent to summoning pools instead of being placed on the ground.</summary>
    [FieldOffset(0x2B)]
    [Source("A51BB0 (CSSosSignCreateMatchAreaSignJob) passes 1 and A52370 (CSSosSignCreateSignJob) 0 through 60C330")]
    public bool IsPoolSign;

    /// <summary>Not named yet. Seen: returned by 60BF30; passed as xmm0 to 5F7720; asked for through 60BF30 by 700490.</summary>
    [FieldOffset(0x2C)]
    public byte Unk_2C;

    /// <summary>Server ID of the placed sign, 0 for none.</summary>
    [FieldOffset(0x30)]
    [Source("60C330 stores the ID given by the server")]
    public ulong SignId;

    /// <summary>Play region the sign was placed in.</summary>
    [FieldOffset(0x38)]
    [Source("60C330 copies it from the sign info, looked up in PlayRegionParam elsewhere")]
    public int PlayRegionId;

    /// <summary>Effect of the placed sign.</summary>
    [FieldOffset(0x40)]
    [Source("60BB00 creates RoleParam.mySosSignSfxId or sosSignSfxId in it, 60BE40 removes it")]
    public nint SignSfx;

    /// <summary>Takes the player's signs during the network test; null in the game.</summary>
    [FieldOffset(0x48)]
    [Source("TestNetStep STEP_Update B08780 stores its own object through 60C2D0 and B07910 clears it, 60BA50 passes a new sign to it when it is set")]
    public nint TestSignManager;

    /// <summary>Role of the player's last join.</summary>
    [FieldOffset(0x50)]
    [Source("60C280 copies it from GameMan's join role, 60C2B0 clears it")]
    public int JoinRoleId;
}
