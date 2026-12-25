using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSDisplayGhost. Shows one ghost in the world: of a blood message or of a summon sign, as a player or as another character</summary>
[GameClass("CS::CSDisplayGhost", Vtable = 0x2A4B4E0, Size = 0x2B0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2B0)]
public unsafe struct CSDisplayGhost
{
    [FieldOffset(0x0)]
    public CSStepLocal_CSDisplayGhost Base;

    /// <summary>Kind of ghost asked for: 1 player of a message, 2 character of a message, 3 player of a sign, 4 character of a sign, 0 none</summary>
    [FieldOffset(0xA8)]
    [Source("4D7E10 stores 1, 4D7DA0 2, 4D7F30 3 and 4D7EA0 4; the step Wait_forPlayRequest (4D8990) copies it to Kind and clears it")]
    public byte RequestedKind;

    /// <summary>True if the ghost shown now is to go away, also to make room for the next one</summary>
    [FieldOffset(0xA9)]
    [Source("4D7E10, 4D7DA0, 4D7F30 and 4D7EA0 set it with a new request; the step Update_forBloodMessageGhost (4D8700) starts to fade the ghost out on it")]
    public bool IsEndRequested;

    /// <summary>Place of the ghost</summary>
    [FieldOffset(0xB0)]
    [Source("4D7E10 stores its argument; the step Init_forLoadResource (4D8160) puts the ghost there")]
    public Vector4 Position;

    /// <summary>Rotation of the ghost, in radians</summary>
    [FieldOffset(0xC0)]
    [Source("4D7E10 stores the angle in the second number; the step Init_forLoadResource (4D8160) turns the ghost with it")]
    public Vector4 Rotation;

    /// <summary>Weapons of a player ghost</summary>
    [FieldOffset(0xD0)]
    [Source("4D8160 makes a weapon item (6733D0) of each and equips it in the slot of the same number")]
    public fixed int WeaponIds[12];

    /// <summary>Armour of a player ghost</summary>
    [FieldOffset(0x100)]
    [Source("4D8160 makes an armour item (6732D0) of each and equips it")]
    public fixed int ProtectorIds[5];

    /// <summary>Gender of a player ghost</summary>
    [FieldOffset(0x118)]
    [Source("4D8160 passes it to 261030, which stores it as the gender of the player data")]
    public byte Gender;

    /// <summary>Face of a player ghost, in the saved form</summary>
    [FieldOffset(0x140)]
    [Source("4D8160 has 261010 load it into the face data of the player")]
    public fixed byte FaceBuffer[288];

    /// <summary>NpcParam row of a character ghost</summary>
    [FieldOffset(0x260)]
    [Source("4D8160 passes it to 507F40, and the constructor of the character (4CEF50) looks the NpcParam row up with it")]
    public int NpcParamId;

    /// <summary>Model number of a character ghost</summary>
    [FieldOffset(0x264)]
    [Source("4D8160 passes it to 507F40, and 403C50 makes the model name c%04d from it")]
    public int CharacterModelId;

    /// <summary>The ghost is of a player with the same group password</summary>
    [FieldOffset(0x26C)]
    [Source("4D8160 copies it to IsGroupMember of the ghost")]
    public bool IsGroupMember;

    /// <summary>Animation asked for with the request</summary>
    [FieldOffset(0x270)]
    [Source("4D7E10 stores its argument, for a message the animation of its GestureParam row; 4D8990 copies it to AnimId")]
    public int RequestedAnimId;

    /// <summary>Sign whose ghost was asked for; -1 none</summary>
    [FieldOffset(0x274)]
    [Source("4D7F30 and 4D7EA0 store the ID of the sign; 6F8FE0 only asks again when it is another one")]
    public int RequestedSignId;

    /// <summary>Role of the player shown by the sign; 31 none</summary>
    [FieldOffset(0x278)]
    [Source("4D7F30 stores its argument; 4D8160 copies it to RoleType of a ghost of the kinds 3 and 4")]
    public byte RoleType;

    /// <summary>Kind of the ghost shown now, the same numbers as RequestedKind</summary>
    [FieldOffset(0x279)]
    [Source("the step Wait_forPlayRequest (4D8990) copies it from RequestedKind")]
    public byte Kind;

    /// <summary>The ghost of a player; null for none</summary>
    [FieldOffset(0x280)]
    [Source("4D8160 has 507F60 make it for the kinds 1 and 3; the step Init_forReleseResource (4D8600) frees it")]
    public ReplayGhostIns* PlayerGhost;

    /// <summary>The ghost of another character; null for none</summary>
    [FieldOffset(0x288)]
    [Source("4D8160 has 507F40 make it for the kinds 2 and 4; the step Init_forReleseResource (4D8600) frees it")]
    public ReplayEnemyIns* CharacterGhost;

    /// <summary>Animation of the ghost shown now</summary>
    [FieldOffset(0x290)]
    [Source("the step Init_forBloodMessageGhost (4D8020) plays it on the ghost for the kinds 1 and 2")]
    public int AnimId;

    /// <summary>Sign whose ghost is shown now</summary>
    [FieldOffset(0x294)]
    [Source("4D8990 copies it from RequestedSignId; the step Wait_forFadeOut (4D8780) fades five times as fast when the two differ")]
    public int SignId;

    /// <summary>Shortest time before the ghost appears, in seconds</summary>
    [FieldOffset(0x298)]
    [Source("the step Wait_forLoadResource (4D8900) counts it down and goes on below 0; 0.5 for the kinds 1 and 2")]
    public float WaitTime;

    /// <summary>Opacity while the ghost fades out</summary>
    [FieldOffset(0x29C)]
    [Source("the step Wait_forFadeOut (4D8780) changes it and copies it to FadeOpacity of the ghost")]
    public float FadeOpacity;

    /// <summary>Change of FadeOpacity in a second</summary>
    [FieldOffset(0x2A0)]
    [Source("4D8700 sets -1; 4D8780 multiplies the frame time by it")]
    public float FadeRate;

    /// <summary>True if the ghost goes away by itself</summary>
    [FieldOffset(0x2A4)]
    [Source("constructor 4D6D00 clears it; the step Init_forBloodMessageGhost (4D8020) counts TimeLeft down only when it is set")]
    public bool HasTimeLimit;

    /// <summary>Seconds until the ghost goes away, used with HasTimeLimit</summary>
    [FieldOffset(0x2A8)]
    [Source("the step Wait_forLoadResource (4D8900) sets 10; 4D8020 ends the ghost below 0")]
    public float TimeLeft;
}
