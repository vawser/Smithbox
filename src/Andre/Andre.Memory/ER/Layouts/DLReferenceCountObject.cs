using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>DLUT::DLReferenceCountObject</summary>
[GameClass("DLUT::DLReferenceCountObject", Vtable = 0x29D31D8, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct DLReferenceCountObject
{
    [FieldOffset(0x0)] public nint Vtable;

    /// <summary>vtable of an embedded CS::MenuSender&lt;int&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x18)] public nint MenuSender_int;
    [FieldOffset(0x20)] public ulong Unk_20;

    /// <summary>vtable of an embedded CS::MenuSender&lt;int&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x30)] public nint MenuSender_int_30;
}
