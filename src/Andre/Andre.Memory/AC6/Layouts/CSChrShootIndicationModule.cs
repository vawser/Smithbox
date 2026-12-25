using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrShootIndicationModule. Characters whose shots at the main player are shown as warnings</summary>
[GameClass("CS::CSChrShootIndicationModule", Vtable = 0x38121F8, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSChrShootIndicationModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Allocator of the list of announced shooters.</summary>
    [FieldOffset(0x10)]
    [Source("862210 gives the address to 862880, which adds an entry to the list")]
    public nint IndicationsAllocator;

    /// <summary>First of the announced shooters.</summary>
    [FieldOffset(0x18)]
    [Source("862210 and 862330 go through the list from here in steps of 20")]
    public CSShootIndication* IndicationsBegin;

    /// <summary>End of the list of announced shooters.</summary>
    [FieldOffset(0x20)]
    [Source("862210 and 862330 stop there; 862330 moves it back by 20 when it removes an entry")]
    public nint IndicationsEnd;
}
