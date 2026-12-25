using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEventManImp. The parts of the event system that instructions, talks and items share.</summary>
[GameClass("CS::CSEventManImp", Vtable = 0x2C2A6D0, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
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

    [FieldOffset(0x48)]
    public CSEventSosSignCtrl* EventSosSignCtrl;

    [FieldOffset(0x50)]
    public CSEventObjActExecInfo* EventObjActExecInfo;

    [FieldOffset(0x58)]
    public CSEventScriptEventInfo* EventScriptEventInfo;

    [FieldOffset(0x60)]
    public CSEventGeneratorCtrl* EventGeneratorCtrl;

    /// <summary>Points to a CS::CSEventSystemFlagCtrl</summary>
    [FieldOffset(0x68)]
    public nint EventSystemFlagCtrl;

    [FieldOffset(0x70)]
    public CSEventTurnCtrl* EventTurnCtrl;

    [FieldOffset(0x78)]
    public WorldAreaTimeChange* WorldAreaTimeChange;

    [FieldOffset(0x80)]
    [Source("constructor 5F5540 makes it with 6115E0")]
    public CSEventFadeWarpCtrl* FadeWarpCtrl;

    /// <summary>Not named yet. Seen: set to a new object of 1D8h bytes; passed as rcx to 614540; passed as rcx to 614590.</summary>
    [FieldOffset(0x88)]
    public CSEventMan_88* Unk_88;

    [FieldOffset(0x90)]
    public CSEventCutsceneWarpCtrl* EventCutsceneWarpCtrl;

    /// <summary>Points to a FD4::FD4StepTemplateBase&lt;CS::CSEventScenarioRecollectionCtrl,FD4::FD4StepBaseInterface&gt;</summary>
    [FieldOffset(0x98)]
    public nint FD4StepTemplateBase_CSEventScenarioRecollectionCtrl_FD4StepBaseInterfa;

    /// <summary>The event flag for night is set.</summary>
    [FieldOffset(0xA1)]
    [Source("5F7930 stores the state of the event flag GameSystemCommonParam.nightTimeFlag here at each update")]
    public bool IsNight;
}
