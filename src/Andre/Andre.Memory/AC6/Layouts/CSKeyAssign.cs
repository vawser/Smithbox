using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSKeyAssign. Which button or stick belongs to which action of a pad</summary>
[GameClass("CS::CSKeyAssign", Vtable = 0x3B4C810, Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct CSKeyAssign
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +18 (UInt64); points to an object: reads its +0 (UInt64); points to an object: reads its +8 (UInt64).</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 284990.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Pointer to the map from action to input</summary>
    [FieldOffset(0x38)]
    [Source("322E6C0 and 322E850 look the number of the action up in the map and take the number of the input from the node")]
    public nint InputByAction;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 281850.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Not named yet. Seen: set to the result of 281850; points to an object: reads its +0 (UInt64); passed as r9 to 27E940.</summary>
    [FieldOffset(0x48)]
    public ulong Unk_48;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x58)]
    public ulong Unk_58;
}
