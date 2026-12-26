using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::FrpgFgCtlIns</summary>
[GameClass("NS_SPRJ::FrpgFgCtlIns", Vtable = 0x2A15E78, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct FrpgFgCtlIns
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: set to the result of 991FC0; passed as rcx to 23595A0; passed as rcx to 115B7F0.</summary>
    [FieldOffset(0x8)]
    public nint Unk_8;
}
