using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrScanModule. The scan that marks enemies around the player</summary>
[GameClass("CS::CSChrScanModule", Vtable = 0x38258D0, Size = 0x70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct CSChrScanModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Kind of scan, from the head part.</summary>
    [FieldOffset(0x10)]
    [Source("8E9D30 copies EquipParamProtector.scanType; update 8EA000 goes by it")]
    public byte ScanType;

    /// <summary>Time in seconds the scan still runs.</summary>
    [FieldOffset(0x14)]
    [Source("8E9D30 copies EquipParamProtector.scanTime; update 8EA000 counts it down")]
    public float ScanRemainTime;

    /// <summary>Time in seconds until the scan starts.</summary>
    [FieldOffset(0x18)]
    [Source("8E9D30 copies TentativePlayerParam.scanEffectWaitTime; update 8EA000 counts it down before the scan starts")]
    public float EffectWaitTimer;

    /// <summary>Width of the scanned area in degrees.</summary>
    [FieldOffset(0x1C)]
    [Source("8E9D30 copies EquipParamProtector.scanAngle; 8E9880 takes half of it in radians")]
    public int ScanAngle;

    /// <summary>Reach of the scan in metres.</summary>
    [FieldOffset(0x20)]
    [Source("8E9D30 copies EquipParamProtector.scanDist; 8E9880 passes it on with the angle")]
    public float ScanDistance;

    /// <summary>Distance in metres up to which characters and assets get marked.</summary>
    [FieldOffset(0x24)]
    [Source("8EA840 and 8EA340 mark only what is no farther away than this")]
    public float MarkRadius;

    /// <summary>Allocator of the list of scanned characters.</summary>
    [FieldOffset(0x28)]
    [Source("8EB350 gives the address to 8EBEE0, which adds a handle to the list")]
    public nint ScannedChrsAllocator;

    /// <summary>First handle of the list of characters in the scan's area, 8 bytes each.</summary>
    [FieldOffset(0x30)]
    [Source("8EA5A0 and 8EA840 go through the handles and give the characters TentativePlayerParam.scanSpEffectId; 8EADD0 empties the list")]
    public nint ScannedChrsBegin;

    /// <summary>End of the list of characters in the scan's area.</summary>
    [FieldOffset(0x38)]
    [Source("8EA5A0 and 8EA840 stop there")]
    public nint ScannedChrsEnd;

    /// <summary>Not named yet. Seen: returned by 8E9A00 virtual CS::CSChrScanModule[20].</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Allocator of the map of scanned assets.</summary>
    [FieldOffset(0x48)]
    [Source("inferred: constructor stores the allocator in front of the head node of the map")]
    public nint ScannedAssetsAllocator;

    /// <summary>Head node of the map of scanned assets, whose key is the asset's handle.</summary>
    [FieldOffset(0x50)]
    [Source("8EB350 adds the handles of assets, 8EA340 marks them, 8EAC40 empties the map")]
    public nint ScannedAssetsHead;

    /// <summary>Number of assets in the map.</summary>
    [FieldOffset(0x58)]
    [Source("size of the map behind its head node; 8EAC40 sets it to 0")]
    public ulong ScannedAssetCount;
}
