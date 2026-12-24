using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::ChrIns. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::ChrIns", Vtable = 0x2A330D8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x578)]
public unsafe struct ChrIns
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ChrIns_18* Unk_18;
    [FieldOffset(0x20)] public byte Unk_20;
    [FieldOffset(0x28)] public ChrRes* ChrRes;
    [FieldOffset(0x30)] public uint Unk_30;
    [FieldOffset(0x38)] public uint Unk_38;
    [FieldOffset(0x48)] public ulong Unk_48;
    [FieldOffset(0x50)] public ulong Unk_50;
    [FieldOffset(0x58)] [Source("PlayerCtrl on a player")] public ChrCtrl* ChrCtrl;
    [FieldOffset(0x64)] public uint Unk_64;
    [FieldOffset(0x6C)] public byte Unk_6C;
    [FieldOffset(0x70)] public uint Unk_70;
    [FieldOffset(0x74)] public uint Unk_74;
    [FieldOffset(0x80)] public float Unk_80;
    [FieldOffset(0x84)] public float Unk_84;
    [FieldOffset(0x88)] public float Unk_88;
    [FieldOffset(0x8C)] public float Unk_8C;
    [FieldOffset(0x90)] public float Unk_90;
    [FieldOffset(0x94)] public float Unk_94;
    [FieldOffset(0x98)] public float Unk_98;
    [FieldOffset(0x9C)] public float Unk_9C;
    [FieldOffset(0xB0)] [Source("state machine 333 DT取得")] public float DeltaTime;
    [FieldOffset(0xB4)] public uint Unk_B4;
    [FieldOffset(0xC0)] public CSTargetVelocityRecorder* TargetVelocityRecorder;
    [FieldOffset(0xC9)] [Source("state machine 1118 ロック中か")] public byte IsLockedOn;
    [FieldOffset(0xD0)] public float Unk_D0;
    [FieldOffset(0xD4)] public float Unk_D4;
    [FieldOffset(0xD8)] public float Unk_D8;
    [FieldOffset(0xDC)] public float Unk_DC;
    [FieldOffset(0xE4)] public float Unk_E4;
    [FieldOffset(0xE8)] public float Unk_E8;
    [FieldOffset(0x178)] [Source("SpEffect give trace")] public SpecialEffect* SpecialEffect;
    [FieldOffset(0x190)] [Source("table of the character's modules")] public ChrModules* Modules;
    [FieldOffset(0x198)] public ChrIns_198* Unk_198;
    [FieldOffset(0x1B4)] public uint Unk_1B4;
    [FieldOffset(0x1B8)] public ulong Unk_1B8;
    [FieldOffset(0x1C0)] public uint Unk_1C0;

    /// <summary>Bit 5: FlyingMove (state machine 264 飛行移動状態取得)</summary>
    [FieldOffset(0x1C4)] public byte Flags_1C4;

    /// <summary>Bit 1: PrecisionAiming (state machine 234 精密射撃中か)</summary>
    [FieldOffset(0x1C5)] public byte Flags_1C5;
    [FieldOffset(0x1C6)] public byte Unk_1C6;
    [FieldOffset(0x1C7)] public byte Unk_1C7;
    [FieldOffset(0x1C8)] public byte Unk_1C8;
    [FieldOffset(0x1C9)] public byte Unk_1C9;
    [FieldOffset(0x1CA)] public byte Unk_1CA;
    [FieldOffset(0x1CC)] public uint Unk_1CC;
    [FieldOffset(0x1E8)] public uint Unk_1E8;
    [FieldOffset(0x1F0)] public ChrIns_1F0* Unk_1F0;
    [FieldOffset(0x1F8)] public ulong Unk_1F8;
    [FieldOffset(0x200)] public ulong Unk_200;
    [FieldOffset(0x208)] public uint Unk_208;
    [FieldOffset(0x20C)] public uint Unk_20C;
    [FieldOffset(0x238)] public ulong Unk_238;
    [FieldOffset(0x240)] public float Unk_240;
    [FieldOffset(0x244)] public float Unk_244;
    [FieldOffset(0x248)] public float Unk_248;
    [FieldOffset(0x24C)] public ulong Unk_24C;
    [FieldOffset(0x254)] public float Unk_254;
    [FieldOffset(0x259)] public byte Unk_259;
    [FieldOffset(0x25C)] public Vector4 Unk_25C;
    [FieldOffset(0x26C)] public Vector4 Unk_26C;
    [FieldOffset(0x27C)] public Vector4 Unk_27C;
    [FieldOffset(0x28C)] public Vector4 Unk_28C;
    [FieldOffset(0x29C)] public Vector4 Unk_29C;
    [FieldOffset(0x2AC)] public Vector4 Unk_2AC;
    [FieldOffset(0x2C0)] public ulong Unk_2C0;
    [FieldOffset(0x2C8)] public ulong Unk_2C8;
    [FieldOffset(0x2D8)] public ulong Unk_2D8;
    [FieldOffset(0x2E7)] public byte Unk_2E7;
    [FieldOffset(0x2E8)] public float Unk_2E8;
    [FieldOffset(0x308)] public ChrSlotSys ChrSlotSys;
    [FieldOffset(0x348)] public ChrIns_348* Unk_348;
    [FieldOffset(0x398)] public CSFD4LocationHkaPoseImporter* CSFD4LocationHkaPoseImporter;
    [FieldOffset(0x3A0)] public ulong Unk_3A0;
    [FieldOffset(0x3A8)] public CSFD4LocationHkaPoseImporter* CSFD4LocationHkaPoseImporter_3A8;
    [FieldOffset(0x3B0)] public CSFD4LocationAnimSkeletonToMdlObjIdxModifier* CSFD4LocationAnimSkeletonToMdlObjIdxModifier;
    [FieldOffset(0x3B8)] public ulong Unk_3B8;
    [FieldOffset(0x3C0)] public CSClothState ClothState;
    [FieldOffset(0x3F0)] public uint Unk_3F0;
    [FieldOffset(0x3F4)] public uint Unk_3F4;
    [FieldOffset(0x3F8)] public float Unk_3F8;
    [FieldOffset(0x3FC)] public float Unk_3FC;
    [FieldOffset(0x404)] public float Unk_404;
    [FieldOffset(0x40C)] public ulong Unk_40C;
    [FieldOffset(0x418)] public CSEzVoidTask_CSEzRabbitNoUpdateTask EzVoidTask_CSEzRabbitNoUpdateTask;
    [FieldOffset(0x448)] public CSEzVoidTask_CSEzRabbitNoUpdateTask EzVoidTask_CSEzRabbitNoUpdateTask_448;
    [FieldOffset(0x478)] public CSEzVoidTask_CSEzRabbitNoUpdateTask EzVoidTask_CSEzRabbitNoUpdateTask_478;
    [FieldOffset(0x4A8)] public CSEzVoidTask_CSEzRabbitNoUpdateTask EzVoidTask_CSEzRabbitNoUpdateTask_4A8;
    [FieldOffset(0x4D8)] public CSEzVoidTask_CSEzRabbitNoUpdateTask EzVoidTask_CSEzRabbitNoUpdateTask_4D8;
    [FieldOffset(0x508)] public CSEzVoidTask_CSEzRabbitNoUpdateTask EzVoidTask_CSEzRabbitNoUpdateTask_508;
    [FieldOffset(0x538)] public byte Unk_538;
    [FieldOffset(0x539)] public byte Unk_539;
    [FieldOffset(0x53A)] public byte Unk_53A;
    [FieldOffset(0x53B)] public byte Unk_53B;
    [FieldOffset(0x540)] public ulong Unk_540;
    [FieldOffset(0x54C)] public uint Unk_54C;
    [FieldOffset(0x550)] public uint Unk_550;
    [FieldOffset(0x560)] public ulong Unk_560;
    [FieldOffset(0x568)] public ulong Unk_568;
    [FieldOffset(0x570)] public ulong Unk_570;
}
