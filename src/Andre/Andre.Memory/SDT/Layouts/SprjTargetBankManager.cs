using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjTargetBankManagerImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::SprjTargetBankManagerImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct SprjTargetBankManager
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x98)] public ulong Unk_98;
    [FieldOffset(0xA0)] public ulong Unk_A0;
}
