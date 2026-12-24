using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSGeomModelInsDelayCreatorImp. Creates asset models off the main thread</summary>
[GameClass("CS::CSGeomModelInsDelayCreatorImp", Vtable = 0x2A86960, Size = 0xC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct GeomModelDelayCreator
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Start of the queued model requests.</summary>
    [FieldOffset(0x10)]
    [Source("first entry of the queued request list")]
    public nint RequestsBegin;

    /// <summary>End of the queued model requests.</summary>
    [FieldOffset(0x18)]
    [Source("one past the last queued request")]
    public nint RequestsEnd;

    /// <summary>End of the memory held for requests.</summary>
    [FieldOffset(0x20)]
    [Source("the list grows when the end reaches it")]
    public nint RequestsCapacityEnd;

    [FieldOffset(0x28)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask;

    [FieldOffset(0x50)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_50;

    [FieldOffset(0x78)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;

    /// <summary>Models are being created now.</summary>
    [FieldOffset(0xA1)]
    [Source("set when the work starts, cleared after the wait")]
    public bool IsRunning;

    /// <summary>The background work.</summary>
    [FieldOffset(0xA8)]
    [Source("created in the constructor and started by update")]
    public CSEzWork* Work;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;
}
