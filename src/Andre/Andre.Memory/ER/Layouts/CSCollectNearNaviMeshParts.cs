using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSCollectNearNaviMeshParts</summary>
[GameClass("CS::CSCollectNearNaviMeshParts", Vtable = 0x2B91008, Size = 0x140)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x140)]
public unsafe struct CSCollectNearNaviMeshParts
{
    [FieldOffset(0x0)]
    public CSStepLocal_CSCollectNearNaviMeshParts Base;

    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    [FieldOffset(0xF8)]
    public ulong Unk_F8;

    [FieldOffset(0x108)]
    public ulong Unk_108;

    [FieldOffset(0x110)]
    public ulong Unk_110;

    [FieldOffset(0x120)]
    public ulong Unk_120;
}
