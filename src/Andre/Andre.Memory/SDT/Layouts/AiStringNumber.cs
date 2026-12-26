using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjAiThink points to at 0x7BC. It has no vtable, so the game doesn't tell its name. A script value that has a string as its name.</summary>
[GameClass("NS_SPRJ::SprjAiThink+7BC", Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct AiStringNumber
{
    /// <summary>Hash of the name, for a quick comparison.</summary>
    [FieldOffset(0x0)]
    [Source("5E80F0 compares it before the name")]
    public int NameHash;

    /// <summary>The value.</summary>
    [FieldOffset(0x4)]
    [Source("5E80F0 finds it by the name")]
    public float Value;

    /// <summary>Name of the value in UTF-16 text.</summary>
    [FieldOffset(0x8)]
    [Source("5E80F0 compares it with the name asked for")]
    public fixed byte Name[64];
}
