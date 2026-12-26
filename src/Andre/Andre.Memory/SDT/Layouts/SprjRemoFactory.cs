using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjRemoFactory. Makes the parts of a cutscene for the cutscene player</summary>
[GameClass("NS_SPRJ::SprjRemoFactory", Vtable = 0x2B42360, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct SprjRemoFactory
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of the parts</summary>
    [FieldOffset(0x8)]
    [Source("26182B0 stores its argument; ED4730 makes the loader with it")]
    public nint Allocator;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 509220.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: set to the result of 509220; points to an object: reads its +0 (UInt64); passed as r9 to 508D20.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>The cutscene manager the parts belong to</summary>
    [FieldOffset(0x28)]
    [Source("ED4680 stores its argument; ED48F0 asks it for the characters and objects")]
    public SprjRemoMan* RemoMan;
}
