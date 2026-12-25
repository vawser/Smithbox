using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSHkAiSilhouetteGeneratorHelper</summary>
[GameClass("CS::CSHkAiSilhouetteGeneratorHelper", Vtable = 0x2C9A328, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct CSHkAiSilhouetteGeneratorHelper
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); passed as rcx to virtual 0 of CS::CSEzWork; tested for 0.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;
}
