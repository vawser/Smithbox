using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEventManImp</summary>
[GameClass("CS::CSEventManImp", Vtable = 0x2A74B28, Size = 0x100)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x100)]
public unsafe struct CSEventMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public CSEventSimpleInfo* EventSimpleInfo;

    [FieldOffset(0x10)]
    public CSEventDeadResetState* EventDeadResetState;

    [FieldOffset(0x18)]
    public CSEventObjSfxCtrl* EventObjSfxCtrl;

    [FieldOffset(0x20)]
    public CSEventPartsDamageCtrl* EventPartsDamageCtrl;

    [FieldOffset(0x28)]
    public CSEventDropItemInfo* EventDropItemInfo;

    [FieldOffset(0x30)]
    public CSEventSoundCtrl* EventSoundCtrl;

    [FieldOffset(0x38)]
    public CSEventDamageInfo* EventDamageInfo;

    [FieldOffset(0x40)]
    public CSEventDamObjHitInfo* EventDamObjHitInfo;

    [FieldOffset(0x60)]
    public CSEventSosSignCtrl* EventSosSignCtrl;

    [FieldOffset(0x70)]
    public CSEventObjActExecInfo* EventObjActExecInfo;

    [FieldOffset(0x80)]
    public CSEventBloodStainCtrl* EventBloodStainCtrl;

    [FieldOffset(0x88)]
    public CSEventScriptEventInfo* EventScriptEventInfo;

    [FieldOffset(0x90)]
    public CSEventCorpseInfo* EventCorpseInfo;

    [FieldOffset(0xA0)]
    public CSEventGeneratorCtrl* EventGeneratorCtrl;

    /// <summary>Points to a CS::CSEventSystemFlagCtrl</summary>
    [FieldOffset(0xB0)]
    public nint EventSystemFlagCtrl;

    [FieldOffset(0xB8)]
    public CSEventTurnCtrl* EventTurnCtrl;

    [FieldOffset(0xC0)]
    public WorldAreaTimeChange* WorldAreaTimeChange;

    [FieldOffset(0xC8)]
    public CSEventFadeWarpCtrl* EventFadeWarpCtrl;

    [FieldOffset(0xD0)]
    public EventFadeCtrl* Unk_D0;

    [FieldOffset(0xD8)]
    public CSEventReduceBloodStainSoulCtrl* Unk_D8;

    [FieldOffset(0xE0)]
    public EventRetryPointCtrl* Unk_E0;

    [FieldOffset(0xE8)]
    public CSEventNetworkErrorReturnTitleStep* EventNetworkErrorReturnTitleStep;

    [FieldOffset(0xF0)]
    public CSEventCutsceneWarpCtrl* EventCutsceneWarpCtrl;
}
