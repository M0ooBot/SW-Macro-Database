// ===== 25-R-c.cs: save, close and reopen, then as R-a =====
// The created part must stay untitled (SW-Agent's check), so the save goes to a copy: SaveAs3(Copy | Silent)
// into the results folder (the created part keeps no path: SW-Agent spike 03), the copy is opened with
// OpenDoc6 and the replacement and measurement happen there; the copy is closed unsaved at the end.
// Needs params.allowNativeCopy true (approved by the coordinator 2026-11-30) and params.resultsFolder.
Arrangement("R-c", () =>
{
    res["reopen"] = Step("save a copy, open the copy", () => ReopenCopy());
    return Replace(true, null, false);
});

object ReopenCopy()
{
    if (!OptBool("allowNativeCopy", false)) throw Stop("R-c needs params.allowNativeCopy true");
    if (outDir == null) throw Stop("R-c needs params.resultsFolder for its native copy");
    var path = Path.Combine(outDir, "r1_R-c_" + DateTime.UtcNow.ToString("HHmmss") + ".SLDPRT");
    if (File.Exists(path)) throw Stop(path + " exists; never overwritten (GOTCHAS 34)");
    var errors = 0;
    var warnings = 0;
    var options = (int)(swSaveAsOptions_e.swSaveAsOptions_Silent | swSaveAsOptions_e.swSaveAsOptions_Copy);
    var saved = Timed("SaveAs3", () => work.Extension.SaveAs3(path, (int)swSaveAsVersion_e.swSaveAsCurrentVersion, options, null, null, ref errors, ref warnings));
    var rec = new Dictionary<string, object>
    {
        ["path"] = path, ["SaveAs3"] = saved, ["errors"] = errors, ["warnings"] = warnings, ["exists"] = File.Exists(path),
        ["created_part_path_after"] = work.GetPathName(), ["ids_before_save"] = ModelIds(work),
    };
    if (!File.Exists(path) || work.GetPathName().Length != 0) throw Stop("SaveAs3(Copy) did not leave the created part untitled with a copy on disk");
    var openErrors = 0;
    var openWarnings = 0;
    var reopened = Timed("OpenDoc6", () => sw.OpenDoc6(path, (int)swDocumentTypes_e.swDocPART, (int)swOpenDocOptions_e.swOpenDocOptions_Silent, "", ref openErrors, ref openWarnings));
    rec["open_errors"] = openErrors;
    rec["open_warnings"] = openWarnings;
    if (reopened == null) throw new InvalidOperationException("OpenDoc6 did not open " + path);
    opened.Add(reopened);
    work = reopened;
    Activate(work);
    rec["title"] = work.GetTitle();
    rec["features"] = FeatureRows(work);
    rec["ids_model"] = ModelIds(work);
    rec["tip_cap_ids"] = CapFeatureIds(capA);
    return rec;
}
