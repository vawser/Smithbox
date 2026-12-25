using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrPartsLookAtModule. Turns weapons and body parts towards the target</summary>
[GameClass("CS::CSChrPartsLookAtModule", Vtable = 0x381EAE0, Size = 0x2A8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2A8)]
public unsafe struct CSChrPartsLookAtModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Number of entries in LookAts.</summary>
    [FieldOffset(0x10)]
    [Source("8BCB80, 8BCC40 and 8BCD70 return nothing for a number that isn't below it")]
    public int LookAtCount;

    /// <summary>One entry of 70 bytes for each part that can turn.</summary>
    [FieldOffset(0x18)]
    [Source("8BCB80, 8BCC40 and 8BCD70 return the entry at a number times 70; 8BD480 frees the array")]
    public nint LookAts;

    /// <summary>Not named yet. Seen: address passed as rcx to 8BCE40; set through 8BC6A0 to the result of 2923280, by 836600; set to argument rcx.</summary>
    [FieldOffset(0x20)]
    public CSChrPartsLookAtModule* Unk_20;
}
