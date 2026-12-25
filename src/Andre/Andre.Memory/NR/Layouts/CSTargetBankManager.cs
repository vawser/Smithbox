using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSTargetBankManagerImp. Its size isn't known: the struct ends at the last field found. Keeps a list of the characters that can be targets, so searches need not go through all</summary>
[GameClass("CS::CSTargetBankManagerImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x95)]
public unsafe struct CSTargetBankManager
{
    /// <summary>Allocator of the list</summary>
    [FieldOffset(0x0)]
    [Source("2E0620 frees the list through it")]
    public nint Allocator;

    /// <summary>Characters that can be targets, 8 bytes each</summary>
    [FieldOffset(0x8)]
    [Source("2E0900 fills it from the players and the other character sets; 303A60 searches through it")]
    public nint TargetsBegin;

    /// <summary>End of the entries in TargetsBegin</summary>
    [FieldOffset(0x10)]
    [Source("2E0900 raises it for each character; 2E06A0 lowers it when one is taken out")]
    public nint TargetsEnd;

    /// <summary>End of the memory of TargetsBegin</summary>
    [FieldOffset(0x18)]
    [Source("2E0900 makes the list larger when TargetsEnd reaches it")]
    public nint TargetsCapacityEnd;

    /// <summary>Time between two updates of the list, in seconds</summary>
    [FieldOffset(0x20)]
    [Source("2E0900 makes the list again once ElapsedTime reaches it")]
    public float UpdateInterval;

    /// <summary>Time since the last update of the list, in seconds</summary>
    [FieldOffset(0x24)]
    [Source("2E0900 adds the frame time and clears it with each update")]
    public float ElapsedTime;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (sub a calculation with a calculation with a calculation with argument rdx); points to a table of 1-byte steps (UInt8); used in add with a calculation with argument xmm1.</summary>
    [FieldOffset(0x8C)]
    public uint Unk_8C;

    /// <summary>True to make the list again on the next frame</summary>
    [FieldOffset(0x94)]
    [Source("2E0900 also makes the list again when it is set, then clears it")]
    public bool IsUpdateRequested;
}
