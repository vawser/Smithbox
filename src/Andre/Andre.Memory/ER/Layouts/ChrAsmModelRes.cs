using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::ChrAsmModelRes. Files of the armour, weapon and body models of a player-like character</summary>
[GameClass("CS::ChrAsmModelRes", Vtable = 0x2B376B8, Size = 0x7C8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x7C8)]
public unsafe struct ChrAsmModelRes
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Updates left until the loaded parts replace the old ones.</summary>
    [FieldOffset(0x8)]
    [Source("9E86F0 counts it down and puts the newly loaded parts in place at 0")]
    public int SwapDelay;

    /// <summary>Files that are being loaded.</summary>
    [FieldOffset(0x10)]
    [Source("9E86F0 adds the files it asks for and starts nothing new while it isn't null")]
    public nint LoadingFiles;

    /// <summary>Every part is loaded again, not only the changed ones.</summary>
    [FieldOffset(0x28)]
    [Source("9E86F0 loads every part again when it is set")]
    public bool IsReloadForced;

    /// <summary>0 none, 1 a requested change is being loaded, 2 its parts are in place.</summary>
    [FieldOffset(0x29)]
    [Source("9E86F0 sets 1 when it asks for files while +2A8 of its settings is set, 2 when they were put in place, and 0 once that setting is clear again")]
    public byte SwapState;

    /// <summary>First of 27 part slots that follow each other.</summary>
    [FieldOffset(0x30)]
    [Source("9E80B0 sets up 27 of them in a row; 9E86F0 goes through them")]
    public ChrAsmPartSlot FirstPart;
}
