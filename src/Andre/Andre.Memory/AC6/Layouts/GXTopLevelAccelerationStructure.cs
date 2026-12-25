using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXRT::GXTopLevelAccelerationStructure. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXRT::GXTopLevelAccelerationStructure")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct GXTopLevelAccelerationStructure
{
    /// <summary>Not named yet. Seen: passed as rcx to 2382E20; tested for 0; set to 0.</summary>
    [FieldOffset(0x50)]
    public ulong Unk_50;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rcx to 2921E60.</summary>
    [FieldOffset(0x58)]
    public ulong Unk_58;
}
