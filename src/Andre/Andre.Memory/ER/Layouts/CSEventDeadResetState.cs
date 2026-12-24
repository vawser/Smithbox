using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEventDeadResetState</summary>
[GameClass("CS::CSEventDeadResetState", Vtable = 0x2A77938, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSEventDeadResetState
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public uint Unk_8;
}
