using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::WorldAreaResBase points to at 0xF0. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::WorldAreaResBase+F0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct WorldAreaResBase_F0
{
    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rcx to 1EC9340.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rcx to 1EC9340.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;
}
