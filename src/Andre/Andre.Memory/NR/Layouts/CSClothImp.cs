using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSClothImp</summary>
[GameClass("CS::CSClothImp", Vtable = 0x2C9D938, Size = 0x70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct CSClothImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of the list of bodies waiting to be added</summary>
    [FieldOffset(0x8)]
    [Source("D84710 passes it as the head of the vector at +10")]
    public nint PendingBodiesAllocator;

    /// <summary>Start of the list of physics bodies the cloth is about to be told of, 8 bytes each: body ID, then 1 to add or 0 to remove. Nothing found writes 0.</summary>
    [FieldOffset(0x10)]
    [Source("D84710 (from the ragdoll's DB4880) adds body IDs marked 1; D84CE0 has the cloth add each one marked 1, take out each one marked 0, and empties the list")]
    public nint PendingBodiesBegin;

    /// <summary>End of the list of waiting bodies</summary>
    [FieldOffset(0x18)]
    [Source("D84749 adds an entry here, D84DC8 sets it back to the start")]
    public nint PendingBodiesEnd;

    /// <summary>End of the memory of the list of waiting bodies</summary>
    [FieldOffset(0x20)]
    [Source("D84743 compares the end with it before it enlarges the list")]
    public nint PendingBodiesCapacityEnd;

    /// <summary>Seconds the cloth moves on in this frame</summary>
    [FieldOffset(0x30)]
    [Source("D84B60 sets it to a fixed step for the frame rate; 3E2E20 passes it to the cloth of characters")]
    public float FrameTime;

    /// <summary>Which time the cloth moves on by: 0 the time of the frame, 1 always 1/30 second, 2 always 1/60 second</summary>
    [FieldOffset(0x38)]
    [Source("D84B60 picks the time for FrameTime with it out of three")]
    public int FrameTimeMode;

    [FieldOffset(0x3C)]
    public uint Unk_3C;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x40)]
    public byte Unk_40;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x41)]
    public byte Unk_41;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x42)]
    public byte Unk_42;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x43)]
    public byte Unk_43;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x44)]
    public byte Unk_44;

    /// <summary>Not named yet. Seen: compared with a calculation with CS::ChrIns+40C ClothOutOfViewFrames; used in cmovge with a calculation with CS::ChrIns+40C ClothOutOfViewFrames.</summary>
    [FieldOffset(0x48)]
    public uint Unk_48;

    /// <summary>Not named yet. Seen: used in addss with a calculation with the result of 269A480.</summary>
    [FieldOffset(0x4C)]
    public float Unk_4C;

    /// <summary>Not named yet. Seen: used in mulss with CS::CSClothImp+50; mulss CS::CSClothImp+50.</summary>
    [FieldOffset(0x50)]
    public float Unk_50;
}
