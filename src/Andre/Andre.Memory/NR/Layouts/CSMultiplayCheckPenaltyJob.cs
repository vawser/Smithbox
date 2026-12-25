using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSMultiplayCheckPenaltyJob. Asks the server whether the player has a multiplayer penalty</summary>
[GameClass("CS::CSMultiplayCheckPenaltyJob", Vtable = 0x2C74DE8, Size = 0x88)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x88)]
public unsafe struct CSMultiplayCheckPenaltyJob
{
    [FieldOffset(0x0)]
    public ServerRequestJob Base;

    /// <summary>The running request.</summary>
    [FieldOffset(0x70)]
    [Source("20453B0 sets it up in the constructor B1CE80, B1C480 reads the answer from it")]
    public nint Request;

    /// <summary>Object that started the job and receives the answer.</summary>
    [FieldOffset(0x78)]
    [Source("first argument of the constructor B1CE80; AFEFF0 and AFF010 pass the object at CSServerInterfaceImpl+28")]
    public nint Owner;

    /// <summary>Not named yet. Seen: set through B1CE80 to argument rdx, by B1D4B0; set to argument r8.</summary>
    [FieldOffset(0x80)]
    public ulong Unk_80;
}
