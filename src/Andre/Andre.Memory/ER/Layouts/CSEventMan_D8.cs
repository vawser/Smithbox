using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSEventManImp points to at 0xD8. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSEventManImp+D8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSEventMan_D8
{
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
}
