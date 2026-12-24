using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSWorldGeomManImp points to at 0x30. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSWorldGeomManImp+30")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x186)]
public unsafe struct CSWorldGeomMan_30
{
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x185)] public byte Unk_185;
}
