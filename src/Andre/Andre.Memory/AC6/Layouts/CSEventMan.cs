using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSEventManImp. Holds the parts that EMEVD, talk and Lua events use to act on the game.</summary>
[GameClass("CS::CSEventManImp", Vtable = 0x3890F40, Size = 0x98)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x98)]
public unsafe struct CSEventMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("AE8EE0 makes a CSEventSimpleInfo")]
    public CSEventSimpleInfo* SimpleInfo;

    [FieldOffset(0x10)]
    [Source("AE8EE0 makes a CSEventDeadResetState")]
    public CSEventDeadResetState* DeadResetState;

    /// <summary>Effects that events attach to objects.</summary>
    [FieldOffset(0x18)]
    [Source("AE8EE0 makes a CSEventObjSfxCtrl")]
    public CSEventObjSfxCtrl* ObjSfxCtrl;

    [FieldOffset(0x20)]
    [Source("AE8EE0 makes a CSEventPartsDamageCtrl")]
    public CSEventPartsDamageCtrl* PartsDamageCtrl;

    [FieldOffset(0x28)]
    [Source("AE8EE0 makes a CSEventDropItemInfo")]
    public CSEventDropItemInfo* DropItemInfo;

    /// <summary>Sounds that events play.</summary>
    [FieldOffset(0x30)]
    [Source("AE8EE0 makes a CSEventSoundCtrl")]
    public CSEventSoundCtrl* SoundCtrl;

    [FieldOffset(0x38)]
    [Source("AE8EE0 makes a CSEventDamageInfo")]
    public CSEventDamageInfo* DamageInfo;

    [FieldOffset(0x40)]
    [Source("AE8EE0 makes a CSEventDamObjHitInfo")]
    public CSEventDamObjHitInfo* ObjHitInfo;

    /// <summary>Summon signs that events place.</summary>
    [FieldOffset(0x48)]
    [Source("AE8EE0 makes a CSEventSosSignCtrl")]
    public CSEventSosSignCtrl* SosSignCtrl;

    [FieldOffset(0x50)]
    [Source("AE8EE0 makes a CSEventObjActExecInfo")]
    public CSEventObjActExecInfo* ObjActExecInfo;

    [FieldOffset(0x58)]
    [Source("AE8EE0 makes a CSEventScriptEventInfo")]
    public CSEventScriptEventInfo* ScriptEventInfo;

    [FieldOffset(0x60)]
    [Source("AE8EE0 makes a CSEventGeneratorCtrl")]
    public CSEventGeneratorCtrl* GeneratorCtrl;

    /// <summary>
    /// Event flags that the game itself keeps up to date.<br/>
    /// Points to a CS::CSEventSystemFlagCtrl<br/>
    /// </summary>
    [FieldOffset(0x68)]
    [Source("AE8EE0 makes a CSEventSystemFlagCtrl")]
    public nint SystemFlagCtrl;

    [FieldOffset(0x70)]
    [Source("AE8EE0 makes a CSEventTurnCtrl")]
    public CSEventTurnCtrl* TurnCtrl;

    /// <summary>Changes of the time of day that events ask for.</summary>
    [FieldOffset(0x78)]
    [Source("AE8EE0 makes a CSEventWorldAreaTimeCtrl")]
    public WorldAreaTimeChange* WorldAreaTimeCtrl;

    /// <summary>Which players have respawned in the arena, for the event condition that tests it.</summary>
    [FieldOffset(0x80)]
    [Source("the condition EcTestIsPlayerRespawnedInColiseum, A8C6D0, asks it")]
    public nint ColiseumRespawnInfo;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual C0; passed as rcx to B0D890.</summary>
    [FieldOffset(0x88)]
    public ulong Unk_88;

    /// <summary>Not named yet. Seen: used in ESD command 254 DisplayResultsAndIncrementGameCycle; points to an object: reads its +0 (UInt64); passed as rcx to 1B1AAA0.</summary>
    [FieldOffset(0x90)]
    public ulong Unk_90;
}
