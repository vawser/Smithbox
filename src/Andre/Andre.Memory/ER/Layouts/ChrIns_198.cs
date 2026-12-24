using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::ChrIns points to at 0x198. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::ChrIns+198")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x420)]
public unsafe struct ChrIns_198
{
    [FieldOffset(0x0)]
    [Source("3E5570 passes it to 3F0A20")]
    public ChrIns* Owner;

    [FieldOffset(0x418)]
    public ulong Unk_418;
}
