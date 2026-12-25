using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSHkAiSilhouetteGeneratorHelper</summary>
[GameClass("CS::CSHkAiSilhouetteGeneratorHelper", Vtable = 0x2B8AE18, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct CSHkAiSilhouetteGeneratorHelper
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: set to the result of BFDCF0; points to a table of 8-byte steps (UInt64); returned by BFD9A0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: passed as rdx to BFD590; sub CS::CSHkAiSilhouetteGeneratorHelper+18; add 8.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Not named yet. Seen: compared with CS::CSHkAiSilhouetteGeneratorHelper+20; sub CS::CSHkAiSilhouetteGeneratorHelper+18; sub CS::CSHkAiSilhouetteGeneratorHelper+20.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public CSEzWork* EzWork;
}
