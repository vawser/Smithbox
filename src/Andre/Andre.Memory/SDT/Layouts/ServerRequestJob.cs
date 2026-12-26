using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::ServerRequestJob</summary>
[GameClass("NS_SPRJ::ServerRequestJob", Vtable = 0x2B353C0, Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct ServerRequestJob
{
    [FieldOffset(0x0)]
    public FixOrderJobSequence Base;
}
