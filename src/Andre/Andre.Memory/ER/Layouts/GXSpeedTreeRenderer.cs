using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSGraphicsImp points to at 0x98. It has no vtable, so the game doesn't tell its name. Gives trees made with SpeedTree their instance data.</summary>
[GameClass("CS::CSGraphicsImp+98", Size = 0x98)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x98)]
public unsafe struct GXSpeedTreeRenderer
{
    [FieldOffset(0x0)]
    [Source("class known from its vtable")]
    public GXSpeedTreeVertexStreamPatch* VertexStreamPatch;

    [FieldOffset(0x8)]
    [Source("class known from its vtable")]
    public GXSpeedTreeInstanceHandler* InstanceHandler;

    /// <summary>Buffer with the data of each tree instance.</summary>
    [FieldOffset(0x10)]
    [Source("2D00h bytes with a stride of 30h, given to the patch and the handler")]
    public nint InstanceBuffer;

    [FieldOffset(0x18)]
    [Source("read view of InstanceBuffer")]
    public nint InstanceBufferView;

    [FieldOffset(0x20)]
    [Source("constant buffer of 1F0h bytes given to the instance handler")]
    public nint TreeConstantBuffer;

    [FieldOffset(0x28)]
    [Source("five constant buffers made and freed together")]
    public fixed ulong ConstantBuffers[5];

    [FieldOffset(0x50)]
    [Source("number of entries made in the two arrays that follow")]
    public uint SlotCount;

    /// <summary>Not named yet. Seen: passed as rcx to 1EC9340; address passed as rcx to 1E956C0; passed as rcx to 1E9F0E0.</summary>
    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x60)]
    [Source("array of SlotCount pointers")]
    public nint Slots;

    [FieldOffset(0x68)]
    [Source("array of SlotCount entries, all cleared at creation")]
    public nint SlotStates;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 10; points to an object: reads its +0 (UInt64); passed as rcx to 13B4E0.</summary>
    [FieldOffset(0x90)]
    public ulong Unk_90;
}
