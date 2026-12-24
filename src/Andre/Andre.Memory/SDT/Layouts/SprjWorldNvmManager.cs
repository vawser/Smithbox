using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjWorldNvmManagerImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::SprjWorldNvmManagerImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1DC0)]
public unsafe struct SprjWorldNvmManager
{
    [FieldOffset(0x1C80)] public ulong Unk_1C80;
    [FieldOffset(0x1C88)] public uint Unk_1C88;
    [FieldOffset(0x1C90)] public ulong Unk_1C90;
    [FieldOffset(0x1C98)] public uint Unk_1C98;
    [FieldOffset(0x1CA0)] public ulong Unk_1CA0;
    [FieldOffset(0x1CA8)] public ulong Unk_1CA8;
    [FieldOffset(0x1CB0)] public ulong Unk_1CB0;
    [FieldOffset(0x1CB8)] public ulong Unk_1CB8;
    [FieldOffset(0x1CC0)] public ulong Unk_1CC0;
    [FieldOffset(0x1CC8)] public uint Unk_1CC8;
    [FieldOffset(0x1CD8)] public SprjWorldNvmManager_1CD8* Unk_1CD8;
    [FieldOffset(0x1CE8)] public nint Unk_1CE8;
    [FieldOffset(0x1CF0)] public nint Unk_1CF0;
    [FieldOffset(0x1D40)] public ulong Unk_1D40;
    [FieldOffset(0x1D48)] public ulong Unk_1D48;
    [FieldOffset(0x1D63)] public byte Unk_1D63;
    [FieldOffset(0x1D69)] public byte Unk_1D69;
    [FieldOffset(0x1D6A)] public byte Unk_1D6A;
    [FieldOffset(0x1D98)] public ulong Unk_1D98;
    [FieldOffset(0x1DA0)] public ulong Unk_1DA0;
    [FieldOffset(0x1DB8)] public nint Unk_1DB8;
}
