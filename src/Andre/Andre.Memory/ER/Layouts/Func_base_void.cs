using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>std::_Func_base&lt;void&gt;</summary>
[GameClass("std::_Func_base<void>", Vtable = 0x29E7848, Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct Func_base_void
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>vtable of an embedded CS::CSMenuFaceData, whose own fields aren't traced</summary>
    [FieldOffset(0x8)]
    public nint MenuFaceData;
}
