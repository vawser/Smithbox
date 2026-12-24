using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSMenuSystemSaveLoad</summary>
[GameClass("CS::CSMenuSystemSaveLoad", Vtable = 0x2C43570, Size = 0x1490)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1490)]
public unsafe struct CSMenuSystemSaveLoad
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>vtable of an embedded CS::CSMenuSystemSaveLoad::FaceChunk, whose own fields aren't traced</summary>
    [FieldOffset(0x10)]
    public nint FaceChunk;
}
