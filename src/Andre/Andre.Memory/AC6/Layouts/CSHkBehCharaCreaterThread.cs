using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSHkBehCharaCreaterThread. Its size isn't known: the struct ends at the last field found. Sets up the behaviors of characters on a thread of its own</summary>
[GameClass("CS::CSHkBehCharaCreaterThread")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSHkBehCharaCreaterThread
{
    /// <summary>Thread that sets up the characters</summary>
    [FieldOffset(0x18)]
    [Source("175D6F0 sends the thread a message (295CE50)")]
    public DLThread* Thread;
}
