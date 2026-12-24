using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSTaskImp points to at 0x8. It has no vtable, so the game doesn't tell its name. Runs the registered tasks on six worker threads</summary>
[GameClass("CS::CSTaskImp+8", Size = 0xE8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE8)]
public unsafe struct FD4TaskManager
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Allocator of the manager</summary>
    [FieldOffset(0x38)]
    [Source("taken from the seed")]
    public nint Allocator;

    [FieldOffset(0x78)]
    public FD4TaskManager_78* Unk_78;

    [FieldOffset(0x80)]
    public FD4TaskManager_80* Unk_80;

    [FieldOffset(0xB0)]
    public FD4TaskManager_B0* Unk_B0;
}
