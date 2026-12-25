using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSFD4ModelItemAttachSystem</summary>
[GameClass("CS::CSFD4ModelItemAttachSystem", Vtable = 0x3A84C68, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct CSFD4ModelItemAttachSystem
{
    [FieldOffset(0x0)]
    public FD4ComponentAttachSystemBase Base;

    /// <summary>Part that updates the model; made when it is first needed</summary>
    [FieldOffset(0x30)]
    [Source("constructor 1326930 clears it; 1326D30 makes the object the first time it is needed")]
    public CSFD4ModelItemUpdater* Updater;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;
}
