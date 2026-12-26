using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::ChrAsmModelRes. Files of the armour, weapon and body models of a player-like character</summary>
[GameClass("NS_SPRJ::ChrAsmModelRes", Vtable = 0x2B2F7A0, Size = 0xC98)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC98)]
public unsafe struct ChrAsmModelRes
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Updates left until the loaded parts replace the old ones.</summary>
    [FieldOffset(0x8)]
    [Source("E7B000 counts it down and puts the newly loaded parts in place at 0")]
    public int SwapDelay;

    /// <summary>Updates left until the new armour files are asked for.</summary>
    [FieldOffset(0xC)]
    [Source("E7B000 sets 2 when it gives back an armour file that has to be replaced, counts it down and then asks for the new armour files")]
    public int ArmourLoadDelay;

    /// <summary>Files that are being loaded.</summary>
    [FieldOffset(0x10)]
    [Source("E7B000 adds the files it asks for (728060) and starts nothing new while it isn't null")]
    public nint LoadingFiles;

    /// <summary>Every part is loaded again, not only the changed ones.</summary>
    [FieldOffset(0x28)]
    [Source("E7B000 loads every part again when it is set; it sets it when one of the next flags changes")]
    public bool IsReloadForced;

    /// <summary>0 none, 1 a requested change is being loaded, 2 its parts are in place.</summary>
    [FieldOffset(0x29)]
    [Source("E7B000 sets 1 when it asks for files while an argument is set, 2 when they were put in place, and 0 once the argument is clear again")]
    public byte SwapState;

    /// <summary>Body the parts are loaded for: 1 male, 0 female.</summary>
    [FieldOffset(0x2A)]
    [Source("E7B000 stores its argument, which A361C0 takes from PlayerGameData.Gender (1 without one), and picks faceScaleM instead of faceScaleF of EquipParamProtector by it")]
    public byte Gender;

    /// <summary>New parts were put in place in this update.</summary>
    [FieldOffset(0x2E)]
    [Source("E7B000 sets it when it put loaded parts in place and clears it when it starts; A361C0 then refreshes the character")]
    public bool WerePartsSwapped;

    /// <summary>First of 33 part slots that follow each other.</summary>
    [FieldOffset(0x30)]
    [Source("constructor E7AAF0 sets up 33 of them in a row; E7B000 goes through them")]
    public ChrAsmPartSlot FirstPart;

    /// <summary>Texture made for the face; null for none.</summary>
    [FieldOffset(0xC90)]
    [Source("E7B000 gets it from FaceGenManImp (990DA0) for part 0 and gives it back (991050)")]
    public nint FaceTexture;
}
