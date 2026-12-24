using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::ServerRequestJob. Base of the jobs that send a request to the game server</summary>
[GameClass("CS::ServerRequestJob", Vtable = 0x2C748B8, Size = 0x70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct ServerRequestJob
{
    [FieldOffset(0x0)]
    public FixOrderJobSequence Base;
}
