using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::ObjIns points to at 0x194. It has no vtable, so the game doesn't tell its name. Breaks and fires asked for since the last update of an object</summary>
[GameClass("NS_SPRJ::ObjIns+194")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC)]
public unsafe struct ObjRequests
{
    /// <summary>Number of the entry in the break requests of WorldObjMan; -1 for none.</summary>
    [FieldOffset(0x0)]
    [Source("87A520 breaks the object with it; 866800 looks the entry up in the pools of WorldObjMan (E9DAD0), carries it out and sets -1")]
    public int BreakRequest;

    /// <summary>Number of the entry in the fire requests of WorldObjMan; -1 for none.</summary>
    [FieldOffset(0x8)]
    [Source("875CB0 lights the object with it; 866800 looks the entry up in the pools of WorldObjMan (E9DB10) and sets -1")]
    public int BurnRequest;
}
