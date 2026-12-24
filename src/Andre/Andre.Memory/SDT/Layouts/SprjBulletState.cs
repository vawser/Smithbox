using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjBulletState. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::SprjBulletState", Vtable = 0x2A6DF30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct SprjBulletState
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;
}
