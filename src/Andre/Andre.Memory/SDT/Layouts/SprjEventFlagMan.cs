using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjEventFlagManImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::SprjEventFlagManImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x229)]
public unsafe struct SprjEventFlagMan
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x220)] public uint Unk_220;
    [FieldOffset(0x228)] public byte Unk_228;
}
