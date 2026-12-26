using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::PadManipulator points to at 0x358. It has no vtable, so the game doesn't tell its name. Second message with the state of the player for other players. A leftover of multiplayer.</summary>
[GameClass("NS_SPRJ::PadManipulator+358")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2610)]
public unsafe struct StateSyncData
{
    /// <summary>Not named yet. Seen: points to an object: reads its +18 (UInt64).</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x2605)]
    public byte Unk_2605;

    /// <summary>Not named yet. Seen: address passed as rcx to virtual 0 of NS_SPRJ::PadManipulator+358.</summary>
    [FieldOffset(0x2608)]
    public ulong Unk_2608;
}
