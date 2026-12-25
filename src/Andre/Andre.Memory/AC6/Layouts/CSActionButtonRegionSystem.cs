using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSActionButtonRegionSystemImp</summary>
[GameClass("CS::CSActionButtonRegionSystemImp", Vtable = 0x3A1F580, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct CSActionButtonRegionSystem
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x8)]
    public byte Unk_8;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0xC)]
    public uint Unk_C;

    /// <summary>Not named yet. Seen: compared with 0; set to 101h.</summary>
    [FieldOffset(0x10)]
    public ushort Unk_10;

    [FieldOffset(0x18)]
    public DLPlainLightMutex DLPlainLightMutex;
}
