using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXSLODCaptureOperator</summary>
[GameClass("GXSR::GXSLODCaptureOperator", Vtable = 0x3266218, Size = 0x170)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x170)]
public unsafe struct GXSLODCaptureOperator
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>0 while nothing is captured.</summary>
    [FieldOffset(0x8)]
    [Source("2EE5C0 sets 2 for a new capture; 3BCE00 sets 0 before saving")]
    public int Phase;

    /// <summary>Step inside the phase, or how the last capture ended.</summary>
    [FieldOffset(0xC)]
    [Source("3BCE00 sets 3 before saving, 4 when it worked, and 5 or 6 when a callback failed")]
    public int Step;

    [FieldOffset(0x10)]
    [Source("3BCBC0 sets it to \"Default\"; 3BCE00 saves under it when Name is empty")]
    public DLAllocatedStr_1 DefaultName;

    /// <summary>Name to save the capture under.</summary>
    [FieldOffset(0x40)]
    [Source("2EE5C0 copies the wanted name here; 3BCE00 hands it to the save callback")]
    public DLAllocatedStr_1 Name;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 20; tested for 0.</summary>
    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 20; tested for 0.</summary>
    [FieldOffset(0xE8)]
    public ulong Unk_E8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 20; tested for 0.</summary>
    [FieldOffset(0x128)]
    public ulong Unk_128;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 20; tested for 0.</summary>
    [FieldOffset(0x168)]
    public ulong Unk_168;
}
