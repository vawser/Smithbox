using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::IvInfoRepositoryImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::IvInfoRepositoryImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct IvInfoRepository
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x90)]
    public ulong Unk_90;

    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;
}
