using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::ChrRes. Files of one character: models, animations, sounds, effects and AI scripts</summary>
[GameClass("NS_SPRJ::ChrRes", Vtable = 0x2A26018, Size = 0x98)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x98)]
public unsafe struct ChrRes
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x60)]
    public byte Unk_60;

    /// <summary>0 not loaded, 1 asks for the files, 2 waits for them, 4 gives them back, 6 ready; 3, 5 and 7 are steps between.</summary>
    [FieldOffset(0x78)]
    [Source("A06ED0 calls the state's function from a table; ChrIns virtual 60 (9F37B0) compares 6")]
    public int State;

    /// <summary>State to change to; -1 for none.</summary>
    [FieldOffset(0x7C)]
    [Source("A06ED0 changes State to it and sets -1")]
    public int NextState;

    /// <summary>Seconds in the present state.</summary>
    [FieldOffset(0x80)]
    [Source("A06ED0 adds the frame time and sets 0 when State changes")]
    public float StateTime;

    /// <summary>The files of the character are wanted.</summary>
    [FieldOffset(0x84)]
    [Source("the state functions A07580, A071D0 and A072A0 go on to load while it is set and unload when it is clear")]
    public bool IsLoadRequested;

    /// <summary>Model, animation and texture files of the character, shared by all characters of the same ID.</summary>
    [FieldOffset(0x88)]
    [Source("A07020 asserts it as m_pEneDat and fills it from EneDatMan, A07110 gives it back")]
    public nint ChrFiles;
}
