using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSMenuSystemSaveLoad::FaceChunk. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSMenuSystemSaveLoad::FaceChunk", Vtable = 0x2AC76B0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x11E8)]
public unsafe struct FaceChunk
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: inc; set to 0.</summary>
    [FieldOffset(0x11E0)]
    public ulong Unk_11E0;
}
