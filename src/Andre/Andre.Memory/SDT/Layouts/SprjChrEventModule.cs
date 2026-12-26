using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjChrEventModule. Animations asked for by event scripts</summary>
[GameClass("NS_SPRJ::SprjChrEventModule", Vtable = 0x2A8C5E0, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct SprjChrEventModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Animation an event has asked for; -1 none.</summary>
    [FieldOffset(0x10)]
    [Source("BD84C0 stores it; BD81B0 starts the animation and sets -1")]
    public int RequestedAnimId;

    /// <summary>Not named yet. Seen: set to the result of 9E6950; passed as rcx to 115B7F0; tested for 0.</summary>
    [FieldOffset(0x18)]
    public nint Unk_18;
}
