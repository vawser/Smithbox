using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrDirectionalAlertModule. Alert that tells the player which side something comes from</summary>
[GameClass("CS::CSChrDirectionalAlertModule", Vtable = 0x38057A0, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSChrDirectionalAlertModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>
    /// Bit 0: IsFromFront. Something comes from the front, seen from the camera (8245F0 and 824D00 set it for up to 45 degrees from the camera's direction (824390))<br/>
    /// Bit 1: IsFromRight. Something comes from the right, seen from the camera (8245F0 and 824D00 set it for other angles above 0; the debug menu 824740 calls 90 degrees right)<br/>
    /// Bit 2: IsFromBack. Something comes from behind, seen from the camera (8245F0 and 824D00 set it from 135 degrees on; the debug menu 824740 calls 180 degrees behind)<br/>
    /// Bit 3: IsFromLeft. Something comes from the left, seen from the camera (8245F0 and 824D00 set it for other angles below 0; the debug menu 824740 calls -90 degrees left)<br/>
    /// </summary>
    [FieldOffset(0x10)]
    public byte Flags_10;
    public readonly bool IsFromFront => (Flags_10 >> 0 & 1) != 0;
    public readonly bool IsFromRight => (Flags_10 >> 1 & 1) != 0;
    public readonly bool IsFromBack => (Flags_10 >> 2 & 1) != 0;
    public readonly bool IsFromLeft => (Flags_10 >> 3 & 1) != 0;
}
