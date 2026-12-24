using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXBS::GXPostProcessManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXBS::GXPostProcessManager", Vtable = 0x32437A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB28)]
public unsafe struct GXPostProcessManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    /// <summary>vtable of an embedded GXBS::GXTexture2D, whose own fields aren't traced</summary>
    [FieldOffset(0x730)]
    public nint GXTexture2D;

    /// <summary>vtable of an embedded GXBS::GXTexture2D, whose own fields aren't traced</summary>
    [FieldOffset(0x7A0)]
    public nint GXTexture2D_7A0;

    [FieldOffset(0x810)]
    public ulong Unk_810;

    [FieldOffset(0x940)]
    public ulong Unk_940;

    [FieldOffset(0x988)]
    public ulong Unk_988;

    [FieldOffset(0x990)]
    public ulong Unk_990;

    [FieldOffset(0xAB0)]
    public ulong Unk_AB0;

    [FieldOffset(0xAB8)]
    public ulong Unk_AB8;

    [FieldOffset(0xAD0)]
    public ulong Unk_AD0;

    [FieldOffset(0xAD8)]
    public ulong Unk_AD8;

    /// <summary>vtable of an embedded DLKR::DLPlainSpinLock, whose own fields aren't traced</summary>
    [FieldOffset(0xAE8)]
    public nint DLPlainSpinLock;

    /// <summary>vtable of an embedded DLKR::DLPlainSpinLock, whose own fields aren't traced</summary>
    [FieldOffset(0xAF8)]
    public nint DLPlainSpinLock_AF8;

    [FieldOffset(0xB10)]
    public ulong Unk_B10;

    [FieldOffset(0xB18)]
    public ulong Unk_B18;

    [FieldOffset(0xB20)]
    public ulong Unk_B20;
}
