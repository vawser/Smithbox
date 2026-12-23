using SoulsFormats;
using StudioCore.Application;
using StudioCore.Editors.Common;
using System.Collections.Generic;

namespace StudioCore.Editors.GparamEditor;

public class AddFieldAction : EditorAction
{
    private ProjectEntry Project { get; set; }
    private GPARAM Data { get; set; }
    private GPARAM.Param TargetGroup { get; set; }

    // Built once, so a redo puts back the same objects that later actions on the redo stack refer to
    private List<GPARAM.IField> NewFields { get; set; } = new();

    private List<GPARAM.UnkParamExtra> StoredParamExtras { get; set; } = new();

    public AddFieldAction(ProjectEntry project, GPARAM data, GPARAM.Param group, List<GparamAnnotationFieldEntry> fields)
    {
        Project = project;
        Data = data;
        TargetGroup = group;

        foreach (var entry in fields)
        {
            NewFields.Add(GparamConstructUtils.AddNewField(entry));
        }
    }

    public override ActionEvent Execute()
    {
        if (NewFields.Count == 0)
            return ActionEvent.NoEvent;

        StoredParamExtras = GparamUtils.SnapshotParamExtras(Data);
        var unlisted = GparamUtils.UnlistedValues(Data);

        TargetGroup.Fields.AddRange(NewFields);

        // Each new field brings a value with ID 0, which the group may not have listed yet
        GparamUtils.RebuildParamExtras(Data, unlisted);

        Project.Handler.GparamData.PrimaryBank.MarkAsDirty(Data);

        return ActionEvent.ObjectAddedRemoved;
    }

    public override ActionEvent Undo()
    {
        if (NewFields.Count == 0)
            return ActionEvent.NoEvent;

        // By reference, not by index, in case the list has moved since
        foreach (var field in NewFields)
        {
            TargetGroup.Fields.Remove(field);
        }

        Data.UnkParamExtras = StoredParamExtras;

        Project.Handler.GparamData.PrimaryBank.MarkAsDirty(Data);

        return ActionEvent.ObjectAddedRemoved;
    }
}
