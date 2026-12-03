using SoulsFormats;

namespace StudioCore.Editors.FxEditor;

/// <summary>What the FX Editor has selected: an effect, an item in its tree, and a property of the action.</summary>
public class FxSelection
{
    public FxEditorView Editor;

    /// <summary>The selected effect, loaded.</summary>
    public FxEntry Entry;

    /// <summary>The selected tree item: an FxrState, FxrNode, FxrConfig or FxrAction.</summary>
    public object Item;

    /// <summary>The selected action's property shown in the Curve Editor, by schema name; null for none.</summary>
    public string Property;

    /// <summary>Set when a selection is made from outside the list, so the list scrolls to it.</summary>
    public bool FocusEntry;

    public FxSelection(FxEditorView editor)
    {
        Editor = editor;
    }

    public FxrAction Action => Item as FxrAction;

    /// <summary>
    /// The selected item through the format-neutral model (Model/): an IFxNode, IFxConfig, IFxAction or IFxState
    /// adapter, or null. <see cref="Item"/> stays the file's own object, so reference checks and format-specific
    /// operations keep working.
    /// </summary>
    public object ModelItem => Editor.Data.Adapt(Entry, Item);

    /// <summary>The selected action through the model, or null.</summary>
    public Model.IFxAction ModelAction => ModelItem as Model.IFxAction;

    /// <summary>
    /// The effect picked while it is still being read on a pool thread (<see cref="FxBank.LoadInBackground"/>), or
    /// null. It becomes <see cref="Entry"/> once read (<see cref="UpdatePending"/>); picking another replaces it.
    /// </summary>
    public FxEntry PendingEntry { get; private set; }

    private bool _pendingFocus;
    private Action _pendingSelected;

    /// <param name="focus">Scroll the list to it once it is selected (a jump)</param>
    /// <param name="onSelected">Run once it is selected: at once if it is loaded, else once it has been read</param>
    public void SelectEntry(FxEntry entry, bool focus = false, Action onSelected = null)
    {
        // Clicking an id's row again keeps the version picked in the Effect Tree
        if (entry == Entry || entry != null && Entry?.Primary == entry)
        {
            Editor.Data.Bank.ForgetRead(PendingEntry);
            PendingEntry = null;

            if (entry == Entry)
            {
                FocusEntry |= focus;
                onSelected?.Invoke();
            }

            return;
        }

        Request(entry, focus, onSelected);
    }

    /// <summary>Switches to another version of the selected id (the Effect Tree's version picker).</summary>
    public void SelectVersion(FxEntry version)
    {
        if (version == null || version == Entry || version.Main != Entry?.Main)
            return;

        Request(version, false, null);
    }

    /// <summary>
    /// Selects the effect once it is loaded. It is read on a pool thread, as a map or model is: reading and parsing a
    /// large effect held the UI thread on every click in the list.
    /// </summary>
    private void Request(FxEntry entry, bool focus, Action onSelected)
    {
        // A value mid-edit belongs to the effect it was typed for: committed before the Inspector stops showing it
        Editor.FlushEdits();

        // An effect picked before this one and still being read is passed over (arrowing through the list)
        if (PendingEntry != null && PendingEntry != entry)
            Editor.Data.Bank.ForgetRead(PendingEntry);

        PendingEntry = null;
        _pendingSelected = null;

        if (entry == null)
        {
            Apply(null, focus, onSelected);
            return;
        }

        switch (Editor.Data.Bank.LoadInBackground(entry))
        {
            case FxLoadState.Loaded:
                Apply(entry, focus, onSelected);
                break;

            case FxLoadState.Loading:
                PendingEntry = entry;
                _pendingFocus = focus;
                _pendingSelected = onSelected;
                break;
        }
    }

    /// <summary>Selects the picked effect once it has been read. Call on the main thread each frame.</summary>
    public void UpdatePending()
    {
        if (PendingEntry is not { } entry)
            return;

        // Deleted, or the bank indexed again, while it was read
        var bank = Editor.Data.Bank;
        if (!bank.Entries.TryGetValue(entry.Id, out var main) || main != entry.Main || bank.Deleted.Contains(entry))
        {
            PendingEntry = null;
            _pendingSelected = null;
            return;
        }

        switch (bank.LoadInBackground(entry))
        {
            case FxLoadState.Loading:
                return;

            case FxLoadState.Loaded:
                var focus = _pendingFocus;
                var onSelected = _pendingSelected;

                // Values typed into the effect shown while this one was read are committed to that one
                Editor.FlushEdits();
                Apply(entry, focus, onSelected);
                break;

            default:
                PendingEntry = null;
                _pendingSelected = null;
                break;
        }
    }

    private void Apply(FxEntry entry, bool focus, Action onSelected)
    {
        PendingEntry = null;
        _pendingSelected = null;

        Entry = entry;
        Item = null;
        Property = null;

        if (focus && entry != null)
            FocusEntry = true;

        onSelected?.Invoke();
    }

    public void SelectItem(object item)
    {
        if (!ReferenceEquals(item, Item))
        {
            Editor.FlushEdits();
            Property = null;
        }
        Item = item;
    }

    public void SelectProperty(string name) => Property = name;

    /// <summary>The entry, or one of its versions (DES), is the selected one.</summary>
    public bool IsSelected(FxEntry entry) => entry == Entry || entry != null && Entry?.Primary == entry;

    public bool IsSelected(object item) => item != null && ReferenceEquals(item, Item);

    /// <summary>After a reload the old objects are gone, so the tree selection is cleared.</summary>
    public void ClearItem()
    {
        Item = null;
        Property = null;
    }
}
