using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::WorldMapLegacyConverter</summary>
[GameClass("CS::WorldMapLegacyConverter", Vtable = 0x2ADAB08, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct WorldMapLegacyConverter
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 878DF0.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: set to the result of 878DF0; points to an object: reads its +0 (UInt64); passed as r9 to 879310.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 627A90.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Not named yet. Seen: set to the result of 627A90; points to an object: reads its +0 (UInt64); passed as r9 to 62E6E0.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;
}
