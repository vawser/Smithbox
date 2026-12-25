using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSDisplayGhost. Shows one ghost in the world, such as the player who died at a box or who placed clear data</summary>
[GameClass("CS::CSDisplayGhost", Vtable = 0x2C19638, Size = 0x2C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2C0)]
public unsafe struct CSDisplayGhost
{
    [FieldOffset(0x0)]
    public CSStepLocal_CSDisplayGhost Base;

    /// <summary>Kind of ghost asked for, 1 to 6; 0 none</summary>
    [FieldOffset(0xA8)]
    [Source("763B11A stores 5; 4E32E0 copies it to Kind and clears it")]
    public byte RequestedKind;

    /// <summary>True if the ghost shown now is to go away, also to make room for the next one</summary>
    [FieldOffset(0xA9)]
    [Source("4E2810 sets it alone, 763B11A with a new request; 4E3010 starts to fade the ghost out on it")]
    public bool IsEndRequested;

    /// <summary>Place of the ghost</summary>
    [FieldOffset(0xB0)]
    [Source("763B11A stores its argument; 4E29A0 puts the ghost there")]
    public Vector4 Position;

    /// <summary>Rotation of the ghost, in radians</summary>
    [FieldOffset(0xC0)]
    [Source("763B11A stores the angle in the second number; 4E29A0 turns the ghost with it")]
    public Vector4 Rotation;

    /// <summary>Face of a player ghost, in the saved form</summary>
    [FieldOffset(0xD0)]
    [Source("4E29A0 has 20D590 load it into the face data of the player")]
    public fixed byte FaceBuffer[288];

    /// <summary>Weapons of a player ghost</summary>
    [FieldOffset(0x1F0)]
    [Source("4E29A0 makes a weapon item (6A04F0) of each and equips it in the slot of the same number")]
    public fixed int WeaponIds[16];

    /// <summary>Armour of a player ghost</summary>
    [FieldOffset(0x230)]
    [Source("4E29A0 makes an armour item (6A0340) of each and equips it")]
    public fixed int ProtectorIds[5];

    /// <summary>The ghost is of a player with the same group password</summary>
    [FieldOffset(0x270)]
    [Source("4E29A0 copies it to IsGroupMember of the ghost (ReplayGhostIns+7B6)")]
    public bool IsGroupMember;

    /// <summary>Animation asked for with the request</summary>
    [FieldOffset(0x274)]
    [Source("4E2700 stores its argument; 4E32E0 copies it to AnimId")]
    public int RequestedAnimId;

    /// <summary>Sign whose ghost was asked for; -1 none</summary>
    [FieldOffset(0x278)]
    [Source("inferred: same use as in ER: 4E32E0 copies it to SignId for the kinds 3 and 4, 4E2810 sets -1")]
    public int RequestedSignId;

    /// <summary>Role of the player shown by the sign; 31 none</summary>
    [FieldOffset(0x27C)]
    [Source("inferred: 4E29A0 copies it to the ghost for the kinds 3 and 4, the same place as RoleType in ER")]
    public byte RoleType;

    /// <summary>CharaInitParam row a player ghost is set up from</summary>
    [FieldOffset(0x280)]
    [Source("4E29A0 has E88090 read the CharaInitParam row and stores it in the player data (+E8)")]
    public int CharaInitParamId;

    /// <summary>Kind of the ghost shown now, the same numbers as RequestedKind</summary>
    [FieldOffset(0x284)]
    [Source("4E32E0 copies it from RequestedKind; 4E29A0 makes a player for 1, 3, 5 and 6 and a character for 2 and 4")]
    public byte Kind;

    /// <summary>The ghost of a player; null for none</summary>
    [FieldOffset(0x288)]
    [Source("4E29A0 has 5181B0 make it for the kinds 1, 3, 5 and 6; destructor 4E1990 frees it")]
    public ReplayGhostIns* PlayerGhost;

    /// <summary>The ghost of another character; null for none</summary>
    [FieldOffset(0x290)]
    [Source("4E29A0 has 5181A0 make it (4FCE20) for the kinds 2 and 4; destructor 4E1990 frees it")]
    public ReplayEnemyIns* CharacterGhost;

    /// <summary>Animation of the ghost shown now</summary>
    [FieldOffset(0x298)]
    [Source("4E2860 plays it on the ghost for the kinds 1, 2 and 6")]
    public int AnimId;

    /// <summary>Sign whose ghost is shown now</summary>
    [FieldOffset(0x29C)]
    [Source("inferred: 4E32E0 copies it from RequestedSignId; 4E30A0 fades five times as fast when the two differ")]
    public int SignId;

    /// <summary>Shortest time before the ghost appears, in seconds</summary>
    [FieldOffset(0x2A0)]
    [Source("4E3250 counts it down and goes on below 0; 0.5 for the kind 1")]
    public float WaitTime;

    /// <summary>Opacity while the ghost fades out</summary>
    [FieldOffset(0x2A4)]
    [Source("4E30A0 changes it and copies it to FadeOpacity of the ghost")]
    public float FadeOpacity;

    /// <summary>Change of FadeOpacity in a second</summary>
    [FieldOffset(0x2A8)]
    [Source("4E3010 sets -1; 4E30A0 multiplies the frame time by it")]
    public float FadeRate;

    /// <summary>True if the ghost goes away by itself</summary>
    [FieldOffset(0x2AC)]
    [Source("constructor 4E1400 clears it; 4E2860 counts TimeLeft down only when it is set")]
    public bool HasTimeLimit;

    /// <summary>Seconds until the ghost goes away, used with HasTimeLimit</summary>
    [FieldOffset(0x2B0)]
    [Source("4E3250 sets 10; 4E2860 ends the ghost below 0")]
    public float TimeLeft;
}
