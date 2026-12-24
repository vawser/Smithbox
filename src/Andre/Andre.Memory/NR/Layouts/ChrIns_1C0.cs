using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::ChrIns points to at 0x1C0. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::ChrIns+1C0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x420)]
public unsafe struct ChrIns_1C0
{
    [FieldOffset(0x0)]
    [Source("3C4B20 passes it to 3D3DB0")]
    public ChrIns* Owner;

    [FieldOffset(0x418)]
    public ulong Unk_418;
}
