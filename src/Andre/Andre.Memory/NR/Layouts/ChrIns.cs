using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::ChrIns. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::ChrIns", Vtable = 0x2C0BA90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x594)]
public unsafe struct ChrIns
{
    [FieldOffset(0x0)] public FieldInsBase Base;
    [FieldOffset(0x38)] public uint Unk_38;
    [FieldOffset(0x3C)] public uint Unk_3C;
    [FieldOffset(0x40)] public uint Unk_40;
    [FieldOffset(0x44)] public uint Unk_44;
    [FieldOffset(0x50)] public WorldChrMan_17520* Unk_50;
    [FieldOffset(0x58)] public ulong Unk_58;
    [FieldOffset(0x60)] [Source("PlayerCtrl on a player")] public ChrCtrl* ChrCtrl;
    [FieldOffset(0x6C)] public uint Unk_6C;
    [FieldOffset(0x70)] public uint Unk_70;
    [FieldOffset(0x74)] public byte Unk_74;
    [FieldOffset(0x78)] public uint Unk_78;
    [FieldOffset(0x7C)] public uint Unk_7C;
    [FieldOffset(0x80)] public Vector4 Unk_80;
    [FieldOffset(0x90)] public Vector4 Unk_90;
    [FieldOffset(0xB0)] [Source("state machine 333 DT取得")] public float DeltaTime;
    [FieldOffset(0xB4)] public uint Unk_B4;
    [FieldOffset(0xC8)] public CSTargetVelocityRecorder* TargetVelocityRecorder;
    [FieldOffset(0xD0)] public byte Unk_D0;
    [FieldOffset(0xD1)] [Source("state machine 1118 ロック中か")] public byte IsLockedOn;
    [FieldOffset(0xE0)] public float Unk_E0;
    [FieldOffset(0xE4)] public float Unk_E4;
    [FieldOffset(0xE8)] public float Unk_E8;
    [FieldOffset(0xEC)] public float Unk_EC;
    [FieldOffset(0xF4)] public float Unk_F4;
    [FieldOffset(0xF8)] public float Unk_F8;
    [FieldOffset(0x190)] [Source("SpEffect give trace")] public SpecialEffect* SpecialEffect;
    [FieldOffset(0x1B0)] public uint Unk_1B0;
    [FieldOffset(0x1B8)] [Source("table of the character's modules")] public ChrModules* Modules;
    [FieldOffset(0x1C0)] public ChrIns_1C0* Unk_1C0;
    [FieldOffset(0x1DC)] public uint Unk_1DC;
    [FieldOffset(0x1E0)] public ulong Unk_1E0;
    [FieldOffset(0x1E8)] public uint Unk_1E8;
    [FieldOffset(0x1EC)] public float Unk_1EC;
    [FieldOffset(0x1F0)] [Source("state machine 399 被弱点属性攻撃値を取得")] public ushort WeakAttributeAttack;

    /// <summary>Bit 5: FlyingMove (state machine 264 飛行移動状態取得)</summary>
    [FieldOffset(0x1F2)] public byte Flags_1F2;
    public readonly bool FlyingMove => (Flags_1F2 >> 5 & 1) != 0;

    /// <summary>Bit 1: PrecisionAiming (state machine 234 精密射撃中か)</summary>
    [FieldOffset(0x1F3)] public byte Flags_1F3;
    public readonly bool PrecisionAiming => (Flags_1F3 >> 1 & 1) != 0;
    [FieldOffset(0x1F4)] public byte Unk_1F4;
    [FieldOffset(0x1F5)] public byte Unk_1F5;
    [FieldOffset(0x1F6)] public byte Unk_1F6;
    [FieldOffset(0x1F7)] public byte Unk_1F7;
    [FieldOffset(0x1F8)] public byte Unk_1F8;
    [FieldOffset(0x1F9)] public byte Unk_1F9;
    [FieldOffset(0x1FA)] public byte Unk_1FA;
    [FieldOffset(0x1FB)] public byte Unk_1FB;
    [FieldOffset(0x200)] public Vector4 Unk_200;
    [FieldOffset(0x210)] public uint Unk_210;
    [FieldOffset(0x214)] public uint Unk_214;
    [FieldOffset(0x218)] public float Unk_218;
    [FieldOffset(0x220)] public ChrIns_220* Unk_220;
    [FieldOffset(0x228)] public NpcSpEffectEquipCtrl* NpcSpEffectEquipCtrl;
    [FieldOffset(0x230)] public NpcSpEffectEquipCtrl* NpcSpEffectEquipCtrl_230;
    [FieldOffset(0x238)] public uint Unk_238;
    [FieldOffset(0x244)] public float Unk_244;
    [FieldOffset(0x248)] public uint Unk_248;
    [FieldOffset(0x24C)] public uint Unk_24C;
    [FieldOffset(0x268)] public ulong Unk_268;
    [FieldOffset(0x270)] public ulong Unk_270;
    [FieldOffset(0x278)] public float Unk_278;
    [FieldOffset(0x27C)] public ulong Unk_27C;
    [FieldOffset(0x284)] public float Unk_284;
    [FieldOffset(0x289)] public byte Unk_289;
    [FieldOffset(0x28C)] public Vector4 Unk_28C;
    [FieldOffset(0x29C)] public Vector4 Unk_29C;
    [FieldOffset(0x2AC)] public Vector4 Unk_2AC;
    [FieldOffset(0x2BC)] public Vector4 Unk_2BC;
    [FieldOffset(0x2CC)] public Vector4 Unk_2CC;
    [FieldOffset(0x2DC)] public Vector4 Unk_2DC;
    [FieldOffset(0x2F0)] public ulong Unk_2F0;
    [FieldOffset(0x2F8)] public ulong Unk_2F8;
    [FieldOffset(0x308)] public ulong Unk_308;
    [FieldOffset(0x314)] public byte Unk_314;
    [FieldOffset(0x317)] public byte Unk_317;
    [FieldOffset(0x318)] public float Unk_318;
    [FieldOffset(0x338)] public ulong Unk_338;
    [FieldOffset(0x348)] public ulong Unk_348;
    [FieldOffset(0x378)] public ChrIns_378* Unk_378;
    [FieldOffset(0x380)] public float Unk_380;
    [FieldOffset(0x384)] public byte Unk_384;
    [FieldOffset(0x3B8)] public CSFD4LocationHkaPoseImporter* CSFD4LocationHkaPoseImporter;
    [FieldOffset(0x3C0)] public CSFD4LocationHkaPoseImporter* CSFD4LocationHkaPoseImporter_3C0;
    [FieldOffset(0x3C8)] public CSFD4LocationAnimSkeletonToMdlObjIdxModifier* CSFD4LocationAnimSkeletonToMdlObjIdxModifier;
    [FieldOffset(0x3D0)] public CSFD4LocationAnimSkeletonToMdlObjIdxModifier* CSFD4LocationAnimSkeletonToMdlObjIdxModifier_3D0;

    /// <summary>vtable of an embedded CS::CSClothState, whose own fields aren't traced</summary>
    [FieldOffset(0x3D8)] public nint ClothState;
    [FieldOffset(0x408)] public uint Unk_408;
    [FieldOffset(0x40C)] public uint Unk_40C;
    [FieldOffset(0x410)] public float Unk_410;
    [FieldOffset(0x414)] public float Unk_414;
    [FieldOffset(0x41C)] public float Unk_41C;
    [FieldOffset(0x424)] public ulong Unk_424;
    [FieldOffset(0x430)] public CSEzVoidTask_CSEzRabbitNoUpdateTask EzVoidTask_CSEzRabbitNoUpdateTask;
    [FieldOffset(0x460)] public CSEzVoidTask_CSEzRabbitNoUpdateTask EzVoidTask_CSEzRabbitNoUpdateTask_460;
    [FieldOffset(0x490)] public CSEzVoidTask_CSEzRabbitNoUpdateTask EzVoidTask_CSEzRabbitNoUpdateTask_490;
    [FieldOffset(0x4C0)] public CSEzVoidTask_CSEzRabbitNoUpdateTask EzVoidTask_CSEzRabbitNoUpdateTask_4C0;
    [FieldOffset(0x4F0)] public CSEzVoidTask_CSEzRabbitNoUpdateTask EzVoidTask_CSEzRabbitNoUpdateTask_4F0;
    [FieldOffset(0x520)] public CSEzVoidTask_CSEzRabbitNoUpdateTask EzVoidTask_CSEzRabbitNoUpdateTask_520;
    [FieldOffset(0x550)] public byte Unk_550;
    [FieldOffset(0x551)] public byte Unk_551;
    [FieldOffset(0x552)] public byte Unk_552;
    [FieldOffset(0x553)] public byte Unk_553;
    [FieldOffset(0x558)] public ulong Unk_558;
    [FieldOffset(0x564)] public uint Unk_564;
    [FieldOffset(0x570)] public ulong Unk_570;
    [FieldOffset(0x578)] public ulong Unk_578;
    [FieldOffset(0x580)] public ulong Unk_580;
    [FieldOffset(0x58C)] public ulong Unk_58C;
}
