using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::ChrManipulator. Decides how a character moves and turns, for example from the pad, the AI or another player's game</summary>
[GameClass("CS::ChrManipulator", Vtable = 0x2C092D8, Size = 0xC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct ChrManipulator
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Wanted movement, 1 at full tilt of the stick.</summary>
    [FieldOffset(0x10)]
    [Source("3A36B0 sets it; 3B6FC0 and 3A6B50 decide by its length about dashing")]
    public Vector4 MoveInput;

    /// <summary>How far the character should turn (radians).</summary>
    [FieldOffset(0x20)]
    [Source("3A36A0 sets it; 3B9C30 adds it to the character's rotation to get the wanted one")]
    public Vector4 TurnAmount;

    /// <summary>Position of the target that the AI turns to.</summary>
    [FieldOffset(0x40)]
    [Source("3A6B50 stores the position of the AI's TurnTarget (26E050) through 3A3690")]
    public Vector4 TurnTargetPosition;

    /// <summary>TurnTargetPosition can be used.</summary>
    [FieldOffset(0x50)]
    [Source("26E050 sets it when the AI has a TurnTarget, 3A3690 stores it")]
    public bool HasTurnTargetPosition;

    /// <summary>Rotation the character looks or aims along, for the player that of the camera (radians).</summary>
    [FieldOffset(0x60)]
    [Source("inferred: 3A34C0 starts it at the character's rotation; 3B8980 takes the pad's MoveBaseYaw from its second angle; 3B5D80 aims along it")]
    public Vector4 ViewRotation;

    /// <summary>Second copy of the wanted movement.</summary>
    [FieldOffset(0x70)]
    [Source("3A36B0 sets it with MoveInput; 3BA240 takes its length for UncontrolledTime")]
    public Vector4 StickMoveInput;

    /// <summary>Distance to move in this update for characters that follow received or recorded positions.</summary>
    [FieldOffset(0x80)]
    [Source("3AF700, 3B2930 and 3BE750 store the way to move and make MoveInput from it")]
    public Vector4 MoveStep;

    /// <summary>Scale of the movement in the animations for each direction, 1 normally.</summary>
    [FieldOffset(0x90)]
    [Source("3AB690 and 3BAB80 multiply the movement of the animation by it")]
    public Vector4 AnimMoveScale;

    /// <summary>Speed above which a character of another player's game is moved at once (metres per second).</summary>
    [FieldOffset(0xA0)]
    [Source("3ACCE0 fills it from the parameters of the character; 3AFAC0 sets SnapToPosition when more speed would be needed")]
    public float SnapSpeed;

    [FieldOffset(0xA8)]
    [Source("same use as in ER, function 3A2D30")]
    public ChrIns* Owner;
}
