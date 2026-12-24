using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::WorldTalkManImpl</summary>
[GameClass("NS_FRPG::WorldTalkManImpl", Vtable = 0x1366CF0, Size = 0xC90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC90)]
public unsafe struct WorldTalkMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public uint Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public uint Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0xC10)]
    public byte Unk_C10;

    [FieldOffset(0xC14)]
    public uint Unk_C14;

    [FieldOffset(0xC18)]
    public byte Unk_C18;

    [FieldOffset(0xC19)]
    public byte Unk_C19;

    [FieldOffset(0xC1C)]
    public uint Unk_C1C;

    [FieldOffset(0xC20)]
    public uint Unk_C20;

    [FieldOffset(0xC28)]
    public float Unk_C28;

    [FieldOffset(0xC2C)]
    public float Unk_C2C;

    [FieldOffset(0xC30)]
    public ulong Unk_C30;

    [FieldOffset(0xC38)]
    public byte Unk_C38;

    [FieldOffset(0xC40)]
    public Vector4 Unk_C40;

    [FieldOffset(0xC54)]
    public byte Unk_C54;

    [FieldOffset(0xC60)]
    public ulong Unk_C60;

    [FieldOffset(0xC68)]
    public byte Unk_C68;

    [FieldOffset(0xC69)]
    public byte Unk_C69;

    [FieldOffset(0xC70)]
    public ulong Unk_C70;

    [FieldOffset(0xC78)]
    public byte Unk_C78;

    [FieldOffset(0xC79)]
    public byte Unk_C79;

    [FieldOffset(0xC7C)]
    public uint Unk_C7C;

    [FieldOffset(0xC80)]
    public byte Unk_C80;

    [FieldOffset(0xC82)]
    public byte Unk_C82;
}
