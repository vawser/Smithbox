using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjEventManImp. Holds the parts that events share with the rest of the game.</summary>
[GameClass("NS_SPRJ::SprjEventManImp", Vtable = 0x298F110, Size = 0xC8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC8)]
public unsafe struct CSEventMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("constructor 6C67E0")]
    public SprjEventSimpleInfo* SimpleInfo;

    [FieldOffset(0x10)]
    [Source("constructor 6C67E0")]
    public SprjEventDeadResetState* DeadResetState;

    [FieldOffset(0x18)]
    [Source("constructor 6C67E0")]
    public SprjEventObjSfxCtrl* ObjSfxCtrl;

    [FieldOffset(0x20)]
    [Source("constructor 6C67E0")]
    public SprjEventPartsDamageCtrl* PartsDamageCtrl;

    [FieldOffset(0x28)]
    [Source("constructor 6C67E0")]
    public SprjEventDropItemInfo* DropItemInfo;

    [FieldOffset(0x30)]
    [Source("constructor 6C67E0")]
    public SprjEventSoundCtrl* SoundCtrl;

    [FieldOffset(0x38)]
    [Source("constructor 6C67E0")]
    public SprjEventDamageInfo* DamageInfo;

    [FieldOffset(0x40)]
    [Source("constructor 6C67E0")]
    public SprjEventDamObjHitInfo* DamObjHitInfo;

    [FieldOffset(0x48)]
    [Source("constructor 6C67E0")]
    public SprjEventDamWallHitInfo* DamWallHitInfo;

    [FieldOffset(0x50)]
    [Source("constructor 6C67E0")]
    public SprjEventContactChrInfo* ContactChrInfo;

    [FieldOffset(0x58)]
    [Source("constructor 6C67E0")]
    public SprjEventRigidHitInfo* RigidHitInfo;

    [FieldOffset(0x60)]
    [Source("constructor 6C67E0")]
    public SprjEventSosSignCtrl* SosSignCtrl;

    [FieldOffset(0x68)]
    [Source("constructor 6C67E0")]
    public SprjEventMultiWallCtrl* MultiWallCtrl;

    [FieldOffset(0x70)]
    [Source("constructor 6C67E0")]
    public SprjEventObjActExecInfo* ObjActExecInfo;

    [FieldOffset(0x78)]
    [Source("constructor 6C67E0")]
    public SprjEventCamSfxCtrl* CamSfxCtrl;

    [FieldOffset(0x80)]
    [Source("constructor 6C67E0")]
    public SprjEventBloodStainCtrl* BloodStainCtrl;

    [FieldOffset(0x88)]
    [Source("constructor 6C67E0")]
    public SprjEventScriptEventInfo* ScriptEventInfo;

    [FieldOffset(0x90)]
    [Source("constructor 6C67E0")]
    public SprjEventCorpseInfo* CorpseInfo;

    [FieldOffset(0x98)]
    [Source("constructor 6C67E0")]
    public SprjEventFieldInsInfo* FieldInsInfo;

    [FieldOffset(0xA0)]
    [Source("constructor 6C67E0")]
    public SprjEventGeneratorCtrl* GeneratorCtrl;

    [FieldOffset(0xA8)]
    [Source("constructor 6C67E0")]
    public SprjEventSimpleTalkCtrl* SimpleTalkCtrl;

    /// <summary>Points to a NS_SPRJ::SprjEventSystemFlagCtrl</summary>
    [FieldOffset(0xB0)]
    [Source("constructor 6C67E0")]
    public nint SystemFlagCtrl;

    [FieldOffset(0xB8)]
    [Source("constructor 6C67E0")]
    public SprjEventTurnCtrl* TurnCtrl;

    /// <summary>Switches the light of the maps to another time of day. It holds the time of day (int, 0 to 5, -1 for none) and then a byte that is set while the switch is still running.</summary>
    [FieldOffset(0xC0)]
    [Source("EMEVD 2003[80] Set Area Envmap (907314) and CSRemoAttachmentSetupTimeOfDay set the time through 6DFA50, 810BB0 updates it, STEP_EpilogWait of the cutscenes (EC7A20) waits for it")]
    public nint TimeOfDayCtrl;
}
