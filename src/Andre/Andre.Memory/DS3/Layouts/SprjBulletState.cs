using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjBulletState. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::SprjBulletState", Vtable = 0x288A878)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct SprjBulletState
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;
}
