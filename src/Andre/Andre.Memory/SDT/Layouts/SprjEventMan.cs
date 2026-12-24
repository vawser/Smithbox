using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjEventManImp</summary>
[GameClass("NS_SPRJ::SprjEventManImp", Vtable = 0x298F110, Size = 0xC8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC8)]
public unsafe struct SprjEventMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public SprjEventSimpleInfo* EventSimpleInfo;

    [FieldOffset(0x10)]
    public SprjEventDeadResetState* EventDeadResetState;

    [FieldOffset(0x18)]
    public SprjEventObjSfxCtrl* EventObjSfxCtrl;

    [FieldOffset(0x20)]
    public SprjEventPartsDamageCtrl* EventPartsDamageCtrl;

    [FieldOffset(0x28)]
    public SprjEventDropItemInfo* EventDropItemInfo;

    [FieldOffset(0x30)]
    public SprjEventSoundCtrl* EventSoundCtrl;

    [FieldOffset(0x38)]
    public SprjEventDamageInfo* EventDamageInfo;

    [FieldOffset(0x40)]
    public SprjEventDamObjHitInfo* EventDamObjHitInfo;

    [FieldOffset(0x48)]
    public SprjEventDamWallHitInfo* EventDamWallHitInfo;

    [FieldOffset(0x50)]
    public SprjEventContactChrInfo* EventContactChrInfo;

    [FieldOffset(0x58)]
    public SprjEventRigidHitInfo* EventRigidHitInfo;

    [FieldOffset(0x60)]
    public SprjEventSosSignCtrl* EventSosSignCtrl;

    [FieldOffset(0x68)]
    public SprjEventMultiWallCtrl* EventMultiWallCtrl;

    [FieldOffset(0x70)]
    public SprjEventObjActExecInfo* EventObjActExecInfo;

    [FieldOffset(0x78)]
    public SprjEventCamSfxCtrl* EventCamSfxCtrl;

    [FieldOffset(0x80)]
    public SprjEventBloodStainCtrl* EventBloodStainCtrl;

    [FieldOffset(0x88)]
    public SprjEventScriptEventInfo* EventScriptEventInfo;

    [FieldOffset(0x90)]
    public SprjEventCorpseInfo* EventCorpseInfo;

    [FieldOffset(0x98)]
    public SprjEventFieldInsInfo* EventFieldInsInfo;

    [FieldOffset(0xA0)]
    public SprjEventGeneratorCtrl* EventGeneratorCtrl;

    [FieldOffset(0xA8)]
    public SprjEventSimpleTalkCtrl* EventSimpleTalkCtrl;

    /// <summary>Points to a NS_SPRJ::SprjEventSystemFlagCtrl</summary>
    [FieldOffset(0xB0)]
    public nint EventSystemFlagCtrl;

    [FieldOffset(0xB8)]
    public SprjEventTurnCtrl* EventTurnCtrl;

    [FieldOffset(0xC0)]
    public ulong Unk_C0;
}
