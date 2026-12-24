using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>FD4RemoteUserInputSystem. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4RemoteUserInputSystem")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x84)]
public unsafe struct FD4RemoteUserInputSystem
{
    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x40)]
    public byte Unk_40;

    [FieldOffset(0x44)]
    public float Unk_44;

    [FieldOffset(0x48)]
    public uint Unk_48;

    [FieldOffset(0x4C)]
    public uint Unk_4C;

    [FieldOffset(0x50)]
    public uint Unk_50;

    [FieldOffset(0x54)]
    public uint Unk_54;

    [FieldOffset(0x58)]
    public uint Unk_58;

    [FieldOffset(0x5C)]
    public ushort Unk_5C;

    [FieldOffset(0x80)]
    public float Unk_80;
}
