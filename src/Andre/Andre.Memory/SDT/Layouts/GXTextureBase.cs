using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXBS::GXTextureBase</summary>
[GameClass("GXBS::GXTextureBase", Vtable = 0x3249620, Size = 0x70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct GXTextureBase
{
    [FieldOffset(0x0)]
    public IGXTexture Base;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x68)]
    public ulong Unk_68;
}
