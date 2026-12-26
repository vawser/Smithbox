using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::StageRend points to at 0x560. It has no vtable, so the game doesn't tell its name. List of everything that has levels of detail. It is updated on three worker threads.</summary>
[GameClass("NS_SPRJ::StageRend+560")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x338)]
public unsafe struct CSLodWorld
{
    /// <summary>What the camera can see, used for the distances.</summary>
    [FieldOffset(0x0)]
    [Source("F3C190 rebuilds it from the game camera each frame; F3B650 destroys it with 1BB490")]
    public GXViewVolume ViewVolume;

    /// <summary>First entry of the linked list of models.</summary>
    [FieldOffset(0x2E0)]
    [Source("F3BFB0 puts a new entry in front; F3C040 takes entries out; the next entry is at 60h of an entry")]
    public nint FirstModel;

    [FieldOffset(0x2E8)]
    [Source("F3BFB0 adds 1 and F3C040 takes 1 away")]
    public int ModelCount;

    [FieldOffset(0x2EC)]
    [Source("F3BFB0 and F3C040 set 1; F3C190 then divides the list again and sets 0")]
    public int IsListChanged;

    /// <summary>First model each worker updates.</summary>
    [FieldOffset(0x2F0)]
    [Source("F3C190 cuts the list into three equal parts and stores the first entry of each")]
    public fixed ulong ShareStarts[3];

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 8; passed as rcx to 115B7F0.</summary>
    [FieldOffset(0x310)]
    public ulong Unk_310;

    [FieldOffset(0x318)]
    [Source("F3B650 deletes the three; one for each part of the list")]
    public fixed ulong UpdateTasks[3];

    [FieldOffset(0x330)]
    [Source("vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced")]
    public nint Lock;
}
