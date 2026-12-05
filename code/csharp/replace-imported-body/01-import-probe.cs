// ===== 01-import-probe.cs: the step that hung from Python, alone =====
// Route: sw_run_snippet, effects "edits-open-document", newDocument "part", writeContract "agent-v1",
// recoveryPolicy "agent-managed". ctx.Document (the empty part SW-Agent creates) is not touched; it
// is left open for sw_cleanup_change.
// params: label, resultsFolder, inputs, case (its staged <case>-parent_open.step, sha-checked), options,
// optionsFile, importData. Loads the STEP with LoadFile4 in a side document (the two authorised options
// off only around that call), records GetTypeName2 of every feature that owns faces and the body counts,
// closes that document and re-activates ctx.Document.
try
{
    var main = ctx.Document ?? throw new InvalidOperationException("no ctx.Document: send newDocument part");
    res["solidworks"] = new Dictionary<string, object> { ["revision"] = sw.RevisionNumber(), ["pid"] = sw.GetProcessID() };
    res["created_part"] = main.GetTitle();
    res["documents_before"] = DocRows();
    res["options_before"] = ReadOptions();
    Persist();
    var rec = new Dictionary<string, object>();
    res["import"] = rec;
    var probeCase = LoadCase(ctx.Params.GetString("inputs"), ctx.Params.GetString("case"));
    var side = LoadStep(CasePath(probeCase, "parent_open.step"), rec);
    try
    {
        var rows = new List<object>();
        var plain = true;
        foreach (var f in Features(side))
        {
            var faces = FacesOf(f.GetFaces());
            if (faces.Count == 0) continue;
            var type = f.GetTypeName2();
            plain &= !f.Name.Contains("->") && !type.ToLowerInvariant().Contains("mbimport");
            rows.Add(new Dictionary<string, object> { ["name"] = f.Name, ["type"] = type, ["faces"] = faces.Count, ["error"] = ErrorCode(f) });
        }
        rec["features_with_faces"] = rows;
        rec["bodies"] = BodyCounts(side);
        rec["plain_import"] = plain && rows.Count == 1;
        Persist();
    }
    finally
    {
        CloseOwned(side);
        Activate(main);
    }
    if (!(bool)rec["plain_import"]) throw Stop("the STEP did not open as one plain imported feature");
}
catch (Exception e)
{
    Fail(e);
}
finally
{
    foreach (var d in opened.ToList())
    {
        try { CloseOwned(d); } catch (Exception e) { res["close_failed"] = e.Message; }
    }
    try { if (ctx.Document != null) Activate(ctx.Document); } catch (Exception e) { res["activate_failed"] = e.Message; }
    try { res["documents_after"] = DocRows(); res["options_after"] = ReadOptions(); } catch (Exception e) { res["read_after_failed"] = e.Message; }
    Persist();
    ctx.SetResult(res);
}
