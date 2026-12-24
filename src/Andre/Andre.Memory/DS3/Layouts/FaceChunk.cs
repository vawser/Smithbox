using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::CSMenuSystemSaveLoad::FaceChunk. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::CSMenuSystemSaveLoad::FaceChunk", Vtable = 0x2815BB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xEA0)]
public unsafe struct FaceChunk
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0xE98)]
    public ulong Unk_E98;
}
