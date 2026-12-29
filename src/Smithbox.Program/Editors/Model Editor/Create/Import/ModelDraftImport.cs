using StudioCore.Application;
using StudioCore.Utilities.Fbx;

namespace StudioCore.Editors.ModelEditor;

/// <summary>Reads a draft's source files into game-space meshes (Model Creation Plan §3.2, §3.3)</summary>
public static class ModelDraftImport
{
    /// <summary>
    /// Imports the source: reads the file when <paramref name="reread"/> or it hasn't been read, then turns it into
    /// meshes with the source's settings. On failure the source keeps its last meshes and gets an error.
    /// </summary>
    public static bool Import(ModelDraftSource source, bool reread)
    {
        try
        {
            if (reread || source.Scene == null)
                source.Scene = FbxScene.Read(FbxDocument.Load(source.Path));

            var result = FbxMeshImport.Import(source.Scene, Path.GetDirectoryName(source.Path), source.Settings());

            source.Result = result;
            source.MeshNames = result.Meshes.Select(m => m.Mesh.Name).ToList();
            source.Error = null;

            // Meshes left out stay left out by name; names no longer in the file are forgotten
            source.ExcludedMeshes.IntersectWith(source.MeshNames);

            Smithbox.Log(typeof(ModelDraftImport), LOC.Get("MODEL_Create_Import_Done", Path.GetFileName(source.Path),
                result.Meshes.Count, result.Triangles, result.Materials.Count, result.Skeleton.Joints.Count));

            return true;
        }
        catch (Exception e)
        {
            source.Error = e.Message;
            Smithbox.LogError(typeof(ModelDraftImport), LOC.Get("MODEL_Create_Import_Failed", source.Path), e);
            return false;
        }
    }

    /// <summary>What the import had to change or leave out, one line each, for the Sources and Import step</summary>
    public static List<string> Notes(FbxMeshImportResult r)
    {
        var notes = new List<string>();
        if (r.DegeneratePolygons > 0) notes.Add(LOC.Get("MODEL_Create_Note_Degenerate", r.DegeneratePolygons));
        if (r.UnsupportedLayers > 0) notes.Add(LOC.Get("MODEL_Create_Note_Unsupported_Layers", r.UnsupportedLayers));
        if (r.SkippedGeometries > 0) notes.Add(LOC.Get("MODEL_Create_Note_Skipped_Geometry", r.SkippedGeometries));
        if (r.WeightsTrimmed > 0) notes.Add(LOC.Get("MODEL_Create_Note_Weights_Trimmed", r.WeightsTrimmed));
        if (r.UnweightedVertices > 0) notes.Add(LOC.Get("MODEL_Create_Note_Unweighted", r.UnweightedVertices));
        if (r.GeneratedNormals > 0) notes.Add(LOC.Get("MODEL_Create_Note_Generated_Normals", r.GeneratedNormals));
        if (r.OriginIgnored) notes.Add(LOC.Get("MODEL_Create_Note_Origin_Ignored"));
        return notes;
    }
}
