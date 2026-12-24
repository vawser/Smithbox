using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSMenuBookmarksSaveData. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSMenuBookmarksSaveData", Vtable = 0x2AC70A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSMenuBookmarksSaveData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;
}
