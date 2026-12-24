using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSBehCharaProxyDriver. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSBehCharaProxyDriver", Vtable = 0x2C9CA30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct CSBehCharaProxyDriver
{
    [FieldOffset(0x0)]
    public hkbCharacterControllerDriver Base;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;
}
