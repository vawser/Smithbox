using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSDistViewManagerImp. Its size isn't known: the struct ends at the last field found. Runs the far view (telescope) camera</summary>
[GameClass("CS::CSDistViewManagerImp", Vtable = 0x2C22F48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xDB)]
public unsafe struct DistViewMan
{
    [FieldOffset(0x0)]
    public CSStepLocal_CSDistViewManager Base;

    /// <summary>Camera used for the far view.</summary>
    [FieldOffset(0xA8)]
    [Source("set by its setter 5657E0")]
    public CSDistViewCam* Camera;

    /// <summary>Far view that was asked for; -1 for none.</summary>
    [FieldOffset(0xB0)]
    [Source("EMEVD 2003[75] handler 58CBA0 passes the Far-view ID argument through 5657F0")]
    public int FarViewId;

    /// <summary>Entity ID of the asset the camera is placed at.</summary>
    [FieldOffset(0xB4)]
    [Source("EMEVD 2003[75] Asset Entity ID argument")]
    public int AssetEntityId;

    /// <summary>Dummy poly the camera is placed at.</summary>
    [FieldOffset(0xB8)]
    [Source("EMEVD 2003[75] Dummypoly ID argument, looked up on that asset")]
    public int DummyPolyId;

    /// <summary>Not named yet. Seen: tested for 0.</summary>
    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    /// <summary>The far view is being shown.</summary>
    [FieldOffset(0xD1)]
    [Source("5653B0 sets it with the far view weather and 565400 clears it; 5652D0 returns it to nine other functions")]
    public bool IsActive;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xD8)]
    public byte Unk_D8;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xDA)]
    public byte Unk_DA;
}
