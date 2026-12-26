using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSMenuSystemSaveLoad::FaceChunk. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::CSMenuSystemSaveLoad::FaceChunk", Vtable = 0x29F2420)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE60)]
public unsafe struct FaceChunk
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: inc; set to 0.</summary>
    [FieldOffset(0xE58)]
    public ulong Unk_E58;
}
