using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXBS::GXToneMapFilter</summary>
[GameClass("GXBS::GXToneMapFilter", Vtable = 0x324F1A8, Size = 0xE30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE30)]
public unsafe struct GXToneMapFilter
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x28)] public nint Unk_28;
    [FieldOffset(0x30)] public float Unk_30;
    [FieldOffset(0x34)] public float Unk_34;
    [FieldOffset(0x68)] public byte Unk_68;
    [FieldOffset(0x7C)] public float Unk_7C;
    [FieldOffset(0x80)] public float Unk_80;
    [FieldOffset(0x84)] public byte Unk_84;
    [FieldOffset(0x348)] public ushort Unk_348;
    [FieldOffset(0x388)] public ulong Unk_388;

    /// <summary>vtable of an embedded GXBS::GXTexture2D, whose own fields aren't traced</summary>
    [FieldOffset(0x560)] public nint GXTexture2D;
    [FieldOffset(0x5D0)] public GXTexture3D GXTexture3D;
    [FieldOffset(0x630)] public GXTexture3D GXTexture3D_630;

    /// <summary>vtable of an embedded GXBS::GXTexture2D, whose own fields aren't traced</summary>
    [FieldOffset(0x690)] public nint GXTexture2D_690;
    [FieldOffset(0x708)] public byte Unk_708;
    [FieldOffset(0x709)] public byte Unk_709;
    [FieldOffset(0x70A)] public byte Unk_70A;
    [FieldOffset(0x70B)] public byte Unk_70B;
    [FieldOffset(0x710)] public ulong Unk_710;
    [FieldOffset(0x718)] public ulong Unk_718;
    [FieldOffset(0x720)] public ulong Unk_720;
    [FieldOffset(0x7A8)] public ulong Unk_7A8;
    [FieldOffset(0x7B0)] public ulong Unk_7B0;
    [FieldOffset(0xCD0)] public float Unk_CD0;
    [FieldOffset(0xCD4)] public float Unk_CD4;
    [FieldOffset(0xCDC)] public uint Unk_CDC;
}
