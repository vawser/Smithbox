using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSEventSimpleInfo. Small states that event instructions share with the rest of the game.</summary>
[GameClass("CS::CSEventSimpleInfo", Vtable = 0x3899250, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSEventSimpleInfo
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The event script has been told that the player signed out.</summary>
    [FieldOffset(0x9)]
    [Source("B171A0 sends OnNpServerSignOut to the event script only while it is off, then sets it")]
    public bool HasHandledSignOut;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to B17820.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: compared with argument r9; compared with ; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;
}
