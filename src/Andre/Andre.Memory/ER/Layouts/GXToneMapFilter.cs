using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXBS::GXToneMapFilter</summary>
[GameClass("GXBS::GXToneMapFilter", Vtable = 0x303DBF8, Size = 0xE20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE20)]
public unsafe struct GXToneMapFilter
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x28)] public nint Unk_28;
    [FieldOffset(0x30)] public float Unk_30;
    [FieldOffset(0x34)] public float Unk_34;
    [FieldOffset(0x68)] public byte Unk_68;
    [FieldOffset(0x7C)] public float Unk_7C;
    [FieldOffset(0x80)] public float Unk_80;
    [FieldOffset(0x84)] public byte Unk_84;
    [FieldOffset(0x390)] public ushort Unk_390;
    [FieldOffset(0x3D0)] public ulong Unk_3D0;
    [FieldOffset(0x550)] public GXTexture2D GXTexture2D;
    [FieldOffset(0x5C0)] public GXTexture3D GXTexture3D;
    [FieldOffset(0x620)] public GXTexture3D GXTexture3D_620;
    [FieldOffset(0x680)] public GXTexture3D GXTexture3D_680;
    [FieldOffset(0x6E0)] public GXTexture2D GXTexture2D_6E0;
    [FieldOffset(0x758)] public uint Unk_758;
    [FieldOffset(0x768)] public ulong Unk_768;
    [FieldOffset(0x780)] public ulong Unk_780;
    [FieldOffset(0x788)] public ulong Unk_788;
    [FieldOffset(0x790)] public ulong Unk_790;
    [FieldOffset(0x818)] public ulong Unk_818;
    [FieldOffset(0x820)] public ulong Unk_820;
    [FieldOffset(0xC90)] public float Unk_C90;
    [FieldOffset(0xC94)] public float Unk_C94;
    [FieldOffset(0xC9C)] public uint Unk_C9C;
}
