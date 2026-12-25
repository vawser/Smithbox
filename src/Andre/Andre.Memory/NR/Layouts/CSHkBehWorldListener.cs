using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSHkBehWorldListener</summary>
[GameClass("CS::CSHkBehWorldListener", Vtable = 0x2C9AE00, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSHkBehWorldListener
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: tested for 0.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: tested for 0.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;
}
