using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>DLTX::DLRawStr. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("DLTX::DLRawStr", Vtable = 0x2945440)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1E)]
public unsafe struct DLRawStr
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x1C)]
    public ushort Unk_1C;
}
