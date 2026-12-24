using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>hkbCharacterControllerDriver. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("hkbCharacterControllerDriver", Vtable = 0x2D4FA78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA4)]
public unsafe struct hkbCharacterControllerDriver
{
    [FieldOffset(0x0)]
    public hkReferencedObject Base;

    [FieldOffset(0x90)]
    public byte Unk_90;

    [FieldOffset(0x98)]
    public ulong Unk_98;

    [FieldOffset(0xA0)]
    public uint Unk_A0;
}
