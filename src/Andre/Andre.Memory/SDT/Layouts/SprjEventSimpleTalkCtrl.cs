using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjEventSimpleTalkCtrl</summary>
[GameClass("NS_SPRJ::SprjEventSimpleTalkCtrl", Vtable = 0x2992878, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct SprjEventSimpleTalkCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: set to the result of 6ACC50; passed as rcx to 6ACD50; passed as rcx to 115B7F0.</summary>
    [FieldOffset(0x8)]
    public nint Unk_8;
}
