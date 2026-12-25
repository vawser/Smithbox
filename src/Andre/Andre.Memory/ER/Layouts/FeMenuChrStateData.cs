using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::FeMenuChrStateData. Status icons the player should have, filled for the HUD</summary>
[GameClass("CS::FeMenuChrStateData", Vtable = 0x2AA2EE0, Size = 0x168)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x168)]
public unsafe struct FeMenuChrStateData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Icon of the first entry; 8-byte entries follow each other from here</summary>
    [FieldOffset(0x8)]
    [Source("776080 reads entries of 8 bytes and looks the icon up with it (73E1B0)")]
    public int FirstIcon;

    /// <summary>State of the first entry</summary>
    [FieldOffset(0xC)]
    [Source("handed on as the state of the icon (776080)")]
    public bool IsFirstActive;

    /// <summary>Number of used entries</summary>
    [FieldOffset(0x160)]
    [Source("end of the loop in 776080")]
    public int Count;
}
