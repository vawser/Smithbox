using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::FeSystemAnnounceViewModel. Its size isn't known: the struct ends at the last field found. Queue of the system messages shown over the game</summary>
[GameClass("CS::FeSystemAnnounceViewModel", Vtable = 0x2C47650)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct FeSystemAnnounceViewModel
{
    [FieldOffset(0x0)]
    public MenuViewModel Base;

    /// <summary>Allocator of the queue</summary>
    [FieldOffset(0x10)]
    [Source("constructor 8B2480 makes the queue here")]
    public nint Allocator;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Number of messages that wait, at most 9</summary>
    [FieldOffset(0x38)]
    [Source("5C4B20C refuses a new message once it would reach 10")]
    public ulong MessageCount;
}
