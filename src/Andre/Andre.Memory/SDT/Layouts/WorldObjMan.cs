using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::WorldObjManImp. Holds the objects of every loaded map block</summary>
[GameClass("NS_SPRJ::WorldObjManImp", Vtable = 0x29EC048, Size = 0x8086D0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8086D0)]
public unsafe struct WorldObjMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The loaded maps' area and block information.</summary>
    [FieldOffset(0x10)]
    [Source("constructor 896D40 stores its argument")]
    public WorldRes* WorldRes;

    /// <summary>Number of map areas.</summary>
    [FieldOffset(0x18)]
    [Source("896D40 counts the array after it")]
    public int AreaCount;

    /// <summary>Array of map areas.</summary>
    [FieldOffset(0x20)]
    [Source("896D40 makes entries of 20h bytes")]
    public nint Areas;

    /// <summary>Number of map blocks.</summary>
    [FieldOffset(0x28)]
    [Source("896D40 counts the array after it")]
    public int BlockCount;

    /// <summary>Array of map blocks.</summary>
    [FieldOffset(0x30)]
    [Source("896D40 makes WorldBlockObj entries of 40410h bytes")]
    public nint Blocks;

    /// <summary>Physics bodies in motion, counted in this update.</summary>
    [FieldOffset(0x38)]
    [Source("87A520 and 87FB90 add the bodies of each object, 89A210 sets 0")]
    public int MovingBodyCount;

    /// <summary>Physics bodies in motion in the last update.</summary>
    [FieldOffset(0x3C)]
    [Source("89A210 copies the finished count here; nothing was found that reads it")]
    public int LastMovingBodyCount;

    /// <summary>How early moving bodies are put to rest; rises by 1 for every 200 of them.</summary>
    [FieldOffset(0x40)]
    [Source("89A210 sets it to a two hundredth of the last count and gives it to every object with 877AB0")]
    public int DeactivationLevel;

    /// <summary>Not named yet. Seen: set to the result of 19DE730; passed as rcx to 8D81D0; passed as rcx to 115B7F0.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;

    /// <summary>Not named yet. Seen: set to the result of 19DE730; passed as rdx to 88DD10; passed as rcx to 115B7F0.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>Not named yet. Seen: points to an object: reads its +4 (UInt32); points to an object: reads its +0 (UInt8); points to an object: reads its +1 (UInt8).</summary>
    [FieldOffset(0x78)]
    public ulong Unk_78;

    /// <summary>Not named yet. Seen: set to the result of 19DE730; passed as rcx to 8D8260; passed as rcx to 115B7F0.</summary>
    [FieldOffset(0x80)]
    public ulong Unk_80;

    /// <summary>Not named yet. Seen: set to the result of 19DE730; passed as rdx to 88E390; passed as rcx to 115B7F0.</summary>
    [FieldOffset(0x88)]
    public ulong Unk_88;

    /// <summary>Not named yet. Seen: points to an object: reads its +4 (UInt32); points to an object: reads its +0 (UInt8); points to an object: reads its +1 (UInt8).</summary>
    [FieldOffset(0x90)]
    public ulong Unk_90;

    [FieldOffset(0x808558)]
    public SprjEzVoidTask_SprjEzRabbitNoUpdateTask EzVoidTask_SprjEzRabbitNoUpdateTask;
}
