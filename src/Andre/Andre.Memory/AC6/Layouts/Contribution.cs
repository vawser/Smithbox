using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::GameDataMan points to at 0x60. It has no vtable, so the game doesn't tell its name. Contribution to the companies, kept when the mission is cleared.</summary>
[GameClass("CS::GameDataMan+60", Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct Contribution
{
    [FieldOffset(0x0)]
    [Source("constructor 481EE0, first member of the map at 8")]
    public nint StatesAllocator;

    /// <summary>Map from the CompanyContributePointParam ID to its state: 1 obtained in the running mission, 2 kept.</summary>
    [FieldOffset(0x8)]
    [Source("9912F0 stores 1 for a new entry, 991360 sets these to 2 after a cleared mission, 990B80 takes them out after a failed one (98F700); 98F430 loads them")]
    public nint States;

    /// <summary>Number of entries in the map.</summary>
    [FieldOffset(0x10)]
    [Source("size of the map at States")]
    public long StateCount;

    /// <summary>Contribution points of each of the 5 companies, without those of the running mission.</summary>
    [FieldOffset(0x18)]
    [Source("98F500 adds up CompanyContributePointParam point_0 to point_4 of the entries with state 2; 991270 reads one company")]
    public fixed int CompanyPoints[5];
}
