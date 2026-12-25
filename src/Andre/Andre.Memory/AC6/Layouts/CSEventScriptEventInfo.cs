using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSEventScriptEventInfo. Its size isn't known: the struct ends at the last field found. The Lua events of each loaded map.</summary>
[GameClass("CS::CSEventScriptEventInfo")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSEventScriptEventInfo
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 0 of CS::CSEventScriptEventInfo.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Head of the list of maps; each entry has a map ID and its event IDs.</summary>
    [FieldOffset(0x10)]
    [Source("B12220 looks for the entry of the map ID and takes the event ID off its list, B11FC0 empties the list")]
    public nint MapsHead;
}
