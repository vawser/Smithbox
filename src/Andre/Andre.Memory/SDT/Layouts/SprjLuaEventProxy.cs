using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjLuaEventProxy. What the Lua event scripts call to act on the game.</summary>
[GameClass("NS_SPRJ::SprjLuaEventProxy", Vtable = 0x297D9E8, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct SprjLuaEventProxy
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Reflection data of the class whose functions stand in for the Lua event scripts.</summary>
    [FieldOffset(0x8)]
    [Source("6879C0 looks up the class SprjLuaEventScriptImitation, 674740 and others search a function in it by name")]
    public nint ScriptClass;

    [FieldOffset(0x10)]
    [Source("constructor 6879C0 builds it here")]
    public SprjLuaEventMsgMap MessageMap;

    /// <summary>Messages registered now are also sent to other players.</summary>
    [FieldOffset(0x50)]
    [Source("AI Lua NotNetMessage_begin (68B420) clears it, NotNetMessage_end (68B430) sets it")]
    public bool RegistersSentMessages;

    /// <summary>Script messages also go to the other players of the session.</summary>
    [FieldOffset(0x51)]
    [Source("68CC90 sends each script message to the other players when it is set, the constructor sets it")]
    public bool SendsMessages;

    /// <summary>Messages registered now can run more than once.</summary>
    [FieldOffset(0x52)]
    [Source("AI Lua RepeatMessage_begin (68CDB0) sets it, RepeatMessage_end (68CDC0) clears it")]
    public bool RegistersRepeatMessages;

    /// <summary>An event script waits for a load and has turned the action prompts off.</summary>
    [FieldOffset(0x53)]
    [Source("68DCB0 (AI Lua SetLoadWait) sets it, 68AC90 (AI Lua IsLoadWait) returns it; 68E370 copies it to IsBlockedByEvent of the action button manager")]
    public bool BlocksActionPrompts;

    /// <summary>
    /// Bit 0: HasSetLoadWait. A script has asked for a load wait since the scripts were started (68DCB0 (AI Lua SetLoadWait) and 1060670 set it; 679750 and 679950 do nothing more when it is set)<br/>
    /// Bit 1: HasHandledDeath. The death of the player has been handled (69D310 does nothing when it is set and sets it)<br/>
    /// Bit 2: HasRegisteredReturnTitle. The return to the title screen is under way (679EE0 and 679FF0 register RegistReturnTitle only without it, then set it)<br/>
    /// </summary>
    [FieldOffset(0x54)]
    public byte Flags_54;
    public readonly bool HasSetLoadWait => (Flags_54 >> 0 & 1) != 0;
    public readonly bool HasHandledDeath => (Flags_54 >> 1 & 1) != 0;
    public readonly bool HasRegisteredReturnTitle => (Flags_54 >> 2 & 1) != 0;

    [FieldOffset(0x58)]
    [Source("68DDE0 copies SprjEventSosSignCtrl.JoinRoleId here together with WasClient")]
    public int LastJoinRoleId;

    /// <summary>The player was a guest at the last check.</summary>
    [FieldOffset(0x5C)]
    [Source("68DDE0 (AI Lua IsClient) keeps its answer here")]
    public bool WasClient;
}
