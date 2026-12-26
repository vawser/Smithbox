using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSFD4ModelItemUpdater</summary>
[GameClass("NS_SPRJ::CSFD4ModelItemUpdater", Vtable = 0x2B55BA0, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct CSFD4ModelItemUpdater
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public SprjEzUpdateTask_SprjEzRabbitTask_CSFD4ModelItemUpdater EzUpdateTask_SprjEzRabbitTask_CSFD4ModelItemUpdater;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (or 2); changed by a calculation with itself (or Ah); compared with a calculation with NS_SPRJ::CSFD4ModelItemUpdater+48.</summary>
    [FieldOffset(0x48)]
    public uint Unk_48;
}
