using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSAiLua. Its size isn't known: the struct ends at the last field found. The Lua state of the AI scripts.</summary>
[GameClass("CS::CSAiLua")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD8)]
public unsafe struct CSAiLua
{
    /// <summary>Not named yet. Seen: passed as rcx to 2AACE20; passed as r8 to 64FCBD; passed as rcx to 2AA50A0.</summary>
    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    /// <summary>Seconds until the next garbage collection of the Lua state.</summary>
    [FieldOffset(0xC8)]
    [Source("64F8E0 counts it down by the frame time, sets it to 0.5 and collects")]
    public float GarbageCollectTimer;

    [FieldOffset(0xD0)]
    public ulong Unk_D0;
}
