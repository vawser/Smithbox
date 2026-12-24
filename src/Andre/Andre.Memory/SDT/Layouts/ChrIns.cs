using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::ChrIns. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::ChrIns", Vtable = 0x2A22948)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2000)]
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
    public ChrIns_20* Unk_20;

    [FieldOffset(0x30)]
    public ChrRes* ChrRes;

    [FieldOffset(0x38)]
    public uint Unk_38;

    [FieldOffset(0x3C)]
    public uint Unk_3C;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x50)]
    [Source("PlayerCtrl on a player")]
    public ChrCtrl* ChrCtrl;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x60)]
    public SprjChrTaeAnimEvent* ChrTaeAnimEvent;

    [FieldOffset(0x70)]
    [Source("state machine 1002 ゴーストか")]
    public uint ChrType;

    [FieldOffset(0x74)]
    public uint Unk_74;

    [FieldOffset(0x78)]
    public uint Unk_78;

    [FieldOffset(0x80)]
    public SprjFD4MdlMtx MdlMtx;

    [FieldOffset(0xE0)]
    public Vector4 Unk_E0;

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
    public ulong Unk_10D0;

    /// <summary>vtable of an embedded NS_SPRJ::ChrBulletEmitterSlot, whose own fields aren't traced</summary>
    [FieldOffset(0x10E0)]
    public nint ChrBulletEmitterSlot;

    [FieldOffset(0x11D0)]
    [Source("SpEffect give trace")]
    public SpecialEffect* SpecialEffect;

    [FieldOffset(0x1A10)]
    public byte Unk_1A10;

    /// <summary>Bit 0: PrecisionAiming (state machine 234 精密射撃中か)</summary>
    [FieldOffset(0x1A11)]
    public byte Flags_1A11;
    public readonly bool PrecisionAiming => (Flags_1A11 >> 0 & 1) != 0;

    [FieldOffset(0x1A12)]
    public byte Unk_1A12;

    [FieldOffset(0x1A13)]
    public byte Unk_1A13;

    [FieldOffset(0x1A14)]
    public byte Unk_1A14;

    [FieldOffset(0x1A15)]
    public byte Unk_1A15;

    [FieldOffset(0x1A16)]
    public byte Unk_1A16;

    [FieldOffset(0x1A18)]
    public float Unk_1A18;

    [FieldOffset(0x1A24)]
    public uint Unk_1A24;

    [FieldOffset(0x1A28)]
    public ChrIns_1A28* Unk_1A28;

    [FieldOffset(0x1A34)]
    public uint Unk_1A34;

    [FieldOffset(0x1A40)]
    public byte Unk_1A40;

    [FieldOffset(0x1A44)]
    public float Unk_1A44;

    [FieldOffset(0x1A48)]
    public ulong Unk_1A48;

    [FieldOffset(0x1A50)]
    public float Unk_1A50;

    [FieldOffset(0x1A54)]
    public float Unk_1A54;

    [FieldOffset(0x1A58)]
    public float Unk_1A58;

    [FieldOffset(0x1A5D)]
    public byte Unk_1A5D;

    [FieldOffset(0x1A5E)]
    public byte Unk_1A5E;

    [FieldOffset(0x1A5F)]
    public byte Unk_1A5F;

    [FieldOffset(0x1A60)]
    public uint Unk_1A60;

    [FieldOffset(0x1A68)]
    public Vector4 Unk_1A68;

    [FieldOffset(0x1A78)]
    public Vector4 Unk_1A78;

    [FieldOffset(0x1A88)]
    public Vector4 Unk_1A88;

    [FieldOffset(0x1A98)]
    public Vector4 Unk_1A98;

    [FieldOffset(0x1AA8)]
    public Vector4 Unk_1AA8;

    [FieldOffset(0x1AB8)]
    public Vector4 Unk_1AB8;

    [FieldOffset(0x1AC8)]
    public uint Unk_1AC8;

    [FieldOffset(0x1ACD)]
    [Source("state machine 3040 マップ視界タイプ取得; the low 4 bits")]
    public byte MapVisibilityType;

    [FieldOffset(0x1AD8)]
    public ulong Unk_1AD8;

    [FieldOffset(0x1AE8)]
    public ulong Unk_1AE8;

    [FieldOffset(0x1AF4)]
    public byte Unk_1AF4;

    [FieldOffset(0x1AF5)]
    public ushort Unk_1AF5;

    [FieldOffset(0x1B00)]
    public float Unk_1B00;

    [FieldOffset(0x1B04)]
    public float Unk_1B04;

    [FieldOffset(0x1B08)]
    public float Unk_1B08;

    [FieldOffset(0x1B10)]
    public float Unk_1B10;

    [FieldOffset(0x1B14)]
    public float Unk_1B14;

    [FieldOffset(0x1B18)]
    public float Unk_1B18;

    [FieldOffset(0x1B20)]
    public float Unk_1B20;

    [FieldOffset(0x1B24)]
    public float Unk_1B24;

    [FieldOffset(0x1B30)]
    public float Unk_1B30;

    [FieldOffset(0x1B34)]
    public byte Unk_1B34;

    [FieldOffset(0x1B40)]
    public ChrAttachSys ChrAttachSys;

    [FieldOffset(0x1B88)]
    public ulong Unk_1B88;

    [FieldOffset(0x1B94)]
    public float Unk_1B94;

    [FieldOffset(0x1B98)]
    public byte Unk_1B98;

    [FieldOffset(0x1BE8)]
    public byte Unk_1BE8;

    [FieldOffset(0x1BEC)]
    public byte Unk_1BEC;

    [FieldOffset(0x1BF0)]
    public float Unk_1BF0;

    [FieldOffset(0x1BF4)]
    public float Unk_1BF4;

    [FieldOffset(0x1BF8)]
    public byte Unk_1BF8;

    [FieldOffset(0x1BFA)]
    public byte Unk_1BFA;

    [FieldOffset(0x1C00)]
    public SprjEzVoidTask_SprjEzRabbitNoUpdateTask EzVoidTask_SprjEzRabbitNoUpdateTask;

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

    [FieldOffset(0x1ED0)]
    public SprjEzVoidTask_SprjEzRabbitNoUpdateTask EzVoidTask_SprjEzRabbitNoUpdateTask_1ED0;

    [FieldOffset(0x1F00)]
    public SprjEzVoidTask_SprjEzRabbitNoUpdateTask EzVoidTask_SprjEzRabbitNoUpdateTask_1F00;

    [FieldOffset(0x1F30)]
    public uint Unk_1F30;

    [FieldOffset(0x1F38)]
    public ulong Unk_1F38;

    [FieldOffset(0x1F40)]
    public byte Unk_1F40;

    [FieldOffset(0x1F41)]
    public byte Unk_1F41;

    [FieldOffset(0x1F42)]
    public byte Unk_1F42;

    [FieldOffset(0x1F88)]
    public uint Unk_1F88;

    [FieldOffset(0x1F91)]
    public byte Unk_1F91;

    [FieldOffset(0x1F94)]
    public ulong Unk_1F94;

    [FieldOffset(0x1F9C)]
    public float Unk_1F9C;

    [FieldOffset(0x1FA0)]
    public float Unk_1FA0;

    [FieldOffset(0x1FA4)]
    public float Unk_1FA4;

    [FieldOffset(0x1FA9)]
    public byte Unk_1FA9;

    [FieldOffset(0x1FAC)]
    public ulong Unk_1FAC;

    [FieldOffset(0x1FB8)]
    public ulong Unk_1FB8;

    [FieldOffset(0x1FC0)]
    public ChrIns_1FC0* Unk_1FC0;

    [FieldOffset(0x1FC8)]
    public uint Unk_1FC8;

    [FieldOffset(0x1FCC)]
    public byte Unk_1FCC;

    [FieldOffset(0x1FD0)]
    public float Unk_1FD0;

    [FieldOffset(0x1FD4)]
    public float Unk_1FD4;

    [FieldOffset(0x1FF8)]
    [Source("table of the character's modules")]
    public ChrModules* Modules;
}
