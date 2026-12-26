using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSChrToughnessModule. Toughness (poise) while attacking</summary>
[GameClass("NS_SPRJ::CSChrToughnessModule", Vtable = 0x2A8F2D8, Size = 0x140)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x140)]
public unsafe struct CSChrToughnessModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The toughness and its recovery.</summary>
    [FieldOffset(0x10)]
    [Source("constructor BE4700")]
    public CSToughnessDurability Durability;

    /// <summary>Not named yet. Seen: used in divss with NS_SPRJ::CSChrToughnessModule+20; set to 1f.</summary>
    [FieldOffset(0x38)]
    public float Unk_38;

    /// <summary>ToughnessParam row in use.</summary>
    [FieldOffset(0x3C)]
    [Source("the debug text and the update look the row up")]
    public int ToughnessParamId;

    /// <summary>The animation had toughness in the update before.</summary>
    [FieldOffset(0x40)]
    [Source("update BE5BF0 copies the IsToughnessWindow action flag into it")]
    public bool WasToughnessWindow;
}
