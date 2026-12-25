using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSHkBehWorldListener</summary>
[GameClass("CS::CSHkBehWorldListener", Vtable = 0x2B8E8C8, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSHkBehWorldListener
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: tested for 0.</summary>
    [FieldOffset(0x8)]
    public uint Unk_8;
}
