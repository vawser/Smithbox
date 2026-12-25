using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSNetManImp points to at 0xF8. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSNetManImp+F8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSNetMan_F8
{
    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: reads its +29 (Int8).</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Not named yet. Seen: compared with argument r9; points to a table of 1-byte steps (UInt32); is an index into a table.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: compared with 0; compared with 80h; passed as rdx to C97390.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: compared with 80h.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;
}
