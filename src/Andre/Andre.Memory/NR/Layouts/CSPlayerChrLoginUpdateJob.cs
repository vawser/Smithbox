using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSPlayerChrLoginUpdateJob. Tells the game server about the character after the login</summary>
[GameClass("CS::CSPlayerChrLoginUpdateJob", Vtable = 0x2C71718, Size = 0x78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct CSPlayerChrLoginUpdateJob
{
    [FieldOffset(0x0)]
    public ServerRequestJob Base;

    /// <summary>The running request.</summary>
    [FieldOffset(0x70)]
    [Source("B43230 passes it to the send call, B431E0 reads the answer from it")]
    public nint Request;
}
