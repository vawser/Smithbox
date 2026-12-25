using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSFD4ModelItemUpdater</summary>
[GameClass("CS::CSFD4ModelItemUpdater", Vtable = 0x3A85A68, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct CSFD4ModelItemUpdater
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public CSEzUpdateTask_CSEzRabbitTask_CSFD4ModelItemUpdater EzUpdateTask_CSEzRabbitTask_CSFD4ModelItemUpdater;

    /// <summary>Not named yet. Seen: passed as rcx to 133F2E0; set through 132C590 to argument r8, by 1326D30 virtual CS::CSFD4ModelItemAttachSystem[8]; set to argument r8.</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (or 2); changed by a calculation with itself (or Ah); compared with a calculation with CS::CSFD4ModelItemUpdater+48.</summary>
    [FieldOffset(0x48)]
    public uint Unk_48;
}
