using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSPopupMenu. Its size isn't known: the struct ends at the last field found. Opens the menus that the game world asks for: talk lists, message boxes, shops, the world map and tutorials</summary>
[GameClass("CS::CSPopupMenu")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2EC)]
public unsafe struct CSPopupMenu
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 0 of CS::CSPopupMenu.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>The menu manager</summary>
    [FieldOffset(0x8)]
    [Source("ctor argument, used as the menu manager throughout")]
    public CSMenuMan* MenuMan;

    /// <summary>Menu job of the open popup window; null when none is open</summary>
    [FieldOffset(0x68)]
    [Source("DC0C20 answers a popup is open when this or the job at 78 isn't null; D82B10 clears it when that job ends")]
    public nint CurrentMenuJob;

    /// <summary>Not named yet. Seen: compared with argument rdx.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>Not named yet. Seen: compared with 0; compared with argument rcx; compared with argument rdx.</summary>
    [FieldOffset(0x78)]
    public ulong Unk_78;

    /// <summary>Not named yet. Seen: compared with argument r8; compared with argument rdx.</summary>
    [FieldOffset(0x80)]
    public ulong Unk_80;

    /// <summary>Not named yet. Seen: compared with 0; address passed as rcx to D5B3A0; address passed as rcx to D5B2A0.</summary>
    [FieldOffset(0xE0)]
    public ulong Unk_E0;

    /// <summary>True when the open popup menu has been told to close</summary>
    [FieldOffset(0x140)]
    [Source("event script functions EventMenuBrake and EventMenuBrakeOtherNetError set it (AF6400, AF6460)")]
    public bool IsCloseRequested;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 20; tested for 0.</summary>
    [FieldOffset(0x180)]
    public ulong Unk_180;

    /// <summary>Not named yet. Seen: points to an object: reads its +8 (UInt64); points to an object: reads its +10 (UInt64); address passed as rdx to DC4C60.</summary>
    [FieldOffset(0x188)]
    public ulong Unk_188;

    /// <summary>Entry chosen in the talk list; -1 while nothing is chosen</summary>
    [FieldOffset(0x190)]
    [Source("ESD GetTalkListEntryResult returns it; -1 when a list starts")]
    public int TalkListResult;

    /// <summary>Id of the talk menu that is open; -1 for none</summary>
    [FieldOffset(0x198)]
    [Source("taken from the talk script by ESD commands 1 and 112; compared with CSMenuManImp.TalkMenuSelectionId")]
    public int TalkMenuId;

    /// <summary>Button chosen in the generic dialog opened by a talk script; -1 while nothing is chosen</summary>
    [FieldOffset(0x1B4)]
    [Source("D224A0 sets -1 when a dialog is made, D219F0 returns it for the ESD function")]
    public int GenericDialogResult;

    /// <summary>Number chosen in the number selection dialog; -1 when none</summary>
    [FieldOffset(0x1B8)]
    [Source("ESD GetValueFromNumberSelectDialog returns it (D219C0); the clear command sets -1")]
    public int NumberSelectResult;

    /// <summary>Number of announcements waiting to be shown, 99 at most</summary>
    [FieldOffset(0x1E8)]
    [Source("D834E0 adds a message only while fewer than 99 wait")]
    public ulong AnnounceCount;

    /// <summary>TutorialParam row of the tutorial that is shown next, -1 for none</summary>
    [FieldOffset(0x1F0)]
    [Source("D83A20 keeps the tutorial here until it can be shown; D82AA0 sets -1")]
    public int PendingTutorialId;

    /// <summary>Kind of window of the tutorial that is shown next</summary>
    [FieldOffset(0x200)]
    [Source("15CF7A0 reads TutorialParam.MenuResourceType")]
    public byte PendingTutorialKind;

    /// <summary>Data of the tutorial messages</summary>
    [FieldOffset(0x238)]
    [Source("constructor D81330 makes it, D82AA0 closes the tutorial through it")]
    public CSTutorialViewModel* Tutorial;

    /// <summary>Not named yet. Seen: compared with Dh; set to argument rcx; set to FFh.</summary>
    [FieldOffset(0x270)]
    public byte Unk_270;

    /// <summary>Not named yet. Seen: compared with 0; address passed as rcx to D5B3A0.</summary>
    [FieldOffset(0x278)]
    public ulong Unk_278;

    /// <summary>Seconds the talk command list waits in its menu job</summary>
    [FieldOffset(0x2E8)]
    [Source("passed to MenuJob::WaitSec while the talk command list is set up (D8FEE0); 0.22 by default")]
    public float CommandListWaitTime;
}
