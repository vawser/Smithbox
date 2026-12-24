using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::ServerRequestJob. Base of the jobs that send a request to the game server.</summary>
[GameClass("CS::ServerRequestJob", Vtable = 0x2B409C0, Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct ServerRequestJob
{
    [FieldOffset(0x0)]
    public FixOrderJobSequence Base;
}
