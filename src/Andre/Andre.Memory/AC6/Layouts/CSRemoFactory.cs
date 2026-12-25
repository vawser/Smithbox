using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSRemoFactory</summary>
[GameClass("CS::CSRemoFactory", Vtable = 0x3A426C8, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSRemoFactory
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: passed as r8 to 2923280.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 2BBEE0.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: set to the result of 2BBEE0; points to an object: reads its +0 (UInt64); passed as r9 to 5967BE6.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: set to argument rdx.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;
}
