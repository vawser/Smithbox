using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::ThrowBankMan. Holds the ThrowParam table</summary>
[GameClass("NS_SPRJ::ThrowBankMan", Vtable = 0x2A09738, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct ThrowBankMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The loaded ThrowParam</summary>
    [FieldOffset(0x8)]
    [Source("param loader 10B3790 stores it through 95DD40; 95DAF0 finds a row by ID in it")]
    public nint ThrowParam;
}
