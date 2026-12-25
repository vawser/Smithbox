using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSFD4LocationImp. Updates the poses of characters, assets and effects, on several threads</summary>
[GameClass("CS::CSFD4LocationImp", Vtable = 0x3A76DF8, Size = 0x9D8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x9D8)]
public unsafe struct CSFD4Location
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The poses to update this frame.</summary>
    [FieldOffset(0x8)]
    [Source("constructor 12DAC50 makes it with room for 12288 poses, 12DB920 and 12DB970 add the poses that changed under the lock at 18")]
    public PoseList* PoseList;

    /// <summary>List of the models to tell about their new pose.</summary>
    [FieldOffset(0x10)]
    [Source("12DAC50 makes it with room for 1024 entries, 12DBA00 adds the objects that hand a model its new box, 12DBE90 runs and removes them after the poses")]
    public nint ModelExporterList;

    /// <summary>Not named yet. Seen: address passed as rcx to virtual 28 of CS::CSFD4LocationImp.</summary>
    [FieldOffset(0x50)]
    public ulong Unk_50;

    /// <summary>Not named yet. Seen: address passed as rcx to virtual 28 of CS::CSFD4LocationImp.</summary>
    [FieldOffset(0x4C8)]
    public ulong Unk_4C8;

    /// <summary>Not named yet. Seen: address passed as rcx to virtual 28 of CS::CSFD4LocationImp.</summary>
    [FieldOffset(0x9A0)]
    public ulong Unk_9A0;

    /// <summary>Queue of the location modifiers handed in.</summary>
    [FieldOffset(0x9D0)]
    [Source("constructor 12DAC50 makes it with 8 blocks of 128 entries, 12DB690 stores a modifier in it")]
    public LocationModifierQueue* LocationModifierQueue;
}
