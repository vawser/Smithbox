using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSPlayerChrLoginUpdateJob. Tells the game server about the character after the login.</summary>
[GameClass("CS::CSPlayerChrLoginUpdateJob", Vtable = 0x2B3F6B0, Size = 0x88)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x88)]
public unsafe struct CSPlayerChrLoginUpdateJob
{
    [FieldOffset(0x0)]
    public ServerRequestJob Base;

    /// <summary>The running request.</summary>
    [FieldOffset(0x80)]
    [Source("the send call fills it")]
    public nint Request;
}
