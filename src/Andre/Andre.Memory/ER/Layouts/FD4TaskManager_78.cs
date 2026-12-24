using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSTaskImp+8 points to at 0x78. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSTaskImp+8+78")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct FD4TaskManager_78
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x28)]
    public nint DLNonCopyable;
}
