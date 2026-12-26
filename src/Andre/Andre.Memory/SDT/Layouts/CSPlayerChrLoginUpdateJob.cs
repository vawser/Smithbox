using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSPlayerChrLoginUpdateJob. Tells the game server about the character after the login.</summary>
[GameClass("NS_SPRJ::CSPlayerChrLoginUpdateJob", Vtable = 0x2B35F70, Size = 0x88)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x88)]
public unsafe struct CSPlayerChrLoginUpdateJob
{
    [FieldOffset(0x0)]
    public ServerRequestJob Base;

    /// <summary>The running request.</summary>
    [FieldOffset(0x80)]
    [Source("constructor E99990 clears it, E99AF0 passes its place to the send call")]
    public nint Request;
}
