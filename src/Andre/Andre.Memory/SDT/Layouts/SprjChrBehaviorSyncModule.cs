using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjChrBehaviorSyncModule. Keeps the behaviour graph the same as on another machine</summary>
[GameClass("NS_SPRJ::SprjChrBehaviorSyncModule", Vtable = 0x2A7A7F8, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct SprjChrBehaviorSyncModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>States of the graph are sent.</summary>
    [FieldOffset(0x19)]
    [Source("debug text \"Sync States\" (B4EDB0)")]
    public bool SyncsStates;

    /// <summary>Variables of the graph are sent.</summary>
    [FieldOffset(0x1A)]
    [Source("debug menu B4EDB0, behind Sync States")]
    public bool SyncsVariables;
}
