using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSPhysicsAppendData. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::CSPhysicsAppendData", Vtable = 0x2B83818)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSPhysicsAppendData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;
}
