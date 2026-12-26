using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::DsPlayerDataMan. Sends the player's data to the other players of a session and takes in theirs.</summary>
[GameClass("NS_SPRJ::DsPlayerDataMan", Vtable = 0x29F9080, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct DsPlayerDataMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: set to the result of 19DE730; passed as rcx to 8D7930; passed as rcx to 115B7F0.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: set to the result of 19DE730; passed as rcx to 8D73B0; passed as rcx to 115B7F0.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: set to the result of 19DE730; passed as rcx to 8D7F50; passed as rcx to 115B7F0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: set to the result of 19DE730; passed as rcx to 8D7840; passed as rcx to 115B7F0.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Not named yet. Seen: set to the result of 19DE730; passed as rcx to 8D76C0; passed as rcx to 115B7F0.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    [Source("first member of the vector at 38")]
    public nint WaitingMembersAllocator;

    /// <summary>First session member that waits for this player's data.</summary>
    [FieldOffset(0x38)]
    [Source("8D8F90 adds an entry of 56 bytes for a member whose request (packet 0A) comes too early; 8DA220 sends that member this player's data")]
    public nint WaitingMembersBegin;

    /// <summary>End of the waiting session members.</summary>
    [FieldOffset(0x40)]
    [Source("end of the vector, moved on by 8DFB90")]
    public nint WaitingMembersEnd;

    /// <summary>End of the memory of the same list.</summary>
    [FieldOffset(0x48)]
    [Source("8DFB90 compares it with the end before it adds")]
    public nint WaitingMembersCapacityEnd;
}
