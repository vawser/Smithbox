using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::PrefetchFileStep. Loads the files of a map ahead</summary>
[GameClass("NS_SPRJ::PrefetchFileStep", Vtable = 0x2A41C68, Size = 0x128)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x128)]
public unsafe struct PrefetchFileStep
{
    [FieldOffset(0x0)]
    public Step_PrefetchFileStep Base;

    /// <summary>Allocator of the list</summary>
    [FieldOffset(0x30)]
    [Source("A7B9E0 constructs the list header here")]
    public nint MapFilesAllocator;

    /// <summary>Head node of the list of map files being loaded ahead</summary>
    [FieldOffset(0x38)]
    [Source("A7CF50 adds the collision, map, navigation and texture files of a map; A7D3A0 walks the list")]
    public nint MapFilesHead;

    /// <summary>Number of files in the list</summary>
    [FieldOffset(0x40)]
    [Source("A7B9E0 clears it with the list")]
    public ulong MapFilesCount;

    /// <summary>True while no map file is waiting to be loaded ahead</summary>
    [FieldOffset(0x48)]
    [Source("A7D3A0 sets it once it is through the list; A7C4C0 returns it, and the map loading A6C2E0 waits for it")]
    public bool IsMapFilesDone;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 817B40.</summary>
    [FieldOffset(0xE8)]
    public ulong Unk_E8;

    /// <summary>Not named yet. Seen: set to the result of 8124F0; points to an object: reads its +0 (UInt64); points to an object: reads its +8 (UInt64).</summary>
    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    /// <summary>Not named yet. Seen: set to the result of 6B4020; compared with ; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x108)]
    public ulong Unk_108;
}
