using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSSessionManagerImp points to at 0x30. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSSessionManagerImp+30")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSSessionManager_30
{
    [FieldOffset(0x20)] public ulong Unk_20;
}
