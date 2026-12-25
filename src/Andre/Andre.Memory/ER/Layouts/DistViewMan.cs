using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSDistViewManagerImp. Runs the far view (telescope) camera</summary>
[GameClass("CS::CSDistViewManagerImp", Vtable = 0x2A5DB88, Size = 0x108)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x108)]
public unsafe struct DistViewMan
{
    [FieldOffset(0x0)]
    public CSStepLocal_CSDistViewManager Base;

    /// <summary>Camera used for the far view.</summary>
    [FieldOffset(0xA8)]
    [Source("set by its setter, update moves it")]
    public CSDistViewCam* Camera;

    [FieldOffset(0xB0)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask;

    /// <summary>Far view that was asked for; -1 for none.</summary>
    [FieldOffset(0xD8)]
    [Source("EMEVD 2003[75] Use Far-view Camera, Far-view ID argument")]
    public int FarViewId;

    /// <summary>Entity ID of the asset the camera is placed at.</summary>
    [FieldOffset(0xDC)]
    [Source("EMEVD 2003[75] Asset Entity ID argument")]
    public int AssetEntityId;

    /// <summary>Dummy poly the camera is placed at.</summary>
    [FieldOffset(0xE0)]
    [Source("EMEVD 2003[75] Dummypoly ID argument, looked up on that asset")]
    public int DummyPolyId;

    /// <summary>Not named yet. Seen: points to an object: reads its +410 (UInt64); passed as rcx to 5515E0; used in add with a calculation with DistViewMan&lt;CS::CSDistViewManagerImp&gt;+E8.</summary>
    [FieldOffset(0xE8)]
    public ulong Unk_E8;

    /// <summary>Not named yet. Seen: set to a calculation with DistViewMan&lt;CS::CSDistViewManagerImp&gt;+E8; compared with a calculation with DistViewMan&lt;CS::CSDistViewManagerImp&gt;+E8; set to 0.</summary>
    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x100)]
    public ushort Unk_100;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x102)]
    public byte Unk_102;
}
