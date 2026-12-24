using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>CSMapLayerManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSMapLayerManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x29)]
public unsafe struct CSMapLayerManager
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public uint Unk_18;
    [FieldOffset(0x20)] public uint Unk_20;
    [FieldOffset(0x28)] public byte Unk_28;
}
