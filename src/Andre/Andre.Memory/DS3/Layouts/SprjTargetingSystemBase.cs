using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjTargetingSystemBase. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::SprjTargetingSystemBase", Vtable = 0x275F628)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3B)]
public unsafe struct SprjTargetingSystemBase
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x39)] public byte Unk_39;
    [FieldOffset(0x3A)] public byte Unk_3A;
}
