using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSSessionManagerImp points to at 0x168. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSSessionManagerImp+168")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct CSSessionManager_168
{
    [FieldOffset(0x38)]
    public ulong Unk_38;
}
