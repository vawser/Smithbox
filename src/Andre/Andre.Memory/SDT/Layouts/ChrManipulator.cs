using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::ChrManipulator. Decides how a character moves and turns, for example from the pad, the AI or another player's game</summary>
[GameClass("NS_SPRJ::ChrManipulator", Vtable = 0x29D2AE0, Size = 0x340)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x340)]
public unsafe struct ChrManipulator
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Wanted movement, 1 at full tilt of the stick.</summary>
    [FieldOffset(0x10)]
    [Source("debug menu 7E0700 MoveDir; HKS env 3007 (IsWallDirectionInput) and act 3900 read it")]
    public Vector4 MoveInput;

    /// <summary>How far the character should turn (radians).</summary>
    [FieldOffset(0x20)]
    [Source("debug menu 7E0700 adds it to the rotation as the delta of LookAngle")]
    public Vector4 TurnAmount;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x6C)]
    public uint Unk_6C;

    /// <summary>Rotation the character looks or aims along, for the player that of the camera (radians).</summary>
    [FieldOffset(0x90)]
    [Source("the camera code (7321E0, 734790) stores them for the player; virtual C0 (7E3950) makes the aim direction from them")]
    public Vector4 CameraAngles;

    /// <summary>Second copy of the wanted movement.</summary>
    [FieldOffset(0xC0)]
    [Source("7E6B47 and 7EB19B store the same as in MoveInput; behaviour code takes its length to see how far the stick is tilted")]
    public Vector4 StickMoveInput;

    /// <summary>Camera stick input, for the player only.</summary>
    [FieldOffset(0xD0)]
    [Source("7F0F50 stores the two values of the camera stick; the camera 73C260 turns with it")]
    public Vector4 CameraTurnInput;

    /// <summary>Distance to move in this update.</summary>
    [FieldOffset(0xE0)]
    [Source("virtual 148 stores it; NetAIManipulator's own version (7EB0B0) makes MoveInput from it")]
    public Vector4 MoveStep;

    /// <summary>Actions asked for in this update, one for each kind of input.</summary>
    [FieldOffset(0xF4)]
    [Source("7EF120 fills them from the pad; 7E33C0 copies them to LatchedInputStates")]
    public fixed byte InputStates[81];

    /// <summary>Copy of the inputs for the character's actions.</summary>
    [FieldOffset(0x145)]
    [Source("7E33C0 copies InputStates here and sets HasLatchedInput")]
    public fixed byte LatchedInputStates[81];

    /// <summary>Bit 0: HasLatchedInput. At least one input was active since the inputs were cleared (7E33C0 sets it when an input is active; 7E3510 and 7E3D10 clear it with the inputs)</summary>
    [FieldOffset(0x2DC)]
    public byte Flags_2DC;
    public readonly bool HasLatchedInput => (Flags_2DC >> 0 & 1) != 0;

    /// <summary>Scale of the movement.</summary>
    [FieldOffset(0x2FC)]
    [Source("7F0A70 and 7E67A0 work it out; 7F3BB0 and EnemyCtrl 7E9700 scale the movement with it")]
    public float MoveSpeedRate;

    [FieldOffset(0x300)]
    [Source("virtual 10 (7E3DD0) stores it; 7E3EA0 asserts it as m_pChrIns")]
    public ChrIns* Owner;

    /// <summary>Direction the movement stick was just flicked in, seen from the character: x to the side, y to the front.</summary>
    [FieldOffset(0x310)]
    [Source("7F01F0 stores the stick direction when the stick leaves the middle within 0.06 seconds, else zero; HKS env 297 IsInputDirectionMatch reads it")]
    public Vector4 FlickDirection;

    /// <summary>The character is asked to switch its stance. Only the debug menu was seen to set it.</summary>
    [FieldOffset(0x330)]
    [Source("debug menu 7EE0B0, request to switch the stance; A37560 then flips ChrIns.IsStanceSwitched; 7E3510 clears it")]
    public bool IsStanceSwitchRequested;
}
