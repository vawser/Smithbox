using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::FeSystemAnnounceViewModel. Queue of the system messages shown over the game, the window 01_080_EmergencyNotice</summary>
[GameClass("CS::FeSystemAnnounceViewModel", Vtable = 0x2AD2168, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct FeSystemAnnounceViewModel
{
    [FieldOffset(0x0)]
    public MenuViewModel Base;

    /// <summary>Allocator of the queue</summary>
    [FieldOffset(0x10)]
    [Source("queue constructed here")]
    public nint Allocator;

    /// <summary>Not named yet. Seen: set to the result of 8434D0; set to 0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Table of the blocks that hold the messages</summary>
    [FieldOffset(0x20)]
    [Source("cleared by the constructor of the queue")]
    public nint MessageBlocks;

    /// <summary>Number of blocks in MessageBlocks</summary>
    [FieldOffset(0x28)]
    [Source("cleared by the constructor of the queue")]
    public ulong MessageBlockCount;

    /// <summary>Position of the first message</summary>
    [FieldOffset(0x30)]
    [Source("cleared by the constructor of the queue")]
    public ulong FirstMessage;

    /// <summary>Number of messages that wait, at most 9</summary>
    [FieldOffset(0x38)]
    [Source("a new message is refused once this would reach 10")]
    public ulong MessageCount;
}
