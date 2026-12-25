using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::PlayerIns</summary>
[GameClass("CS::PlayerIns", Vtable = 0x38A9858, Size = 0x4BA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x4BA0)]
public unsafe struct PlayerIns
{
    [FieldOffset(0x0)]
    public ChrIns Base;

    /// <summary>Data of this player.</summary>
    [FieldOffset(0x4700)]
    [Source("constructor B61FF0 sets it and reads the player's data through it")]
    public PlayerGameData* PlayerGameData;

    /// <summary>Control by the game itself.</summary>
    [FieldOffset(0x4710)]
    [Source("constructor B61FF0 makes it")]
    public ComManipulator* ComManipulator;

    /// <summary>Control of an AI character that another player's game moves.</summary>
    [FieldOffset(0x4718)]
    [Source("constructor B61FF0 makes it")]
    public NetAIManipulator* NetAiManipulator;

    /// <summary>Connection of the player.</summary>
    [FieldOffset(0x4720)]
    [Source("constructor B61FF0 calls 15153E0 with it")]
    public PlayerSessionHolder SessionHolder;

    /// <summary>Not named yet. Seen: address passed as rcx to 114EE00; copied to another object.</summary>
    [FieldOffset(0x4748)]
    public ulong Unk_4748;

    /// <summary>Not named yet. Seen: used in ESD function 317 ; copied to another object; set to 0.</summary>
    [FieldOffset(0x4754)]
    public uint Unk_4754;

    /// <summary>The equipment changed and the model has to be put together again.</summary>
    [FieldOffset(0x4758)]
    [Source("B6C2D0 sets it, B73270 clears it")]
    public bool IsAsmChanged;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss CS::PlayerIns+4760); set to 0.</summary>
    [FieldOffset(0x4760)]
    public float Unk_4760;

    /// <summary>Seconds the main player has been outside the box around the map; 2 destroy the AC.</summary>
    [FieldOffset(0x4764)]
    [Source("B730F0 adds the frame time while the position is outside the box that C26A20 tests, and kills the character (739670) above 2")]
    public float OutOfBoundsTime;

    /// <summary>Not named yet. Seen: set to argument xmm1; used in mulss with a calculation with CS::ChrIns+4040 ActivateOpacity; used in mulss with a calculation with CS::ChrIns+4038 FrameOpacity.</summary>
    [FieldOffset(0x4768)]
    public float Unk_4768;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x476C)]
    public byte Unk_476C;

    /// <summary>Not named yet. Seen: compared with the result of 740B50.</summary>
    [FieldOffset(0x476D)]
    public byte Unk_476D;

    /// <summary>Not named yet. Seen: set to the result of 2923280; compared with 0; passed as rcx to 14E2850.</summary>
    [FieldOffset(0x4770)]
    public ulong Unk_4770;

    /// <summary>Receives the hits that other players landed on this player.</summary>
    [FieldOffset(0x4778)]
    [Source("B73270 gives it to 888A80, which takes the received hits from it one by one")]
    public nint DamagePacketReader;

    /// <summary>Receives the SpEffects that other players put on this player.</summary>
    [FieldOffset(0x4780)]
    [Source("B70810 takes the received SpEffect rows from it one by one and applies them")]
    public nint SpEffectPacketReader;

    /// <summary>Not named yet. Seen: set to a new object of 10h bytes; compared with 0; points to an object: reads its +8 (UInt64).</summary>
    [FieldOffset(0x4788)]
    public PlayerIns_4788* Unk_4788;

    /// <summary>SpEffects of the first kind of equipped extras, 5 slots.</summary>
    [FieldOffset(0x4790)]
    [Source("B6EC00 fills its 5 slots")]
    public RngSpEffectEquipCtrl* RngSpEffectEquipCtrl;

    /// <summary>SpEffects of the weapons, 4 slots.</summary>
    [FieldOffset(0x4798)]
    [Source("B6EC00 fills its 4 slots")]
    public WepSpEffectEquipCtrl* WepSpEffectEquipCtrl;

    /// <summary>SpEffects of the frame and inner parts, 14 slots.</summary>
    [FieldOffset(0x47A0)]
    [Source("B6EC00 fills its 14 slots")]
    public ProSpEffectEquipCtrl* ProSpEffectEquipCtrl;

    /// <summary>SpEffects of the NpcParam row.</summary>
    [FieldOffset(0x47A8)]
    [Source("B6EC00 fills it when the character has an NpcParam row")]
    public NpcSpEffectEquipCtrl* PlayerNpcSpEffectEquipCtrl;

    /// <summary>Not named yet. Seen: set to the result of 46D410; returned by B679A0 virtual CS::PlayerIns[320].</summary>
    [FieldOffset(0x47B0)]
    public uint Unk_47B0;

    /// <summary>Not named yet. Seen: compared with 0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0.</summary>
    [FieldOffset(0x47D0)]
    public ulong Unk_47D0;

    /// <summary>The AC is drawn from its parts and not from one whole model.</summary>
    [FieldOffset(0x47D8)]
    [Source("virtual 170 (B71850) shows AsmModelIns and hides ModelIns when set")]
    public bool IsAsmModelUsed;

    /// <summary>The files of the parts are loaded.</summary>
    [FieldOffset(0x47D9)]
    [Source("B6D440 sets it once the files are there; 1270350 waits for it")]
    public bool IsAsmModelResLoaded;

    /// <summary>Equipment worn, as used to build the model.</summary>
    [FieldOffset(0x47E0)]
    [Source("B73270 copies the equipment of PlayerGameData into it (6F6010)")]
    public ChrAsm* ChrAsm;

    /// <summary>Not named yet. Seen: set to the result of 10D77D0; compared with 0; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x47E8)]
    public PlayerIns_47E8* Unk_47E8;

    /// <summary>
    /// Files of the models of the parts.<br/>
    /// Points to a CS::ChrAsmModelRes<br/>
    /// </summary>
    [FieldOffset(0x47F0)]
    [Source("B69CF0 makes it (10D77D0)")]
    public nint AsmModelRes;

    /// <summary>Model put together from the AC parts and weapons.</summary>
    [FieldOffset(0x47F8)]
    [Source("constructor; B71850 shows it; B6B950 fades the repair effect on it")]
    public CSChrAsmModelIns* AsmModelIns;

    /// <summary>Scales of the body.</summary>
    [FieldOffset(0x4808)]
    [Source("B73270 copies seven values from PlayerGameData")]
    public fixed float BodyScales[7];

    /// <summary>Not named yet. Seen: set to a new object of 10h bytes; points to an object: reads its +0 (UInt64); passed as rcx to virtual 0 of CS::PlayerIns+4828.</summary>
    [FieldOffset(0x4828)]
    public PlayerIns_4828* Unk_4828;

    /// <summary>Not named yet. Seen: is an index into a table; used in sub with CS::PlayerIns+4848; used in sub with CS::PlayerIns+4840.</summary>
    [FieldOffset(0x4838)]
    public ulong Unk_4838;

    /// <summary>Not named yet. Seen: compared with CS::PlayerIns+4848; add 20h; sub CS::PlayerIns+4838.</summary>
    [FieldOffset(0x4840)]
    public ulong Unk_4840;

    /// <summary>Not named yet. Seen: compared with CS::PlayerIns+4840; sub CS::PlayerIns+4838; sub CS::PlayerIns+4840.</summary>
    [FieldOffset(0x4848)]
    public ulong Unk_4848;

    /// <summary>Not named yet. Seen: is an index into a table; points to a table of 1-byte steps (UInt32); points to a table of 1-byte steps (Float32).</summary>
    [FieldOffset(0x48D8)]
    public ulong Unk_48D8;

    /// <summary>Not named yet. Seen: compared with CS::PlayerIns+48E8; used in sub with CS::PlayerIns+48E8; add 20h.</summary>
    [FieldOffset(0x48E0)]
    public ulong Unk_48E0;

    /// <summary>Not named yet. Seen: compared with CS::PlayerIns+48E0; sub CS::PlayerIns+48D8; sub CS::PlayerIns+48E0.</summary>
    [FieldOffset(0x48E8)]
    public ulong Unk_48E8;

    /// <summary>Not named yet. Seen: address passed as rcx to 303CC04; address passed as rcx to 303C75C; passed as r9 to 10E10C0.</summary>
    [FieldOffset(0x4970)]
    public uint Unk_4970;

    [FieldOffset(0x4974)]
    public uint Unk_4974;

    /// <summary>Not named yet. Seen: passed as xmm0 to 10E10C0; set to 0.</summary>
    [FieldOffset(0x4980)]
    public float Unk_4980;

    /// <summary>Seconds counted down from 10 after the AC was made. Without effect in this game.</summary>
    [FieldOffset(0x4A10)]
    [Source("the constructor sets 10; B73270 counts it down; nothing else reads it")]
    public float SpawnTimeLeft;

    /// <summary>Seconds left of the glow over the model for a repair kit or a respawn.</summary>
    [FieldOffset(0x4A14)]
    [Source("B6B950 (repair) and B6BA60 (respawn) set it; B6C500 counts it down and works out the strength")]
    public float BodyEffectTimeLeft;

    /// <summary>Seconds the glow stays at full strength.</summary>
    [FieldOffset(0x4A18)]
    [Source("B6B950: TentativePlayerParam.repair_effectTime; B6BA60: the whole time less two fades")]
    public float BodyEffectHoldTime;

    /// <summary>Length of the respawn glow with both fades (seconds); 0 while the glow is that of a repair kit.</summary>
    [FieldOffset(0x4A1C)]
    [Source("B6BA60 sets it to the same value as BodyEffectTimeLeft; B6C500 takes the respawn params when it is above 0, else the repair params, and clears it at the end")]
    public float BodyEffectTotalTime;

    /// <summary>Seconds the player has been waiting to respawn in online play.</summary>
    [FieldOffset(0x4A20)]
    [Source("B748E0 adds the frame time and compares it with NetworkParam.AWRespawnCoolTime")]
    public float RespawnCoolTime;

    /// <summary>How much of the wait for the respawn has passed, 0 to 255.</summary>
    [FieldOffset(0x4A24)]
    [Source("B6AAD0 stores the share of the wait times 255; getter B67FC0 for the HUD")]
    public byte RespawnCoolRate;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x4A25)]
    public byte Unk_4A25;

    /// <summary>Not named yet. Seen: compared with 0; or a calculation with the result of 9039D0; set to 0.</summary>
    [FieldOffset(0x4A48)]
    public uint Unk_4A48;

    /// <summary>Position of the second character the player aims at. Nothing found picks a second target.</summary>
    [FieldOffset(0x4A50)]
    [Source("C33CC0 stores the position of LockTgtMan.SecondAimTarget; virtual 680 (B68330) hands it out for slots 0, 2 and 4 while SecondTargetHandle is not -1, else ChrIns.TargetPosition")]
    public Vector4 SecondTargetPosition;

    /// <summary>Handle of the second character the player aims at, -1 for none. Nothing found picks a second target.</summary>
    [FieldOffset(0x4A60)]
    [Source("C33CC0 stores the character of LockTgtMan.SecondAimTarget, -1 without one; virtual 6B8 (B682E0) uses it when TargetHandle and ThirdTargetHandle are both -1")]
    public ulong SecondTargetHandle;

    /// <summary>Position of the third character the player aims at. Nothing found picks a third target.</summary>
    [FieldOffset(0x4A70)]
    [Source("C33CC0 stores the position of LockTgtMan.ThirdAimTarget; virtual 680 (B68330) hands it out for slots 1, 3 and 5 while ThirdTargetHandle is not -1, else ChrIns.TargetPosition")]
    public Vector4 ThirdTargetPosition;

    /// <summary>Handle of the third character the player aims at, -1 for none. Nothing found picks a third target.</summary>
    [FieldOffset(0x4A80)]
    [Source("C33CC0 stores the character of LockTgtMan.ThirdAimTarget, -1 without one; virtual 6B8 (B682E0) uses it when TargetHandle is -1")]
    public ulong ThirdTargetHandle;

    /// <summary>vtable of an embedded CS::CSEzRabbitNoUpdateTask, whose own fields aren't traced</summary>
    [FieldOffset(0x4A90)]
    public nint EzRabbitNoUpdateTask;

    /// <summary>Not named yet. Seen: set to argument rcx.</summary>
    [FieldOffset(0x4AB0)]
    public PlayerIns* Unk_4AB0;

    /// <summary>Not named yet. Seen: bits 8 tested; bits 10h tested; bits 40h tested.</summary>
    [FieldOffset(0x4AC4)]
    public byte Unk_4AC4;

    /// <summary>Bit 6: IsRespawnCoolTimeRunning. The wait for the respawn is running (B748E0 sets and clears it with the received byte)</summary>
    [FieldOffset(0x4AC5)]
    public byte Flags_4AC5;
    public readonly bool IsRespawnCoolTimeRunning => (Flags_4AC5 >> 6 & 1) != 0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual B8; points to an object: calls its virtual 110.</summary>
    [FieldOffset(0x4AE8)]
    public ulong Unk_4AE8;

    /// <summary>Puts the player back after a fall out of the map.</summary>
    [FieldOffset(0x4B30)]
    [Source("B73E20 updates it (B6C3A0); B6A3B0")]
    public FallOutRespawn Respawn;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x4B63)]
    public byte Unk_4B63;

    /// <summary>Not named yet. Seen: set to a new object of D0h bytes; passed as rcx to 2ED5E30; passed as rcx to 48F120.</summary>
    [FieldOffset(0x4B70)]
    public PlayerIns_4B70* Unk_4B70;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x4B78)]
    public byte Unk_4B78;

    /// <summary>Not named yet. Seen: set to 1f.</summary>
    [FieldOffset(0x4B7C)]
    public float Unk_4B7C;

    /// <summary>Not named yet. Seen: returned by B679C0 virtual CS::PlayerIns[1A8].</summary>
    [FieldOffset(0x4B8C)]
    public uint Unk_4B8C;

    /// <summary>Not named yet. Seen: set to the result of 1546E40; returned by B66920 virtual CS::PlayerIns[860].</summary>
    [FieldOffset(0x4B90)]
    public uint Unk_4B90;
}
