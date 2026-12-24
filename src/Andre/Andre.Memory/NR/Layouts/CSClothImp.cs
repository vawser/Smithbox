using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSClothImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSClothImp", Vtable = 0x2C9D938)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x54)]
public unsafe struct CSClothImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of the list of removed bodies</summary>
    [FieldOffset(0x8)]
    [Source("D84710 passes it as the head of the vector at +10")]
    public nint RemovedBodiesAllocator;

    /// <summary>Start of the list of physics bodies that were removed</summary>
    [FieldOffset(0x10)]
    [Source("D84710 (from the ragdoll's removal DB4880) adds body IDs; D84CE0 tells the cloth about each and empties the list")]
    public nint RemovedBodiesBegin;

    /// <summary>End of the list of removed bodies</summary>
    [FieldOffset(0x18)]
    [Source("D84749 adds an entry here, D84DC8 sets it back to the start")]
    public nint RemovedBodiesEnd;

    /// <summary>End of the memory of the list of removed bodies</summary>
    [FieldOffset(0x20)]
    [Source("D84743 compares the end with it before it enlarges the list")]
    public nint RemovedBodiesCapacityEnd;

    /// <summary>Seconds the cloth moves on in this frame</summary>
    [FieldOffset(0x30)]
    [Source("D84B60 sets it to a fixed step for the frame rate; 3E2E20 passes it to the cloth of characters")]
    public float FrameTime;

    [FieldOffset(0x38)]
    public uint Unk_38;

    [FieldOffset(0x3C)]
    public uint Unk_3C;

    [FieldOffset(0x40)]
    public byte Unk_40;

    [FieldOffset(0x41)]
    public byte Unk_41;

    [FieldOffset(0x42)]
    public byte Unk_42;

    [FieldOffset(0x43)]
    public byte Unk_43;

    [FieldOffset(0x44)]
    public byte Unk_44;

    [FieldOffset(0x48)]
    public uint Unk_48;

    [FieldOffset(0x4C)]
    public float Unk_4C;

    [FieldOffset(0x50)]
    public float Unk_50;
}
