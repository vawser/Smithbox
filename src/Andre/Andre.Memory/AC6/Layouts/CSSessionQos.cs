using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSSessionQos</summary>
[GameClass("CS::CSSessionQos", Vtable = 0x3AD9A80, Size = 0xB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct CSSessionQos
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Part of the session manager that knows the platform library.</summary>
    [FieldOffset(0x8)]
    [Source("constructor 14FEFE0 stores its argument, the part at 48 of the session manager")]
    public nint SessionService;

    /// <summary>vtable of an embedded FD4::FD4Time, whose own fields aren't traced</summary>
    [FieldOffset(0x10)]
    public nint FD4Time;

    /// <summary>Connection measurements of the players, one object each.</summary>
    [FieldOffset(0x20)]
    [Source("14FF360 looks through all nine for a player, 14FF570 empties them")]
    public fixed long PlayerStats[9];

    [FieldOffset(0x98)]
    public DLFileOutputStream DLFileOutputStream;
}
