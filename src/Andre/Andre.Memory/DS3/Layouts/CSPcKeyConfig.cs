using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>CSPcKeyConfig. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSPcKeyConfig")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x718)]
public unsafe struct CSPcKeyConfig
{
    [FieldOffset(0x388)]
    public uint Unk_388;

    [FieldOffset(0x38C)]
    public uint Unk_38C;

    [FieldOffset(0x390)]
    public uint Unk_390;

    [FieldOffset(0x394)]
    public uint Unk_394;

    [FieldOffset(0x710)]
    public ulong Unk_710;
}
