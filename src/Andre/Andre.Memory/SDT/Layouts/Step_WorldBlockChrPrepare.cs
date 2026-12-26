using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::Step&lt;NS_SPRJ::WorldBlockChrPrepare&gt;</summary>
[GameClass("NS_SPRJ::Step<NS_SPRJ::WorldBlockChrPrepare>", Vtable = 0x2A2F628, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct Step_WorldBlockChrPrepare
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: is an index into a table; points to a table of 1-byte steps (UInt16); passed as rdx to a function pointer.</summary>
    [FieldOffset(0x10)]
    public uint Unk_10;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x1C)]
    public byte Unk_1C;

    /// <summary>Not named yet. Seen: points to a table of 8-byte steps (UInt64).</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;
}
