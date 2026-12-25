using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSGraphicsImp points to at 0xA0. It has no vtable, so the game doesn't tell its name. Gives trees made with SpeedTree their instance data.</summary>
[GameClass("CS::CSGraphicsImp+A0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE8)]
public unsafe struct GXSpeedTreeRenderer
{
    [FieldOffset(0x0)]
    [Source("function 1FBEF30 makes it with 28h bytes and gives it InstanceBuffer and its view; same place as in ER, where the class has a name")]
    public GXSpeedTreeVertexStreamPatch* VertexStreamPatch;

    [FieldOffset(0x8)]
    [Source("function 1FBEF30 makes it with 78h bytes and gives it the instance and constant buffers; same place as in ER, where the class has a name")]
    public GXSpeedTreeInstanceHandler* InstanceHandler;

    /// <summary>Buffer with the data of each tree instance.</summary>
    [FieldOffset(0x10)]
    [Source("function 1FBEF30 makes it with 2D00h bytes, 30h for each instance, and gives it to the patch and the handler")]
    public nint InstanceBuffer;

    [FieldOffset(0x18)]
    [Source("read view of InstanceBuffer")]
    public nint InstanceBufferView;

    [FieldOffset(0x20)]
    [Source("function 1FBEF30 makes it with 1F0h bytes and gives it to the instance handler")]
    public nint TreeConstantBuffer;

    /// <summary>Constant buffers for growing numbers of instances.</summary>
    [FieldOffset(0x28)]
    [Source("function 1FBEF30 makes five constant buffers of 220h to FF00h bytes and gives them to the instance handler")]
    public fixed ulong ConstantBuffers[5];

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x50)]
    public byte Unk_50;

    /// <summary>Not named yet. Seen: address passed as rdx to 2117D70; passed as r8 to 2117EF0.</summary>
    [FieldOffset(0x60)]
    public ulong Unk_60;

    /// <summary>Not named yet. Seen: set to a new object of 10h bytes.</summary>
    [FieldOffset(0x70)]
    public nint Unk_70;

    /// <summary>Not named yet. Seen: set to the result of 1C83BA0.</summary>
    [FieldOffset(0x78)]
    public nint Unk_78;

    [FieldOffset(0xA0)]
    [Source("number of entries made in the two arrays that follow")]
    public uint SlotCount;

    /// <summary>Not named yet. Seen: passed as rcx to 2123D20; address passed as rcx to 75568FD.</summary>
    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    [FieldOffset(0xB0)]
    [Source("array of SlotCount pointers")]
    public nint Slots;

    [FieldOffset(0xB8)]
    [Source("array of SlotCount entries, all cleared at creation")]
    public nint SlotStates;

    /// <summary>Not named yet. Seen: passed as rcx to 11D620; tested for 0; set to 0.</summary>
    [FieldOffset(0xE0)]
    public ulong Unk_E0;
}
