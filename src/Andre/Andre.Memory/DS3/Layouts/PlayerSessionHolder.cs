using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::PlayerSessionHolder. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::PlayerSessionHolder", Vtable = 0x2974B20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct PlayerSessionHolder
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;
}
