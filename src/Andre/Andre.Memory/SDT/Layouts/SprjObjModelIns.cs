using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjObjModelIns</summary>
[GameClass("NS_SPRJ::SprjObjModelIns", Vtable = 0x2B31190, Size = 0x100)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x100)]
public unsafe struct SprjObjModelIns
{
    [FieldOffset(0x0)]
    public SprjModelIns Base;

    /// <summary>Not named yet. Seen: set to the result of F4FD20; passed as rcx to F4FE00; passed as rcx to 115B7F0.</summary>
    [FieldOffset(0xD8)]
    public nint Unk_D8;
}
