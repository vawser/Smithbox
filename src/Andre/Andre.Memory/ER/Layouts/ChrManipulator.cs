using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::ChrManipulator. Decides how a character moves and turns, for example from the pad, the AI or another player's game</summary>
[GameClass("CS::ChrManipulator", Vtable = 0x2A2E8F8, Size = 0xC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct ChrManipulator
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Wanted movement, 1 at full tilt of the stick.</summary>
    [FieldOffset(0x10)]
    [Source("3CDC30 sets it, for the pad turned into the character's own directions (3CDC40); its length decides about dashing (3D00A0)")]
    public Vector4 MoveInput;

    /// <summary>How far the character should turn (radians).</summary>
    [FieldOffset(0x20)]
    [Source("3CDC20 sets it; 3DD4E0 adds it to the character's rotation to get the wanted one")]
    public Vector4 TurnAmount;

    /// <summary>Position of the target that the AI turns to.</summary>
    [FieldOffset(0x40)]
    [Source("3D0260 stores the position of the AI's TurnTarget (2BED60) through 3CDC10")]
    public Vector4 TurnTargetPosition;

    /// <summary>TurnTargetPosition can be used.</summary>
    [FieldOffset(0x50)]
    [Source("2BED60 sets it when the AI has a TurnTarget, 3CDC10 stores it")]
    public bool HasTurnTargetPosition;

    /// <summary>Rotation the character looks or aims along, for the player that of the camera (radians).</summary>
    [FieldOffset(0x60)]
    [Source("inferred: 3DC390 takes the pad's MoveBaseYaw from its second angle; 3D9520 aims along it")]
    public Vector4 ViewRotation;

    /// <summary>Second copy of the wanted movement.</summary>
    [FieldOffset(0x70)]
    [Source("3CDC30 and 3CDC40 set it with MoveInput; 3DDC30 takes its length to see whether the player does anything")]
    public Vector4 StickMoveInput;

    /// <summary>Distance to move in this update for characters that follow received or recorded positions.</summary>
    [FieldOffset(0x80)]
    [Source("3D4420 and 3DFED0 store the way to move and make MoveInput from it, half when slower than 2.5 m/s")]
    public Vector4 MoveStep;

    /// <summary>Scale of the movement in the animations for each direction, 1 normally.</summary>
    [FieldOffset(0x90)]
    [Source("3D1BE0 and 3DE610 multiply the movement of the animation by it and by MovementScale")]
    public Vector4 AnimMoveScale;

    /// <summary>Speed above which a character of another player's game is moved at once (metres per second).</summary>
    [FieldOffset(0xA0)]
    [Source("3D2F00 fills it from the parameters of the character; 3D4730 sets SnapToPosition when more speed would be needed")]
    public float SnapSpeed;

    [FieldOffset(0xA8)]
    [Source("3C81E0 stores the character")]
    public ChrIns* Owner;
}
