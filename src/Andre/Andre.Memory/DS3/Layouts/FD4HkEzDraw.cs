using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>FD4::FD4HkEzDraw. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4::FD4HkEzDraw", Vtable = 0x295B7A8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x24)]
public unsafe struct FD4HkEzDraw
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x20)]
    public int Unk_20;
}
