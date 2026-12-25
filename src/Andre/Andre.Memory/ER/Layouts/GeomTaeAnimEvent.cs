using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::GeomTaeAnimEvent</summary>
[GameClass("CS::GeomTaeAnimEvent", Vtable = 0x2A8C168, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct GeomTaeAnimEvent
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;
}
