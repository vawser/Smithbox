using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::AiScriptGoalInfo. Its size isn't known: the struct ends at the last field found. Answer of the AI scripts to the question which functions a goal has.</summary>
[GameClass("NS_SPRJ::AiScriptGoalInfo", Vtable = 0x294DE00)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD)]
public unsafe struct AiScriptGoalInfo
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("5CB0D0 copies it to SprjGoalScript.IsTableGoal")]
    public bool IsTableGoal;

    [FieldOffset(0x9)]
    [Source("5CB0D0 copies it to SprjGoalScript.HasUpdate")]
    public bool HasUpdate;

    [FieldOffset(0xA)]
    [Source("5CB0D0 copies it to SprjGoalScript.HasTerminate")]
    public bool HasTerminate;

    [FieldOffset(0xB)]
    [Source("5CB0D0 copies it to SprjGoalScript.HasInterrupt")]
    public bool HasInterrupt;

    /// <summary>The Lua table has an initialize function, called when the goal starts, before the activate function.</summary>
    [FieldOffset(0xC)]
    [Source("5CB0D0 copies it to SprjGoalScript.HasInitialize")]
    public bool HasInitialize;
}
