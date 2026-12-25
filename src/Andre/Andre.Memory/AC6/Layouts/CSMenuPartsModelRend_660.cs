using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSMenuPartsModelRend points to at 0x660. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSMenuPartsModelRend+660")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSMenuPartsModelRend_660
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rcx to 12EF6E0.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: passed as r8 to 8B1D30.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: passed as r9 to 8B1D30.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;
}
