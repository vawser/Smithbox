using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjWorldAreaTalk. Talk data of one map area, loaded and unloaded with the area</summary>
[GameClass("NS_SPRJ::SprjWorldAreaTalk", Vtable = 0x2BD3FD0, Size = 0x88)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x88)]
public unsafe struct SprjWorldAreaTalk
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>World information of the map area</summary>
    [FieldOffset(0x8)]
    [Source("constructor 11CDA90 stores its argument; 11CE5C0 prints the area name and index from it")]
    public nint AreaInfo;

    /// <summary>Number of entries in Blocks</summary>
    [FieldOffset(0x10)]
    [Source("constructor 11CDA90 stores it; 11CE4C0 updates that many blocks")]
    public int BlockCount;

    /// <summary>Talk data of the blocks of the area, one after the other</summary>
    [FieldOffset(0x18)]
    [Source("constructor 11CDA90 stores it; 11CE4C0 walks it in steps of B0h")]
    public SprjWorldBlockTalk* Blocks;

    /// <summary>0 loading, 1 loaded this frame, 2 in use, 3 unloading, 4 unloaded this frame, 5 not loaded</summary>
    [FieldOffset(0x20)]
    [Source("constructor 11CDA90 starts it at 5; the update 11CE4C0 and the request 11CE680 move it on")]
    public int LoadState;

    /// <summary>Not named yet. Seen: address passed as rcx to 25ECEA0; address passed as rcx to 25ED270; address passed as rcx to 25ED280.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;
}
