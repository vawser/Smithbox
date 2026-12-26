using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSPlacementDebugManagerImpl. Debug tool that records where things stand and puts them there again</summary>
[GameClass("NS_SPRJ::CSPlacementDebugManagerImpl", Vtable = 0x2A9C9A0, Size = 0x250)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x250)]
public unsafe struct CSPlacementDebugManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Slot of the placement to put back; -1 for none.</summary>
    [FieldOffset(0x8)]
    [Source("C2B0D0 stores the slot it used, C2AC30 loads the placement of this slot after a debug load")]
    public int SlotIndex;

    /// <summary>A recorded placement is put back by itself after a debug load.</summary>
    [FieldOffset(0xC)]
    [Source("debug menu C2B8B0; C2AC30 then loads the placement after a debug load")]
    public bool IsAutoLoadEnabled;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0xD)]
    public byte Unk_D;

    /// <summary>Not named yet. Seen: set to 0; set to Ah.</summary>
    [FieldOffset(0x248)]
    public long Unk_248;
}
