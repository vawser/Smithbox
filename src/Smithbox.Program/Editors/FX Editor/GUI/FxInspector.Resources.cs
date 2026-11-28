using Hexa.NET.ImGui;
using StudioCore.Editors.Common;
using StudioCore.Utilities;
using System.Numerics;

namespace StudioCore.Editors.FxEditor;

/// <summary>
/// Texture, model and animation fields, every game (FX.md §2.2): Browse lists every sfx texture, model or anibnd the
/// binders hold (or an import waiting to be saved) and sets the field to the one picked; Import turns a file into one
/// (a TPF, DDS or image for a texture, a FLVER for a model, an anibnd) under a free id or over an existing one, staged
/// in the bank until the next save writes it into the effect's resource binders, and sets the field to it.
/// </summary>
public partial class FxInspector
{
    // Browse popup
    private string BrowseFilter = "";
    private (string Resource, string Type, int Version, int ResourceVersion, string Filter, FxEntry Entry) BrowseBuiltFor;
    private List<(string Name, int Id, int Binders, bool Own, bool Pending)> BrowseRows = new();

    // Import dialog, drawn at the inspector's level so it outlives the field that opened it
    private bool ImportToOpen;
    private string ImportResource;
    private string ImportType;
    private string ImportPath;
    private int ImportId;
    private int ImportCurrent;
    private string ImportError;
    private FxEntry ImportEntry;
    private Action<int> ImportCommit;
    private string ImportFieldId;

    private const string ImportPopup = "fxResourceImport";

    private void DisplayResourceButtons(string id, string resource, string textureType, int current, Action<int> commit)
    {
        if (resource is not ("texture" or "model" or "anibnd"))
            return;

        var entry = Editor.Selection.Entry;
        string browse = $"{id}_browse";

        ImGui.BeginDisabled(!Data.Bank.IsIndexed);
        if (ImGui.Button($"{LOC.Get("FX_Inspector_Resource_Browse")}{id}_browseButton"))
        {
            BrowseFilter = "";
            ImGui.OpenPopup(browse);
        }
        GUI.Tooltip(LOC.Get($"FX_Inspector_Resource_Browse_{KindKey(resource)}_TT"));
        ImGui.EndDisabled();

        bool canImport = Data.Bank.IsIndexed && entry is { IsLoaded: true } && entry.Binders.Count > 0;
        ImGui.SameLine();
        ImGui.BeginDisabled(!canImport);
        if (ImGui.Button($"{LOC.Get("FX_Inspector_Resource_Import")}{id}_importButton"))
            RequestResourceImport(id, resource, textureType, current, commit, entry);
        ImGui.EndDisabled();
        GUI.Tooltip(LOC.Get($"FX_Inspector_Resource_Import_{KindKey(resource)}_TT"));

        // A model plays the anibnd with its own id (s04002.anibnd beside s04002.flver); where no field names one (BB),
        // this is the way to add it. Offered where the game's binders hold anibnds at all.
        if (resource == "model" && Data.Bank.Animations.Count > 0)
        {
            ImGui.SameLine();
            ImGui.BeginDisabled(!canImport || current <= 0);
            if (ImGui.Button($"{LOC.Get("FX_Inspector_Resource_Import_Model_Animation")}{id}_animationButton"))
                RequestResourceImport(null, "anibnd", null, current, null, entry);
            ImGui.EndDisabled();
            GUI.Tooltip(LOC.Get("FX_Inspector_Resource_Import_Model_Animation_TT"));
        }

        DisplayBrowsePopup(id, browse, resource, textureType, current, commit, entry);
    }

    /// <summary>The localization key part for a resource kind: Texture, Model or Animation.</summary>
    private static string KindKey(string resource) => resource switch
    {
        "model" => "Model",
        "anibnd" => "Animation",
        _ => "Texture",
    };

    // ---------------------------------------------------------------- browse

    private void DisplayBrowsePopup(string fieldId, string popupId, string resource, string textureType, int current, Action<int> commit, FxEntry entry)
    {
        ImGui.SetNextWindowSize(new Vector2(420, 460) * DPI.UIScale(), ImGuiCond.Appearing);
        if (!ImGui.BeginPopup(popupId))
            return;

        ImGui.SetNextItemWidth(-1);
        if (ImGui.IsWindowAppearing())
            ImGui.SetKeyboardFocusHere();
        ImGui.InputTextWithHint("##fxResourceBrowseFilter", LOC.Get("FX_Inspector_Resource_Browse_Filter"), ref BrowseFilter, 64);

        BuildBrowseRows(resource, textureType, entry);
        ImGui.TextDisabled(LOC.Get("FX_Inspector_Resource_Browse_Count", BrowseRows.Count));

        ImGui.BeginChild("##fxResourceBrowseList", new Vector2(0, 0), ImGuiChildFlags.Borders);
        var clipper = new ImGuiListClipper();
        clipper.Begin(BrowseRows.Count);
        while (clipper.Step())
        {
            for (int i = clipper.DisplayStart; i < clipper.DisplayEnd; i++)
            {
                var row = BrowseRows[i];
                var label = row.Pending ? LOC.Get("FX_Inspector_Resource_Browse_Row_Pending", row.Name)
                    : LOC.Get("FX_Inspector_Resource_Browse_Row", row.Name, row.Binders);
                if (ImGui.Selectable($"{label}##fxBrowse{row.Name}", row.Id == current))
                {
                    Pending.Remove(fieldId);
                    commit(row.Id);
                    ImGui.CloseCurrentPopup();
                }
                if (row.Own)
                {
                    ImGui.SameLine();
                    ImGui.TextDisabled(LOC.Get("FX_Inspector_Resource_Browse_Own"));
                }
            }
        }
        clipper.End();
        ImGui.EndChild();

        ImGui.EndPopup();
    }

    private void BuildBrowseRows(string resource, string textureType, FxEntry entry)
    {
        var bank = Data.Bank;
        var key = (resource, textureType, bank.Version, bank.ResourceVersion, BrowseFilter, entry);
        if (key.Equals(BrowseBuiltFor))
            return;
        BrowseBuiltFor = key;

        // The binders this effect's resources are read from
        var own = entry?.Binders.Select(b => bank.ResourceBinderFor(b.Binder).Path).ToHashSet(StringComparer.OrdinalIgnoreCase)
            ?? new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        var index = bank.IndexFor(resource);
        // Typed names (s88610_a): the slot loads its own type, so only those are offered; the other games name by id
        string suffix = resource == "texture" && bank.TypedTextureNames && !string.IsNullOrEmpty(textureType) ? $"_{textureType}" : null;
        var filter = BrowseFilter.Trim();

        BrowseRows = index
            .Where(kv => suffix == null || kv.Key.EndsWith(suffix, StringComparison.OrdinalIgnoreCase))
            .Where(kv => filter.Length == 0 || kv.Key.Contains(filter, StringComparison.OrdinalIgnoreCase))
            .Select(kv => (Name: kv.Key, Id: FxBank.ResourceIdOf(kv.Key) ?? -1, Binders: kv.Value.Count,
                Own: kv.Value.Any(r => own.Contains(r.Binder.Path)), Pending: bank.PendingResource(resource, kv.Key) != null))
            .Where(r => r.Id > 0)
            .OrderBy(r => r.Id)
            .ToList();
    }

    // ---------------------------------------------------------------- import

    private void RequestResourceImport(string fieldId, string resource, string textureType, int current, Action<int> commit, FxEntry entry)
    {
        var title = LOC.Get($"FX_Inspector_Resource_Import_{KindKey(resource)}");
        if (!PlatformUtils.Instance.OpenFileDialog(title, FxResourceImport.FiltersFor(resource), out var path) || string.IsNullOrEmpty(path))
            return;

        ImportFieldId = fieldId;
        ImportResource = resource;
        ImportType = textureType;
        ImportPath = path;
        ImportCurrent = current;
        ImportCommit = commit;
        ImportEntry = entry;
        ImportError = null;

        // The id in the file's name when it's one (s88300_a.tpf), else a free one
        var fromName = FxBank.ResourceIdOf(Path.GetFileNameWithoutExtension(path.EndsWith(".dcx", StringComparison.OrdinalIgnoreCase) ? path[..^4] : path));
        ImportId = fromName is > 0 ? fromName.Value : Data.Bank.FreeResourceId();
        // A model's own animation: the model's id, and no field to set
        if (commit == null && current > 0)
            ImportId = current;
        ImportToOpen = true;
    }

    private void DisplayResourceImportModal()
    {
        var title = $"{LOC.Get($"FX_Inspector_Resource_Import_{KindKey(ImportResource)}")}###{ImportPopup}";
        if (ImportToOpen)
        {
            ImGui.OpenPopup(title);
            ImportToOpen = false;
        }
        if (!ImGui.BeginPopupModal(title, ImGuiWindowFlags.AlwaysAutoResize))
            return;

        var bank = Data.Bank;
        GUI.WrappedText(LOC.Get("FX_Inspector_Resource_Import_File", Path.GetFileName(ImportPath ?? "")));

        ImGui.Text(LOC.Get("FX_Inspector_Resource_Import_Id"));
        ImGui.SetNextItemWidth(200 * DPI.UIScale());
        ImGui.InputInt("##fxResourceImportId", ref ImportId);
        ImGui.SameLine();
        if (ImGui.Button($"{LOC.Get("FX_Inspector_Resource_Import_Free")}##fxResourceImportFree"))
            ImportId = bank.FreeResourceId();
        GUI.Tooltip(LOC.Get("FX_Inspector_Resource_Import_Free_TT"));
        if (ImportCurrent > 0)
        {
            ImGui.SameLine();
            if (ImGui.Button($"{LOC.Get("FX_Inspector_Resource_Import_Current", ImportCurrent)}##fxResourceImportCurrent"))
                ImportId = ImportCurrent;
            GUI.Tooltip(LOC.Get("FX_Inspector_Resource_Import_Current_TT"));
        }

        bool ok = ImportId > 0 && ImportEntry != null;
        if (ok)
        {
            var stem = bank.ResourceStem(ImportResource, ImportId, ImportType);
            var fileName = stem + bank.ResourceExtension(ImportResource);
            var index = bank.IndexFor(ImportResource);
            var binders = bank.ResourceBindersFor(ImportEntry);

            ImGui.TextDisabled(fileName);
            if (index.TryGetValue(stem, out var existing) && existing.Count > 0 && bank.PendingResource(ImportResource, stem) == null)
            {
                // Over an existing file: every effect using that id in those binders shows the new one
                ImGui.TextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("FX_Inspector_Resource_Import_Replaces", fileName, existing.Count));
            }

            ImGui.Text(LOC.Get("FX_Inspector_Resource_Import_Binders"));
            ImGui.Indent();
            foreach (var b in binders)
                ImGui.TextDisabled(b.Filename);
            ImGui.Unindent();

            if (ImportResource == "model")
                GUI.WrappedText(LOC.Get("FX_Inspector_Resource_Import_Model_Textures"));
            else if (ImportResource == "anibnd")
                GUI.WrappedText(LOC.Get("FX_Inspector_Resource_Import_Animation_Note"));
        }
        else
            ImGui.TextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("FX_Inspector_Resource_Import_Id_Invalid"));

        if (ImportError != null)
            ImGui.TextColored(UI.Current.ImGui_Warning_Text_Color, ImportError);

        ImGui.BeginDisabled(!ok);
        if (ImGui.Button($"{LOC.Get("FX_Inspector_Resource_Import_Apply")}##fxResourceImportApply"))
        {
            if (ApplyResourceImport())
                ImGui.CloseCurrentPopup();
        }
        ImGui.EndDisabled();
        ImGui.SameLine();
        if (ImGui.Button($"{LOC.Get("FX_EffectTree_Cancel")}##fxResourceImportCancel"))
            ImGui.CloseCurrentPopup();

        ImGui.EndPopup();
    }

    /// <summary>Builds the file, stages it and sets the field to its id. False (with the reason shown) when the file can't be used.</summary>
    private bool ApplyResourceImport()
    {
        var bank = Data.Bank;
        var stem = bank.ResourceStem(ImportResource, ImportId, ImportType);
        // Built like the game's own file of the kind in the first binder it goes to (they share one layout per game)
        var binders = bank.ResourceBindersFor(ImportEntry);
        var sample = binders.Count > 0 ? bank.ResourceSample(ImportResource, binders[0].Path) : null;
        var bytes = FxResourceImport.Build(ImportResource, ImportPath, stem, sample, Data.Project.Descriptor.ProjectType, out var error);
        if (bytes == null)
        {
            ImportError = LOC.Get("FX_Inspector_Resource_Import_Failed", error);
            return false;
        }

        var pending = bank.StageResource(ImportResource, ImportId, ImportType, bytes, ImportEntry);
        Smithbox.Log(this, LOC.Get("FX_Inspector_Resource_Import_Staged", Path.GetFileName(ImportPath), pending.FileName, pending.Binders.Count));

        if (ImportFieldId != null)
            Pending.Remove(ImportFieldId);
        if (ImportId != ImportCurrent)
            ImportCommit?.Invoke(ImportId);
        return true;
    }
}
