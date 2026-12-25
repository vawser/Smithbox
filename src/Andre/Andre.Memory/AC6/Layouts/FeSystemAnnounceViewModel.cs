using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::FeSystemAnnounceViewModel. Its size isn't known: the struct ends at the last field found. Queue of the system messages shown over the game, the window 01_080_EmergencyNotice</summary>
[GameClass("CS::FeSystemAnnounceViewModel")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct FeSystemAnnounceViewModel
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Number of messages that wait, at most 9</summary>
    [FieldOffset(0x30)]
    [Source("E79DD0 refuses a new message once this would reach 10")]
    public ulong MessageCount;
}
