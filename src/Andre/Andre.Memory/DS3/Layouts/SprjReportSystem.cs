using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjReportSystemImp</summary>
[GameClass("NS_SPRJ::SprjReportSystemImp", Vtable = 0x29AE658, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct SprjReportSystem
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x18)]
    public CSLogCollectAppender* LogCollectAppender;
}
