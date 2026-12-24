using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEventManImp</summary>
[GameClass("CS::CSEventManImp", Vtable = 0x2C2A6D0, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct CSEventMan
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public CSEventSimpleInfo* EventSimpleInfo;
    [FieldOffset(0x10)] public CSEventDeadResetState* EventDeadResetState;
    [FieldOffset(0x18)] public CSEventObjSfxCtrl* EventObjSfxCtrl;
    [FieldOffset(0x20)] public CSEventPartsDamageCtrl* EventPartsDamageCtrl;
    [FieldOffset(0x28)] public CSEventMan_28* Unk_28;
    [FieldOffset(0x30)] public CSEventSoundCtrl* EventSoundCtrl;
    [FieldOffset(0x38)] public CSEventDamageInfo* EventDamageInfo;
    [FieldOffset(0x40)] public CSEventDamObjHitInfo* EventDamObjHitInfo;
    [FieldOffset(0x48)] public CSEventSosSignCtrl* EventSosSignCtrl;
    [FieldOffset(0x50)] public CSEventObjActExecInfo* EventObjActExecInfo;
    [FieldOffset(0x58)] public CSEventMan_58* Unk_58;

    /// <summary>Points to a CS::CSEventGeneratorCtrl</summary>
    [FieldOffset(0x60)] public nint EventGeneratorCtrl;

    /// <summary>Points to a CS::CSEventSystemFlagCtrl</summary>
    [FieldOffset(0x68)] public nint EventSystemFlagCtrl;
    [FieldOffset(0x70)] public CSEventTurnCtrl* EventTurnCtrl;
    [FieldOffset(0x78)] public CSEventWorldAreaTimeCtrl* EventWorldAreaTimeCtrl;
    [FieldOffset(0x80)] public CSEventMan_80* Unk_80;
    [FieldOffset(0x88)] public CSEventMan_88* Unk_88;
    [FieldOffset(0x90)] public CSEventCutsceneWarpCtrl* EventCutsceneWarpCtrl;

    /// <summary>Points to a FD4::FD4StepTemplateBase&lt;CS::CSEventScenarioRecollectionCtrl,FD4::FD4StepBaseInterface&gt;</summary>
    [FieldOffset(0x98)] public nint FD4StepTemplateBase_CSEventScenarioRecollectionCtrl_FD4StepBaseInterfa;
}
