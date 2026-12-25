using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>DLMOW::MOEmitterObject</summary>
[GameClass("DLMOW::MOEmitterObject", Vtable = 0x40DBA88, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct MOEmitterObject
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Wwise ID made from the name</summary>
    [FieldOffset(0x20)]
    [Source("constructors 2CD0410, 2CD0460 and 2CD04C0 set up the ID and name at +20 with 2CC50D0; 2CC4E40 stores the ID made from the name")]
    public ulong NameId;

    /// <summary>Not named yet. Seen: passed as rdx to 2CEC320; set to 0.</summary>
    [FieldOffset(0x58)]
    public uint Unk_58;
}
