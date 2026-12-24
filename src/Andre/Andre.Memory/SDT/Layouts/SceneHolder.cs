using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>AppMenu::SceneHolder. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("AppMenu::SceneHolder", Vtable = 0x2AA6A30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct SceneHolder
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;
}
