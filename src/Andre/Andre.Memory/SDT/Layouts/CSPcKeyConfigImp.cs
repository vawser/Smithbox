using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSPcKeyConfigImp. Its size isn't known: the struct ends at the last field found. Key assignment of the PC version and the mouse settings</summary>
[GameClass("NS_SPRJ::CSPcKeyConfigImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x718)]
public unsafe struct CSPcKeyConfigImp
{
    /// <summary>Pad button of game action 0 as delivered; each of the 45 actions has 20 bytes: pad button, key, key held with it, mouse button, key held with that</summary>
    [FieldOffset(0x0)]
    [Source("797420 copies DefaultKeyAssignParam.padKeyId of game action 0")]
    public int DefaultPadKey0;

    /// <summary>Key of game action 0 as delivered</summary>
    [FieldOffset(0x4)]
    [Source("797420 copies DefaultKeyAssignParam.keyboardKeyId of game action 0")]
    public int DefaultKeyboardKey0;

    /// <summary>Key held together with DefaultKeyboardKey0; 0 for none</summary>
    [FieldOffset(0x8)]
    [Source("797420 copies DefaultKeyAssignParam.keyboardModifyKey of game action 0")]
    public int DefaultKeyboardModifier0;

    /// <summary>Mouse button of game action 0 as delivered</summary>
    [FieldOffset(0xC)]
    [Source("797420 copies DefaultKeyAssignParam.mouseKeyId of game action 0")]
    public int DefaultMouseKey0;

    /// <summary>Key held together with DefaultMouseKey0; 0 for none</summary>
    [FieldOffset(0x10)]
    [Source("797420 copies DefaultKeyAssignParam.mouseModifyKey of game action 0")]
    public int DefaultMouseModifier0;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::CSPcKeyConfigImp+578.</summary>
    [FieldOffset(0x1F4)]
    public uint Unk_1F4;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::CSPcKeyConfigImp+618.</summary>
    [FieldOffset(0x294)]
    public uint Unk_294;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::CSPcKeyConfigImp+62C; is an index into a table; points to a table of 1-byte steps (UInt32).</summary>
    [FieldOffset(0x2A8)]
    public uint Unk_2A8;

    [FieldOffset(0x370)]
    public Vector4 Unk_370;

    [FieldOffset(0x380)]
    public uint Unk_380;

    /// <summary>Pad button of game action 0 in use; the other 44 actions follow, 20 bytes each</summary>
    [FieldOffset(0x384)]
    [Source("797420 copies the default here; 797DF0 compares it when conflicts are solved")]
    public int PadKey0;

    /// <summary>Key of game action 0 in use</summary>
    [FieldOffset(0x388)]
    [Source("796D50 compares the keys of all 45 actions from here")]
    public int KeyboardKey0;

    /// <summary>Key held together with KeyboardKey0; 0 for none</summary>
    [FieldOffset(0x38C)]
    [Source("796D50 compares it next to the key")]
    public int KeyboardModifier0;

    /// <summary>Mouse button of game action 0 in use</summary>
    [FieldOffset(0x390)]
    [Source("796E20 compares the mouse buttons of all 45 actions from here")]
    public int MouseKey0;

    /// <summary>Key held together with MouseKey0; 0 for none</summary>
    [FieldOffset(0x394)]
    [Source("796E20 compares it next to the mouse button")]
    public int MouseModifier0;

    /// <summary>Mouse camera speed, 0 to 10</summary>
    [FieldOffset(0x710)]
    [Source("11E3640 multiplies the mouse movement by it; 7BC600 rounds it to 0 to 10 for the save")]
    public float MouseSensitivity;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x714)]
    public byte Unk_714;

    /// <summary>False inverts the horizontal mouse camera</summary>
    [FieldOffset(0x715)]
    [Source("965BD0 multiplies by -1 while it is clear; 7BC600 saves the opposite")]
    public bool IsMouseXNormal;

    /// <summary>False inverts the vertical mouse camera</summary>
    [FieldOffset(0x716)]
    [Source("965C80 multiplies by -1 while it is clear; 7BC600 saves the opposite")]
    public bool IsMouseYNormal;

    /// <summary>True to show keys and mouse buttons in button guides, false for pad buttons</summary>
    [FieldOffset(0x717)]
    [Source("C5CA10 picks the picture of the key while it is set and that of the pad button otherwise; C7AC60 does so in texts")]
    public bool IsShowingKeyboardIcons;
}
