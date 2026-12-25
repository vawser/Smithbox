using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::ComponentProxy. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::ComponentProxy", Vtable = 0x2C37C60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct ComponentProxy
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: set to argument rcx; set to 0.</summary>
    [FieldOffset(0x8)]
    public ComponentProxy* Unk_8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); address passed as rcx to 792970; passed as rdx to EB88E0.</summary>
    [FieldOffset(0x10)]
    public ComponentProxy* Unk_10;

    /// <summary>Not named yet. Seen: address passed as rcx to 792620; set to argument rcx; set to -1.</summary>
    [FieldOffset(0x18)]
    public ComponentProxy* Unk_18;
}
