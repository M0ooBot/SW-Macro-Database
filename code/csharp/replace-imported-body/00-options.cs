// ===== 00-options.cs: read the import options; restore them only after an interrupted import =====
// action "read": the isolated-creation route (stage.py; the read-only route needs an open target), no resultsFolder;
// it changes nothing and also reports
// whether params.optionsFile (the originals an import snippet writes before its first change) exists.
// action "restore": the isolated-creation route (it changes application options); the values come
// from params interconnect / autoDiagnostics, else from params.optionsFile. The file is deleted only when the
// read-back equals the values in it (a restore to other values from params leaves it in place).
try
{
    var action = OptString("action") ?? "read";
    res["action"] = action;
    res["solidworks"] = new Dictionary<string, object> { ["revision"] = sw.RevisionNumber(), ["pid"] = sw.GetProcessID() };
    res["documents"] = DocRows();
    res["options"] = ReadOptions();
    var file = OptString("optionsFile");
    res["options_file"] = file;
    res["options_file_exists"] = file != null && File.Exists(file);
    if (file != null && File.Exists(file)) res["options_file_values"] = File.ReadAllText(file);
    if (action == "restore")
    {
        Dictionary<string, bool> wanted;
        try
        {
            wanted = new Dictionary<string, bool>
            {
                [swUserPreferenceToggle_e.swMultiCAD_Enable3DInterconnect.ToString()] = ctx.Params.GetBool("interconnect"),
                [swUserPreferenceToggle_e.swImportAutoRunImportDiagnostics.ToString()] = ctx.Params.GetBool("autoDiagnostics"),
            };
            res["restore_from"] = "params";
        }
        catch (KeyNotFoundException)
        {
            if (file == null || !File.Exists(file)) throw Stop("restore needs params interconnect and autoDiagnostics, or an existing params.optionsFile");
            wanted = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, bool>>(File.ReadAllText(file));
            res["restore_from"] = file;
        }
        optionWindows.Add(new Dictionary<string, object> { ["mode"] = "restore", ["original"] = wanted.ToDictionary(k => k.Key, k => (object)k.Value) });
        ImportOptionsRestore(wanted);
        res["options_after"] = ReadOptions();
    }
    else if (action != "read")
    {
        throw new ArgumentException("params.action must be read or restore");
    }
    Log("options " + string.Join(", ", ((Dictionary<string, object>)res["options"]).Select(k => k.Key + "=" + k.Value)));
}
catch (Exception e)
{
    Fail(e);
}
finally
{
    Persist();
    ctx.SetResult(res);
}
