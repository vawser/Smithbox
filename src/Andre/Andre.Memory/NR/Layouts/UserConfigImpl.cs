using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::UserConfigImpl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::UserConfigImpl", Vtable = 0x2CDA4D0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct UserConfigImpl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;
}
