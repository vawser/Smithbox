using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSDisplayGhost</summary>
[GameClass("CS::CSDisplayGhost", Vtable = 0x2C19638, Size = 0x2C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2C0)]
public unsafe struct CSDisplayGhost
{
    [FieldOffset(0x0)]
    public CSStepLocal_CSDisplayGhost Base;

    [FieldOffset(0xA9)]
    public byte Unk_A9;

    [FieldOffset(0x288)]
    public ulong Unk_288;

    [FieldOffset(0x290)]
    public ulong Unk_290;
}
