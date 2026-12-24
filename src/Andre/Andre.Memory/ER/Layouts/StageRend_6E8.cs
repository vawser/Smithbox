using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::StageRend points to at 0x6E8. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::StageRend+6E8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB4C)]
public unsafe struct StageRend_6E8
{
    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x78)]
    public ulong Unk_78;

    [FieldOffset(0xB8)]
    public byte Unk_B8;

    [FieldOffset(0xC6)]
    public byte Unk_C6;

    [FieldOffset(0xC7)]
    public byte Unk_C7;

    [FieldOffset(0xC8)]
    public byte Unk_C8;

    [FieldOffset(0xC9)]
    public byte Unk_C9;

    [FieldOffset(0xCA)]
    public byte Unk_CA;

    [FieldOffset(0x4D8)]
    public ICSPreMapDecalDataEditorImpl ICSPreMapDecalDataEditorImpl;

    [FieldOffset(0xB40)]
    public uint Unk_B40;

    [FieldOffset(0xB44)]
    public uint Unk_B44;

    [FieldOffset(0xB48)]
    public uint Unk_B48;
}
