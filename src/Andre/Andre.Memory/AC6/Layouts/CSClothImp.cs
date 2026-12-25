using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSClothImp</summary>
[GameClass("CS::CSClothImp", Vtable = 0x3ABFB10, Size = 0x70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct CSClothImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rcx to 1459850.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Allocator of the list of bodies waiting to be added</summary>
    [FieldOffset(0x10)]
    [Source("1455FB0 passes it as the head of the vector at 10")]
    public nint PendingBodiesAllocator;

    /// <summary>Start of the list of physics bodies the cloth is about to be told of, 8 bytes each: body ID, then 1</summary>
    [FieldOffset(0x18)]
    [Source("constructor 1455CA0 clears it; 1455FB0 adds a body ID with a 1 behind it to the list from here to PendingBodiesEnd")]
    public nint PendingBodiesBegin;

    /// <summary>End of the list of waiting bodies</summary>
    [FieldOffset(0x20)]
    [Source("1455FB0 writes the new entry here and raises it by 8")]
    public nint PendingBodiesEnd;

    /// <summary>End of the memory of the list of waiting bodies</summary>
    [FieldOffset(0x28)]
    [Source("1455FB0 compares the end with it before it enlarges the list")]
    public nint PendingBodiesCapacityEnd;

    /// <summary>Seconds the cloth moves on in this frame</summary>
    [FieldOffset(0x38)]
    [Source("73AE90 returns it as a time")]
    public float FrameTime;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x44)]
    public byte Unk_44;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x45)]
    public byte Unk_45;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x47)]
    public byte Unk_47;

    /// <summary>Not named yet. Seen: compared with CS::ChrIns+41FC ClothUpdateCount.</summary>
    [FieldOffset(0x4C)]
    public uint Unk_4C;

    /// <summary>Not named yet. Seen: used in addss with a calculation with the result of 307A3EC.</summary>
    [FieldOffset(0x50)]
    public float Unk_50;
}
