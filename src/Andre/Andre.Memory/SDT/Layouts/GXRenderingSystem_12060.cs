using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What GXSR::GXRenderingSystem points to at 0x12060. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("GXSR::GXRenderingSystem+12060")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD28)]
public unsafe struct GXRenderingSystem_12060
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public nint Unk_8;

    [FieldOffset(0x10)]
    public nint Unk_10;

    [FieldOffset(0x18)]
    public nint Unk_18;

    /// <summary>Points to a GXSR::GXAOFieldsRenderer</summary>
    [FieldOffset(0x20)]
    public nint GXAOFieldsRenderer;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x860)]
    public ulong Unk_860;

    [FieldOffset(0x868)]
    public ulong Unk_868;

    [FieldOffset(0x870)]
    public ulong Unk_870;

    [FieldOffset(0x878)]
    public ulong Unk_878;

    [FieldOffset(0x880)]
    public ulong Unk_880;

    [FieldOffset(0x888)]
    public ulong Unk_888;

    [FieldOffset(0x890)]
    public ulong Unk_890;

    [FieldOffset(0x898)]
    public ulong Unk_898;

    [FieldOffset(0x8A0)]
    public ulong Unk_8A0;

    [FieldOffset(0x8A8)]
    public ulong Unk_8A8;

    [FieldOffset(0x8B0)]
    public ulong Unk_8B0;

    [FieldOffset(0x8B8)]
    public ulong Unk_8B8;

    [FieldOffset(0x8C0)]
    public ulong Unk_8C0;

    [FieldOffset(0x8C8)]
    public ulong Unk_8C8;

    [FieldOffset(0x8D0)]
    public ulong Unk_8D0;

    [FieldOffset(0x8F0)]
    public ulong Unk_8F0;

    [FieldOffset(0x8F8)]
    public ulong Unk_8F8;

    [FieldOffset(0x900)]
    public ulong Unk_900;

    [FieldOffset(0x910)]
    public ulong Unk_910;

    [FieldOffset(0x958)]
    public ulong Unk_958;

    [FieldOffset(0x9F0)]
    public ulong Unk_9F0;

    [FieldOffset(0xAD0)]
    public ulong Unk_AD0;

    [FieldOffset(0xBB0)]
    public ulong Unk_BB0;

    [FieldOffset(0xBB8)]
    public byte Unk_BB8;

    [FieldOffset(0xBBC)]
    public uint Unk_BBC;

    [FieldOffset(0xBC0)]
    public float Unk_BC0;

    [FieldOffset(0xBC4)]
    public float Unk_BC4;

    [FieldOffset(0xBCC)]
    public float Unk_BCC;

    [FieldOffset(0xBD8)]
    public ulong Unk_BD8;

    [FieldOffset(0xBE0)]
    public DLNonCopyable DLNonCopyable;
}
