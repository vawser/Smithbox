using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrSoundModule. Sounds of the character</summary>
[GameClass("CS::CSChrSoundModule", Vtable = 0x38261E8, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct CSChrSoundModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Plays the character's sounds.</summary>
    [FieldOffset(0x18)]
    [Source("constructor 8F1C30 makes an object of 238 bytes with 122A3A0; 8F22F0 updates it")]
    public nint SoundPlayer;

    /// <summary>Character the sounds belong to.</summary>
    [FieldOffset(0x28)]
    [Source("constructor 8F1C30 hands the character to 1237890, which stores it")]
    public ChrIns* Owner;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Not named yet. Seen: set to the result of 1238730; compared with CS::CSChrSoundModule+48; points to a table of 8-byte steps (UInt64).</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>The object that plays the sounds is made again in the next update.</summary>
    [FieldOffset(0x58)]
    [Source("inferred: 8F22F0 makes a new SoundPlayer with 122A3A0 only when it is set")]
    public bool IsRecreateRequested;
}
