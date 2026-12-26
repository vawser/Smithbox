using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>AppMenu::ComponentProxy. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("AppMenu::ComponentProxy", Vtable = 0x2AA3738)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct ComponentProxy
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); address passed as rcx to C66350; address passed as rcx to C66280.</summary>
    [FieldOffset(0x8)]
    public ComponentProxy* Unk_8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); address passed as rcx to C65F30; passed as rdx to 10EA760.</summary>
    [FieldOffset(0x10)]
    public ComponentProxy* Unk_10;

    /// <summary>Not named yet. Seen: address passed as rcx to C65D20; address passed as rcx to C65CE0; address passed as rcx to C65C90.</summary>
    [FieldOffset(0x18)]
    public ComponentProxy* Unk_18;
}
