using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::CSLogCollectAppender</summary>
[GameClass("NS_SPRJ::CSLogCollectAppender", Vtable = 0x29AD118, Size = 0x98)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x98)]
public unsafe struct CSLogCollectAppender
{
    [FieldOffset(0x0)]
    public DLFileAppender Base;
}
