using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSTaskImp+8 points to at 0x80. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSTaskImp+8+80")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct FD4TaskManager_80
{
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
