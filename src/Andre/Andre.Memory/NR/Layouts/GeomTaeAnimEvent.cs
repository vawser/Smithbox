using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::GeomTaeAnimEvent</summary>
[GameClass("CS::GeomTaeAnimEvent", Vtable = 0x2C343B8, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct GeomTaeAnimEvent
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: points to an object: reads its +500 (UInt64); points to an object: reads its +191 (UInt8); passed as rcx to 6F91B0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;
}
