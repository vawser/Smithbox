using SoulsFormats;
using StudioCore.Editors.MapEditor;
using System;
using System.Collections.Generic;
using System.Linq;

namespace StudioCore.Editors.ModelEditor;

// This file depends on SoulsFormats and AssetVariantFork only, so Claude/Tools/ModelDraftBuildCheck compiles it.

/// <summary>The built FLVER put into a copied asset binder (Model Creation Plan §3.9)</summary>
public static class ModelDraftBinder
{
    /// <summary>
    /// The binder (already renamed to <paramref name="targetName" />) with its model FLVER replaced by
    /// <paramref name="flver" />. Other FLVERs and the grass file hold the template's shape and are taken out; their
    /// names go to <paramref name="dropped" />. The binder keeps its DCX. Null when the binder holds no FLVER.
    /// </summary>
    public static byte[] ReplaceModel(Memory<byte> geombnd, string sourceName, string targetName, FLVER2 flver, List<string> dropped)
    {
        // Read from the compressed bytes, so the binder writes back with the same DCX
        var bnd = BND4.Read(geombnd);
        var mainName = $"{targetName}.flver";
        var main = bnd.Files.FirstOrDefault(f => LeafName(f.Name).Equals(mainName, StringComparison.OrdinalIgnoreCase))
                   ?? bnd.Files.FirstOrDefault(f => f.Name.EndsWith(".flver", StringComparison.OrdinalIgnoreCase));

        if (main == null)
            return null;

        // The root node takes the new name where it had the template's
        foreach (var node in flver.Nodes)
            node.Name = AssetVariantFork.ReplaceKeepingCase(node.Name, sourceName, targetName);

        main.Bytes = flver.Write();

        foreach (var file in bnd.Files.Where(f => f != main && (f.Name.EndsWith(".flver", StringComparison.OrdinalIgnoreCase)
                                                                 || f.Name.EndsWith(".grass", StringComparison.OrdinalIgnoreCase))).ToList())
        {
            bnd.Files.Remove(file);
            dropped.Add(LeafName(file.Name));
        }

        return bnd.Write();
    }

    private static string LeafName(string path)
    {
        var slash = Math.Max(path.LastIndexOf('\\'), path.LastIndexOf('/'));
        return slash >= 0 ? path[(slash + 1)..] : path;
    }
}
