using Andre.Formats;
using StudioCore.Editors.TextureViewer;
using StudioCore.Renderer;
using System.Threading;

namespace StudioCore.Editors.Common;

/// <summary>
/// Usages of an icon sheet: the param rows whose icon field shows one of the sheet's layout cells, read as the Param
/// Editor's icon preview and the Texture Viewer's Used By (<see cref="IconUsage"/>) read them: each Icon Configuration
/// group reads a cell name as (prefix, id), and a row counts when the group's icon index holds the cell for that key
/// (or one it hides) and the row's field is the id. Only for the texture selected in the Texture Viewer, whose layout
/// the viewer has resolved (the cells come from it); other textures have no source here. Materials are not searched:
/// the material data read elsewhere (MaterialUsage) lists models, not texture paths.
/// Runs on the main thread, as params are edited there: one pass over each icon field's rows.
/// </summary>
public sealed class TextureUsageSource : IRefUsageSource
{
    public string Name => LOC.Get("REF_DAT_Source_Icons");

    public bool Handles(ProjectEntry project, RefTarget t)
    {
        if (t.Kind != RefKind.Texture || project.Handler.ParamData?.PrimaryBank?.Params == null)
            return false;

        return Atlas(project, t) != null;
    }

    /// <summary>
    /// The layout atlas of the texture, when it is the one selected in the Texture Viewer's active view and a layout
    /// describes it; else null
    /// </summary>
    private static TextureAtlas Atlas(ProjectEntry project, RefTarget t)
    {
        var view = project.Handler.TextureViewer?.ViewHandler?.ActiveView;
        var sel = view?.Selection;
        if (sel?.SelectedTexture == null || sel.SelectedFileEntry == null || view.LayoutEditor == null)
            return null;

        if (!string.Equals(sel.SelectedFileEntry.Filename, t.Sub, StringComparison.OrdinalIgnoreCase)
            || !string.Equals(sel.SelectedTexture.Name, t.Extra, StringComparison.OrdinalIgnoreCase))
            return null;

        view.LayoutEditor.Resolve();
        return view.LayoutEditor.Atlas;
    }

    public Action<CancellationToken, Action<RefUsage>> Prepare(ProjectEntry project, RefTarget t, Action<RefUsage> report)
    {
        var atlas = Atlas(project, t);
        var data = project.Handler.ParamData;
        var groups = data?.IconConfigurations?.Groups;
        var index = Smithbox.TextureManager?.IconManager?.GetCurrentIndex(project);
        if (atlas == null || groups == null || index == null)
            return null;

        var cells = atlas.SubTextures.Where(c => !string.IsNullOrEmpty(c?.Name)).ToList();
        if (cells.Count == 0)
            return null;

        // The param fields with an icon configuration, by group
        var fields = new List<(string Param, Param P, Param.Column Column, string Group)>();
        foreach (var (name, param) in data.PrimaryBank.Params)
        {
            if (param?.AppliedParamdef == null)
                continue;

            var meta = data.GetParamMeta(param.AppliedParamdef);
            foreach (var column in param.Columns)
            {
                var group = data.GetParamFieldMeta(meta, column.Def)?.IconConfig?.TargetConfiguration;
                if (!string.IsNullOrEmpty(group))
                    fields.Add((name, param, column, group));
            }
        }

        var seen = new HashSet<(string, int, string)>();

        foreach (var group in groups)
        {
            var groupFields = fields.Where(f => f.Group == group.Name).ToList();
            if (groupFields.Count == 0)
                continue;

            // The ids this group sees in the sheet's cells, with the prefix and cell of each
            var wanted = new Dictionary<int, List<(string Prefix, SubTexture Cell)>>();
            foreach (var cell in cells)
            {
                foreach (var (prefix, id) in IconIndex.ReadCellName(group, cell.Name))
                {
                    var entry = index.Lookup(group, prefix, id);
                    if (entry == null || (entry.SubTexture != cell && !entry.Shadowed.Any(s => s.SubTexture == cell)))
                        continue;

                    if (!wanted.TryGetValue(id, out var list))
                        wanted[id] = list = new();
                    list.Add((prefix, cell));
                }
            }

            if (wanted.Count == 0)
                continue;

            foreach (var field in groupFields)
            {
                foreach (var row in field.P.Rows)
                {
                    if (!TryInt(field.Column.GetValue(row), out var value) || !wanted.TryGetValue(value, out var matches))
                        continue;

                    var prefixes = IconIndex.GetPrefixes(group, row);
                    foreach (var (prefix, cell) in matches)
                    {
                        if (!prefixes.Contains(prefix) || !seen.Add((field.Param, row.ID, field.Column.Def.InternalName)))
                            continue;

                        var shown = index.Find(group, prefixes, value);
                        var hidden = shown != null && shown.SubTexture != cell;

                        var paramName = field.Param;
                        var rowId = row.ID;
                        var location = string.IsNullOrWhiteSpace(row.Name)
                            ? LOC.Get("REF_Usage_Param_Row", paramName, rowId)
                            : LOC.Get("REF_Usage_Param_Row_Named", paramName, rowId, row.Name);
                        var detail = hidden
                            ? LOC.Get("REF_DAT_Usage_Icon_Hidden", field.Column.Def.InternalName, cell.Name)
                            : LOC.Get("REF_DAT_Usage_Icon", field.Column.Def.InternalName, cell.Name);

                        report(new RefUsage(Name, location, detail,
                            () => RefNav.Send("param", "select", "-1", paramName, RefNav.N(rowId))));
                    }
                }
            }
        }

        return null;
    }

    private static bool TryInt(object value, out int result)
    {
        result = 0;
        try
        {
            if (value == null)
                return false;
            var n = Convert.ToInt64(value, System.Globalization.CultureInfo.InvariantCulture);
            if (n < int.MinValue || n > int.MaxValue)
                return false;
            result = (int)n;
            return true;
        }
        catch
        {
            return false;
        }
    }
}
