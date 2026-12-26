using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>hkbCharacterControllerDriver. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("hkbCharacterControllerDriver", Vtable = 0x2C49A60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA4)]
public unsafe struct hkbCharacterControllerDriver
{
    [FieldOffset(0x0)]
    public hkReferencedObject Base;

    /// <summary>Controller that moves the character through the physics world</summary>
    [FieldOffset(0x18)]
    [Source("13BA460 asks it for the result of each step")]
    public nint Controller;

    /// <summary>Height difference between the animated character and its controller, limited by the controller setup</summary>
    [FieldOffset(0x40)]
    [Source("13BA460 adds the vertical value of the character's foot IK driver (13AA7B0) to it and limits it to plus or minus maxVerticalSeparation of hkbCharacterControllerModifierControlData (name from Havok's own member table)")]
    public float VerticalSeparation;

    /// <summary>Whether the character stands on something</summary>
    [FieldOffset(0x44)]
    [Source("13BA460 stores the answer of the controller's support test (19CD190); 13BA6A0 returns it; 1 when the controller is taken away (13BA6D0)")]
    public bool IsOnGround;

    /// <summary>Position of the controller after the last step</summary>
    [FieldOffset(0x70)]
    [Source("13BA460 fills it with the controller's position (19CD130 returns the proxy's Position); 13BA660 returns it")]
    public Vector4 Position;

    /// <summary>Velocity of the controller after the last step</summary>
    [FieldOffset(0x80)]
    [Source("13BA460 fills it with the controller's velocity (19CD170 returns the proxy's Velocity); 13BA680 returns it")]
    public Vector4 Velocity;

    /// <summary>Whether the driver moves the character</summary>
    [FieldOffset(0x90)]
    [Source("13BA230 does nothing while it is 0")]
    public bool IsEnabled;

    /// <summary>Not named yet. Seen: returned by 13BA790 virtual hkbCharacterControllerDriver[88]; set to argument rdx; tested for 0.</summary>
    [FieldOffset(0x98)]
    public ulong Unk_98;

    /// <summary>Index of the character controller setup in use</summary>
    [FieldOffset(0xA0)]
    [Source("13BA230 compares it with the setup it is given")]
    public int ControllerSetup;
}
