using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::ComponentProxy. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::ComponentProxy", Vtable = 0x2A94C78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct ComponentProxy
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ComponentProxy* Unk_8;

    [FieldOffset(0x10)]
    public ComponentProxy* Unk_10;

    [FieldOffset(0x18)]
    public ComponentProxy* Unk_18;
}
