using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::ChrIns. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::ChrIns", Vtable = 0x284F478)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1F98)]
public unsafe struct ChrIns
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public uint Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public nint Unk_20;

    [FieldOffset(0x30)]
    public ChrRes* ChrRes;

    [FieldOffset(0x38)]
    public int Unk_38;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x50)]
    [Source("PlayerCtrl on a player")]
    public ChrCtrl* ChrCtrl;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x60)]
    public SprjChrTaeAnimEvent* ChrTaeAnimEvent;

    [FieldOffset(0x6C)]
    public uint Unk_6C;

    [FieldOffset(0x70)]
    [Source("state machine 1002 ゴーストか")]
    public uint ChrType;

    [FieldOffset(0x74)]
    public uint Unk_74;

    [FieldOffset(0x78)]
    public uint Unk_78;

    [FieldOffset(0x80)]
    public MdlMtx MdlMtx;

    [FieldOffset(0x100)]
    public FD4TimeTemplate_float FD4TimeTemplate_float;

    [FieldOffset(0x120)]
    public ChrIns_120* Unk_120;

    [FieldOffset(0x130)]
    public CSTargetVelocityRecorder TargetVelocityRecorder;

    [FieldOffset(0x1070)]
    [Source("state machine 1118 ロック中か")]
    public byte IsLockedOn;

    [FieldOffset(0x1090)]
    [Source("state machine 213 ロック角度状態を取得")]
    public uint LockAngleState;

    [FieldOffset(0x1094)]
    [Source("state machine 282 新ロック状態取得")]
    public uint NewLockState;

    [FieldOffset(0x1098)]
    public SprjClothState ClothState;

    [FieldOffset(0x10C8)]
    public uint Unk_10C8;

    [FieldOffset(0x10CC)]
    public uint Unk_10CC;

    [FieldOffset(0x10D0)]
    public float Unk_10D0;

    [FieldOffset(0x10D4)]
    public float Unk_10D4;

    [FieldOffset(0x10E0)]
    public float Unk_10E0;

    [FieldOffset(0x10E4)]
    public float Unk_10E4;

    /// <summary>vtable of an embedded NS_SPRJ::ChrBulletEmitterSlot, whose own fields aren't traced</summary>
    [FieldOffset(0x10E8)]
    public nint ChrBulletEmitterSlot;

    [FieldOffset(0x11C8)]
    [Source("SpEffect give trace")]
    public SpecialEffect* SpecialEffect;

    [FieldOffset(0x1A08)]
    public byte Unk_1A08;

    /// <summary>Bit 2: PrecisionAiming (state machine 234 精密射撃中か)</summary>
    [FieldOffset(0x1A09)]
    public byte Flags_1A09;
    public readonly bool PrecisionAiming => (Flags_1A09 >> 2 & 1) != 0;

    [FieldOffset(0x1A0A)]
    public byte Unk_1A0A;

    [FieldOffset(0x1A0B)]
    public byte Unk_1A0B;

    [FieldOffset(0x1A0C)]
    public byte Unk_1A0C;

    [FieldOffset(0x1A0D)]
    public byte Unk_1A0D;

    [FieldOffset(0x1A20)]
    public ChrIns_1A20* Unk_1A20;

    [FieldOffset(0x1A28)]
    public ulong Unk_1A28;

    [FieldOffset(0x1A40)]
    public float Unk_1A40;

    [FieldOffset(0x1A44)]
    public float Unk_1A44;

    [FieldOffset(0x1A48)]
    public float Unk_1A48;

    [FieldOffset(0x1A4C)]
    public float Unk_1A4C;

    [FieldOffset(0x1A50)]
    public float Unk_1A50;

    [FieldOffset(0x1A55)]
    public byte Unk_1A55;

    [FieldOffset(0x1A56)]
    public byte Unk_1A56;

    [FieldOffset(0x1A58)]
    public uint Unk_1A58;

    [FieldOffset(0x1A5C)]
    public uint Unk_1A5C;

    [FieldOffset(0x1A60)]
    public uint Unk_1A60;

    [FieldOffset(0x1A64)]
    public uint Unk_1A64;

    [FieldOffset(0x1A68)]
    public uint Unk_1A68;

    [FieldOffset(0x1A6C)]
    public uint Unk_1A6C;

    [FieldOffset(0x1A70)]
    public uint Unk_1A70;

    [FieldOffset(0x1A74)]
    public uint Unk_1A74;

    [FieldOffset(0x1A78)]
    public uint Unk_1A78;

    [FieldOffset(0x1A7C)]
    public uint Unk_1A7C;

    [FieldOffset(0x1A80)]
    public uint Unk_1A80;

    [FieldOffset(0x1A84)]
    public uint Unk_1A84;

    [FieldOffset(0x1A88)]
    public uint Unk_1A88;

    [FieldOffset(0x1A8C)]
    public uint Unk_1A8C;

    [FieldOffset(0x1A90)]
    public uint Unk_1A90;

    [FieldOffset(0x1A94)]
    public uint Unk_1A94;

    [FieldOffset(0x1A98)]
    public uint Unk_1A98;

    [FieldOffset(0x1A9C)]
    public uint Unk_1A9C;

    [FieldOffset(0x1AA0)]
    public uint Unk_1AA0;

    [FieldOffset(0x1AA4)]
    public uint Unk_1AA4;

    [FieldOffset(0x1AA8)]
    public uint Unk_1AA8;

    [FieldOffset(0x1AAC)]
    public uint Unk_1AAC;

    [FieldOffset(0x1AB0)]
    public uint Unk_1AB0;

    [FieldOffset(0x1AB4)]
    public uint Unk_1AB4;

    [FieldOffset(0x1AB8)]
    public uint Unk_1AB8;

    [FieldOffset(0x1AC1)]
    public byte Unk_1AC1;

    [FieldOffset(0x1AC8)]
    public ulong Unk_1AC8;

    [FieldOffset(0x1ADC)]
    public byte Unk_1ADC;

    [FieldOffset(0x1ADD)]
    public ushort Unk_1ADD;

    [FieldOffset(0x1AE0)]
    public ChrAttachSys ChrAttachSys;

    [FieldOffset(0x1B20)]
    public ulong Unk_1B20;

    [FieldOffset(0x1B34)]
    public float Unk_1B34;

    [FieldOffset(0x1B38)]
    public byte Unk_1B38;

    [FieldOffset(0x1B80)]
    public byte Unk_1B80;

    [FieldOffset(0x1B84)]
    public float Unk_1B84;

    [FieldOffset(0x1B89)]
    public byte Unk_1B89;

    [FieldOffset(0x1B8C)]
    public float Unk_1B8C;

    [FieldOffset(0x1B90)]
    public float Unk_1B90;

    [FieldOffset(0x1B94)]
    public byte Unk_1B94;

    [FieldOffset(0x1B96)]
    public byte Unk_1B96;

    [FieldOffset(0x1BA0)]
    public SprjEzVoidTask_SprjEzRabbitNoUpdateTask EzVoidTask_SprjEzRabbitNoUpdateTask;

    [FieldOffset(0x1BD0)]
    public SprjEzVoidTask_SprjEzRabbitNoUpdateTask EzVoidTask_SprjEzRabbitNoUpdateTask_1BD0;

    [FieldOffset(0x1C00)]
    public SprjEzVoidTask_SprjEzRabbitNoUpdateTask EzVoidTask_SprjEzRabbitNoUpdateTask_1C00;

    [FieldOffset(0x1C30)]
    public SprjEzVoidTask_SprjEzRabbitNoUpdateTask EzVoidTask_SprjEzRabbitNoUpdateTask_1C30;

    [FieldOffset(0x1C60)]
    public SprjEzVoidTask_SprjEzRabbitNoUpdateTask EzVoidTask_SprjEzRabbitNoUpdateTask_1C60;

    [FieldOffset(0x1C90)]
    public SprjEzVoidTask_SprjEzRabbitNoUpdateTask EzVoidTask_SprjEzRabbitNoUpdateTask_1C90;

    [FieldOffset(0x1CC0)]
    public SprjEzVoidTask_SprjEzRabbitNoUpdateTask EzVoidTask_SprjEzRabbitNoUpdateTask_1CC0;

    [FieldOffset(0x1CF0)]
    public SprjEzVoidTask_SprjEzRabbitNoUpdateTask EzVoidTask_SprjEzRabbitNoUpdateTask_1CF0;

    [FieldOffset(0x1D20)]
    public SprjEzVoidTask_SprjEzRabbitNoUpdateTask EzVoidTask_SprjEzRabbitNoUpdateTask_1D20;

    [FieldOffset(0x1D50)]
    public SprjEzVoidTask_SprjEzRabbitNoUpdateTask EzVoidTask_SprjEzRabbitNoUpdateTask_1D50;

    [FieldOffset(0x1D80)]
    public SprjEzVoidTask_SprjEzRabbitNoUpdateTask EzVoidTask_SprjEzRabbitNoUpdateTask_1D80;

    [FieldOffset(0x1DB0)]
    public SprjEzVoidTask_SprjEzRabbitNoUpdateTask EzVoidTask_SprjEzRabbitNoUpdateTask_1DB0;

    [FieldOffset(0x1DE0)]
    public SprjEzVoidTask_SprjEzRabbitNoUpdateTask EzVoidTask_SprjEzRabbitNoUpdateTask_1DE0;

    [FieldOffset(0x1E10)]
    public SprjEzVoidTask_SprjEzRabbitNoUpdateTask EzVoidTask_SprjEzRabbitNoUpdateTask_1E10;

    [FieldOffset(0x1E40)]
    public SprjEzVoidTask_SprjEzRabbitNoUpdateTask EzVoidTask_SprjEzRabbitNoUpdateTask_1E40;

    [FieldOffset(0x1E70)]
    public SprjEzVoidTask_SprjEzRabbitNoUpdateTask EzVoidTask_SprjEzRabbitNoUpdateTask_1E70;

    [FieldOffset(0x1EA0)]
    public SprjEzVoidTask_SprjEzRabbitNoUpdateTask EzVoidTask_SprjEzRabbitNoUpdateTask_1EA0;

    [FieldOffset(0x1ED8)]
    public ulong Unk_1ED8;

    [FieldOffset(0x1F38)]
    public ulong Unk_1F38;

    [FieldOffset(0x1F40)]
    public float Unk_1F40;

    [FieldOffset(0x1F44)]
    public float Unk_1F44;

    [FieldOffset(0x1F48)]
    public float Unk_1F48;

    [FieldOffset(0x1F50)]
    public byte Unk_1F50;

    [FieldOffset(0x1F54)]
    public float Unk_1F54;

    [FieldOffset(0x1F58)]
    public float Unk_1F58;

    [FieldOffset(0x1F5C)]
    public float Unk_1F5C;

    [FieldOffset(0x1F60)]
    public float Unk_1F60;

    [FieldOffset(0x1F64)]
    public float Unk_1F64;

    [FieldOffset(0x1F68)]
    public byte Unk_1F68;

    [FieldOffset(0x1F6C)]
    public ulong Unk_1F6C;

    [FieldOffset(0x1F78)]
    public ulong Unk_1F78;

    [FieldOffset(0x1F80)]
    public ulong Unk_1F80;

    [FieldOffset(0x1F90)]
    [Source("table of the character's modules")]
    public ChrModules* Modules;
}
