using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::ChrAsmModelRes. Its size isn't known: the struct ends at the last field found. Files of the armour, weapon and body models of a player-like character</summary>
[GameClass("CS::ChrAsmModelRes")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x128)]
public unsafe struct ChrAsmModelRes
{
    /// <summary>Updates left until the loaded parts replace the old ones.</summary>
    [FieldOffset(0x0)]
    [Source("ADA590 starts it at 2, counts it down and puts the newly loaded parts in place at 0")]
    public int SwapDelay;

    /// <summary>Files that are being loaded.</summary>
    [FieldOffset(0x8)]
    [Source("ADA590 adds the files it asks for (197A70) and starts nothing new while it isn't null")]
    public nint LoadingFiles;

    /// <summary>Every part is loaded again, not only the changed ones.</summary>
    [FieldOffset(0x20)]
    [Source("ADA590 loads every part again when it is set")]
    public bool IsReloadForced;

    /// <summary>0 none, 1 a requested change is being loaded, 2 its parts are in place.</summary>
    [FieldOffset(0x21)]
    [Source("ADA590 sets 1 when it asks for files while +300 of its settings is set, 2 when they were put in place, and 0 once that setting is clear again")]
    public byte SwapState;

    /// <summary>First of 31 part slots that follow each other.</summary>
    [FieldOffset(0x28)]
    [Source("ADA590 goes through 31 of them in steps of 38h")]
    public ChrAsmPartSlot FirstPart;

    /// <summary>vtable of an embedded DLTX::DLInplaceStr&lt;1,64,DLTX::DLCodedStr&lt;1&gt; &gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x78)]
    public nint DLInplaceStr_1_64_DLCodedStr_1;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x120)]
    public nint DLNonCopyable;
}
