using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjFD4LocationAnimSkeletonToMdlObjIdxModifier</summary>
[GameClass("NS_SPRJ::SprjFD4LocationAnimSkeletonToMdlObjIdxModifier", Vtable = 0x2B4FE58, Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct SprjFD4LocationAnimSkeletonToMdlObjIdxModifier
{
    [FieldOffset(0x0)]
    public SprjFD4LocationModifier Base;

    /// <summary>Source of the animated pose</summary>
    [FieldOffset(0x88)]
    [Source("F311B0 stores its argument; F31390 reads the pose through it")]
    public SprjFD4LocationHkaPoseImporter* PoseImporter;
}
