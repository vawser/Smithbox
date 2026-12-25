using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::RendManImp points to at 0x8. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::RendManImp+8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct RendMan_8
{
    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Not named yet. Seen: compared with CS::RendManImp+8+10; points to an object: reads its +0 (UInt64); passed as rcx to 1C8E540.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: compared with CS::RendManImp+8+8; compared with a calculation with CS::RendManImp+8+8; compared with argument rdx.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: compared with CS::RendManImp+8+10; sub CS::RendManImp+8+8.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;
}
