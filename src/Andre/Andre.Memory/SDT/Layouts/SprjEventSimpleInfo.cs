using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjEventSimpleInfo. Small states that event instructions share with the rest of the game.</summary>
[GameClass("NS_SPRJ::SprjEventSimpleInfo", Vtable = 0x2992818, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct SprjEventSimpleInfo
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: compared with 0; set through 6DDB60 to 0, by A72640; set to argument rdx.</summary>
    [FieldOffset(0xC)]
    public byte Unk_C;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0xD)]
    public byte Unk_D;

    [FieldOffset(0x10)]
    public FD4TimeTemplate_float FD4TimeTemplate_float;

    /// <summary>Sen that enemies left behind in this frame.</summary>
    [FieldOffset(0x20)]
    [Source("A12970 adds the money of a character that died, 6D7570 takes it for the bloodstain, 6C7620 clears it")]
    public int DroppedSen;

    [FieldOffset(0x25)]
    [Source("6DDA90 sends OnPartyChatError to the event script once")]
    public bool HasHandledPartyChatError;

    [FieldOffset(0x28)]
    [Source("map allocator")]
    public nint PendingWarpsAllocator;

    /// <summary>Head of the map of characters that events are about to move.</summary>
    [FieldOffset(0x30)]
    [Source("6D5620 and 6D5760 add place and rotation under an entity ID, 6DDCA0 moves the characters in the next frame")]
    public nint PendingWarpsHead;

    [FieldOffset(0x38)]
    [Source("map size beside its head")]
    public long PendingWarpCount;
}
