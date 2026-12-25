using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXSR::GXWorld</summary>
[GameClass("GXSR::GXWorld", Vtable = 0x3E60D98, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct GXWorld
{
    [FieldOffset(0x0)]
    public GXSgWorld Base;

    /// <summary>Not named yet. Seen: compared with GXSR::GXWorld+20; points to an object: reads its +0 (UInt64); passed as rcx to 2467020.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: compared with a calculation with GXSR::GXWorld+18; compared with GXSR::GXWorld+18; passed as rdx to 2467020.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x30)]
    public GXDecalManager* GXDecalManager;

    /// <summary>The world as the ray tracing hardware sees it.</summary>
    [FieldOffset(0x38)]
    [Source("23EEE30 creates it and calls 2443930, which makes a buffer named TLAS Buffer")]
    public GXRtWorld* RayTracingScene;
}
