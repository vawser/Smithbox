using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrTalkModule. Conversations of the character</summary>
[GameClass("CS::CSChrTalkModule", Vtable = 0x3812550, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSChrTalkModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Handle of the character that last attacked this one; -1 is none.</summary>
    [FieldOffset(0x18)]
    [Source("8635E0 stores the handle of the character it is given, called by the hit code 8777C0, or -1 without one; for the main player it goes on to PlayerAttackerHandle of CSWorldTalkManImpl")]
    public ulong AttackerHandle;
}
