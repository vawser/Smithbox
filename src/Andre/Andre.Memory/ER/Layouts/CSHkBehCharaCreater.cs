using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSHkBehCharaCreater</summary>
[GameClass("CS::CSHkBehCharaCreater", Vtable = 0x2B8D768, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct CSHkBehCharaCreater
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Slots of the characters being created</summary>
    [FieldOffset(0x10)]
    [Source("C147D0 creates it, entries of 48h bytes")]
    public nint Slots;

    /// <summary>Number of slots</summary>
    [FieldOffset(0x28)]
    [Source("C147D0 sets it to 600h")]
    public int SlotCapacity;

    [FieldOffset(0x30)]
    public DLPlainLightMutex DLPlainLightMutex;
}
