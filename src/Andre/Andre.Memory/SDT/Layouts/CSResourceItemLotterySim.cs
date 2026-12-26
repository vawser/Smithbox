using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSResourceItemLotterySim. Debug tool that draws from resource item lots many times and lists the results.</summary>
[GameClass("NS_SPRJ::CSResourceItemLotterySim", Vtable = 0x2A9E620, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSResourceItemLotterySim
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>ResourceItemLotParam ID to draw from.</summary>
    [FieldOffset(0x8)]
    [Source("debug menu C35120, ID of the resource item lot")]
    public int ItemLotId;

    /// <summary>How many draws to make.</summary>
    [FieldOffset(0xC)]
    [Source("debug menu C35120, target number of draws")]
    public int TargetDrawCount;

    /// <summary>ResourceItemLotParam ID the running test draws from.</summary>
    [FieldOffset(0x10)]
    [Source("C346C0 copies it from ItemLotId at the start")]
    public int RunningItemLotId;

    /// <summary>How many draws the running test makes.</summary>
    [FieldOffset(0x14)]
    [Source("C346C0 copies it from TargetDrawCount at the start; C34B80 prints it as the total")]
    public int RunningTargetCount;

    /// <summary>How many draws were made so far.</summary>
    [FieldOffset(0x18)]
    [Source("C346C0 starts it at 0; C34B80 prints it against the total")]
    public int DrawCount;

    /// <summary>Number of entries in Results.</summary>
    [FieldOffset(0x1C)]
    [Source("C34F90 walks Results with it")]
    public int ResultCount;

    /// <summary>What the draws gave.</summary>
    [FieldOffset(0x20)]
    [Source("C34F90 frees them, 208 bytes each")]
    public nint Results;
}
