using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSWorldGeomDynamicIns points to at 0x6E8. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSWorldGeomDynamicIns+6E8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct CSWorldGeomDynamicIns_6E8
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Not named yet. Seen: compared with argument rdx; set through 12F3480 to 0, by BD4890; set through 12F3480 to 0, by 10F3FA0.</summary>
    [FieldOffset(0xAC)]
    public uint Unk_AC;
}
