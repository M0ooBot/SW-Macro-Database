// ===== common.cs: shared helpers for the Spike R snippets =====
// stage.py prepends this file to every snippet body before it goes to SW-Agent's sw_run_snippet,
// which wraps the whole text in "static void Run(ScriptContext ctx) { ... }" (usings: System,
// System.IO, System.Linq, System.Collections.Generic, SolidWorks.Interop.sldworks/swconst, SwAgent).
// A method body cannot declare types, so everything here is a local variable or a local function.
//
// Units: faces.json and everything these snippets write are millimetres; the SolidWorks API is
// metres (GOTCHAS 2). The "units" block below holds every conversion.
//
// Matching: a sidecar point is on a face (or edge) when SolidWorks' closest point is within
// AcceptTolMm (1e-4 mm); anything over FindTolMm (1e-6 mm, the plan's bar) is accepted but flagged.

const double MmPerM = 1000.0;
const double FindTolMm = 1e-6;
const double AcceptTolMm = 1e-4;
const double ProbeTolMm = 1e-3;
const double KnitTolM = 1e-7;     // InsertSewRefSurface tolerances, metres (ledger: InsertSewRefSurface)
const int SolidBody = (int)swBodyType_e.swSolidBody;
const int SheetBody = (int)swBodyType_e.swSheetBody;

var sw = ctx.Sw;
var res = new Dictionary<string, object>();
var steps = new List<object>();
var notes = new List<object>();
var optionWindows = new List<object>();
var tally = new Dictionary<string, double[]>();
var opened = new List<ModelDoc2>();            // documents this snippet opened; the only ones it closes
var clock = System.Diagnostics.Stopwatch.StartNew();
string label = OptString("label") ?? "snippet";
string outDir = OptString("resultsFolder");
var jsonOptions = new System.Text.Json.JsonSerializerOptions
{
    WriteIndented = true,
    NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.AllowNamedFloatingPointLiterals,
};
res["format"] = "cap-replace-spike-r1-cs";
res["version"] = 2;
res["label"] = label;
res["started_utc"] = DateTime.UtcNow.ToString("o");
res["machine"] = System.Environment.MachineName;
res["steps"] = steps;
res["notes"] = notes;
res["option_windows"] = optionWindows;

// ---- parameters, log, results ----
string OptString(string name)
{
    try { return ctx.Params.GetString(name); } catch (KeyNotFoundException) { return null; }
}
bool OptBool(string name, bool fallback)
{
    try { return ctx.Params.GetBool(name); } catch (KeyNotFoundException) { return fallback; }
}
void Log(string text)
{
    var line = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ") + " [" + label + "] " + text;
    try { ctx.Log(line); } catch (Exception) { }
    if (outDir == null) return;
    try { File.AppendAllText(Path.Combine(outDir, "run.log"), line + System.Environment.NewLine); } catch (Exception) { }
}
T Timed<T>(string member, Func<T> call)
{
    Log("-> " + member);
    var watch = System.Diagnostics.Stopwatch.StartNew();
    try
    {
        var value = call();
        Log("<- " + member + " " + watch.Elapsed.TotalSeconds.ToString("F3") + " s");
        return value;
    }
    catch (Exception e)
    {
        Log("<- " + member + " RAISED " + e.GetType().Name + ": " + e.Message);
        throw;
    }
    finally
    {
        if (!tally.TryGetValue(member, out var row)) tally[member] = row = new double[2];
        row[0] += 1;
        row[1] += watch.Elapsed.TotalSeconds;
    }
}
void TimedVoid(string member, Action call)
{
    Timed<bool>(member, () => { call(); return true; });
}
Exception Stop(string why) => new InvalidOperationException("STOP: " + why);
void Persist()
{
    res["finished_utc"] = DateTime.UtcNow.ToString("o");
    res["seconds"] = clock.Elapsed.TotalSeconds;
    res["com_timing"] = tally.ToDictionary(k => k.Key, k => (object)new Dictionary<string, object>
        { ["count"] = k.Value[0], ["seconds"] = k.Value[1] });
    if (outDir == null) return;
    try { File.WriteAllText(Path.Combine(outDir, label + ".json"), System.Text.Json.JsonSerializer.Serialize(res, jsonOptions)); }
    catch (Exception e) { res["write_failed"] = e.GetType().Name + ": " + e.Message; }
}
void Fail(Exception e)
{
    var message = e.Message;
    if (message.StartsWith("STOP: ", StringComparison.Ordinal)) { res["stop"] = message.Substring(6); Log("STOP: " + message.Substring(6)); }
    else { res["error"] = e.GetType().Name + ": " + message; res["trace"] = e.ToString(); Log("ERROR: " + res["error"]); }
}
// A named step: logged, timed, recorded in res["steps"], and res is written to disk when it ends.
object Step(string name, Func<object> fn)
{
    Log(name);
    var row = new Dictionary<string, object> { ["step"] = name, ["started_utc"] = DateTime.UtcNow.ToString("o") };
    steps.Add(row);
    var watch = System.Diagnostics.Stopwatch.StartNew();
    try
    {
        var value = fn();
        row["ok"] = true;
        return value;
    }
    catch (Exception e)
    {
        row["ok"] = false;
        row["error"] = e.Message;
        throw;
    }
    finally
    {
        row["seconds"] = watch.Elapsed.TotalSeconds;
        Persist();
    }
}

// ---- arrays and units (every mm <-> m conversion is here) ----
object[] Items(object o) => o is object[] a ? a : o is Array b ? b.Cast<object>().ToArray() : new object[0];
double[] Doubles(object o) => o is double[] d ? d : Items(o).Select(x => Convert.ToDouble(x)).ToArray();
double[] ToM(double[] mm) => mm.Select(v => v / MmPerM).ToArray();
double[] ToMm(double[] m) => m.Select(v => v * MmPerM).ToArray();
double MOf(double mm) => mm / MmPerM;
double MmOf(double m) => m * MmPerM;
double Mm3Of(double m3) => m3 * MmPerM * MmPerM * MmPerM;
double Dist(double[] a, double[] b) => Math.Sqrt((a[0] - b[0]) * (a[0] - b[0]) + (a[1] - b[1]) * (a[1] - b[1]) + (a[2] - b[2]) * (a[2] - b[2]));

// ---- the session ----
List<ModelDoc2> OpenDocs() => Items(sw.GetDocuments()).Cast<ModelDoc2>().ToList();
List<object> DocRows() => OpenDocs().Select(d => (object)new Dictionary<string, object>
    { ["title"] = d.GetTitle(), ["path"] = d.GetPathName(), ["dirty"] = d.GetSaveFlag(), ["visible"] = d.Visible }).ToList();
var watchedToggles = new[]
{
    swUserPreferenceToggle_e.swMultiCAD_Enable3DInterconnect,
    swUserPreferenceToggle_e.swImportAutoRunImportDiagnostics,
    swUserPreferenceToggle_e.swImportAutoRunImportDiagnosticsPersist,
    swUserPreferenceToggle_e.swImportNeutralRunDiagnostics,
    swUserPreferenceToggle_e.swForceEnableImportDiagnosis,
    swUserPreferenceToggle_e.swMultiCAD_3DInterconnectMaintainLinks,
};
// The only two options any snippet may change (authorised by the designer for this spike, 2026-11-30).
var authorisedToggles = new[]
{
    swUserPreferenceToggle_e.swMultiCAD_Enable3DInterconnect,
    swUserPreferenceToggle_e.swImportAutoRunImportDiagnostics,
};
Dictionary<string, object> ReadOptions() =>
    watchedToggles.ToDictionary(t => t.ToString(), t => (object)sw.GetUserPreferenceToggle((int)t));
Dictionary<string, object> ReadAuthorised() =>
    authorisedToggles.ToDictionary(t => t.ToString(), t => (object)sw.GetUserPreferenceToggle((int)t));

// params.options "scoped-off" (default): the two authorised options are off only around each LoadFile4
// (ImportOptionsOff just before GetImportFileData/LoadFile4, ImportOptionsRestore right after it returns,
// before anything else). Before the first change the originals are written to params.optionsFile
// (never overwritten while it exists; an existing file's values are the originals, as run_r1.py did);
// the file is deleted when a restore reads back the originals. "require-off": change nothing and stop
// unless the designer has turned both off by hand.
Dictionary<string, bool> ReadOptionsFile(string file, Dictionary<string, object> window)
{
    // Tolerant read: a value that is missing or not a bool is reported, never thrown on.
    var values = new Dictionary<string, bool>();
    try
    {
        var node = System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(file)).AsObject();
        foreach (var t in authorisedToggles)
        {
            if (node[t.ToString()] is System.Text.Json.Nodes.JsonValue v && v.TryGetValue<bool>(out var b)) values[t.ToString()] = b;
            else window["options_file_missing_" + t] = true;
        }
    }
    catch (Exception e) { window["options_file_unreadable"] = e.GetType().Name + ": " + e.Message; }
    return values;
}
Dictionary<string, bool> ImportOptionsOff()
{
    var mode = OptString("options") ?? "scoped-off";
    var found = authorisedToggles.ToDictionary(t => t.ToString(), t => sw.GetUserPreferenceToggle((int)t));
    var window = new Dictionary<string, object> { ["mode"] = mode, ["found"] = found.ToDictionary(k => k.Key, k => (object)k.Value) };
    optionWindows.Add(window);
    if (mode == "require-off")
    {
        if (found.Values.Any(v => v)) throw Stop("options=require-off but an authorised option is on: " + string.Join(", ", found.Select(k => k.Key + "=" + k.Value)));
        return null;
    }
    if (mode != "scoped-off") throw new ArgumentException("params.options must be scoped-off or require-off");
    var file = OptString("optionsFile") ?? throw Stop("options=scoped-off needs params.optionsFile (where the originals are kept)");
    Dictionary<string, bool> original;
    if (File.Exists(file))
    {
        original = ReadOptionsFile(file, window);
        window["originals_from"] = "existing " + file + " (an earlier restore did not complete)";
        if (original.Count != authorisedToggles.Length) throw Stop(file + " exists but does not hold both originals; restore by hand (00-options restore with params)");
    }
    else
    {
        original = found;
        File.WriteAllText(file, System.Text.Json.JsonSerializer.Serialize(original, jsonOptions));
        window["originals_from"] = "found now, written to " + file;
    }
    window["original"] = original.ToDictionary(k => k.Key, k => (object)k.Value);
    Persist();
    try
    {
        foreach (var t in authorisedToggles) sw.SetUserPreferenceToggle((int)t, false);
        var off = ReadAuthorised();
        window["off_read_back"] = off;
        Log("options off for the import, read back " + string.Join(", ", off.Select(k => k.Key + "=" + k.Value)));
        if (off.Values.Any(v => (bool)v)) throw Stop("the authorised options did not turn off");
    }
    catch (Exception)
    {
        // A partial change is put back before the failure goes up.
        try { ImportOptionsRestore(original); } catch (Exception restore) { window["restore_after_failed_off"] = restore.Message; }
        throw;
    }
    return original;
}
// Sets each toggle original holds (a missing one is reported, not thrown on), reads back, and deletes
// params.optionsFile only when the read-back equals the values in that file.
void ImportOptionsRestore(Dictionary<string, bool> original)
{
    if (original == null) return;
    var window = (Dictionary<string, object>)optionWindows[optionWindows.Count - 1];
    var missing = new List<object>();
    foreach (var t in authorisedToggles)
    {
        if (original.TryGetValue(t.ToString(), out var value)) sw.SetUserPreferenceToggle((int)t, value);
        else missing.Add(t.ToString());
    }
    var back = ReadAuthorised();
    var match = missing.Count == 0 && authorisedToggles.All(t => (bool)back[t.ToString()] == original[t.ToString()]);
    window["restored_read_back"] = back;
    window["restore_missing"] = missing;
    window["match"] = match;
    Log("options restored, read back " + (match ? "match" : "MISMATCH"));
    var optionsFile = OptString("optionsFile");
    if (match && optionsFile != null && File.Exists(optionsFile))
    {
        var inFile = ReadOptionsFile(optionsFile, window);
        var fileMatches = inFile.Count == authorisedToggles.Length && authorisedToggles.All(t => inFile[t.ToString()] == (bool)back[t.ToString()]);
        window["options_file_matches_read_back"] = fileMatches;
        if (fileMatches)
        {
            try { File.Delete(optionsFile); } catch (Exception e) { window["delete_failed"] = e.Message; }
        }
    }
    Persist();
    if (!match) throw Stop("the authorised options did not read back their originals" + (missing.Count > 0 ? " (missing " + string.Join(", ", missing) + ")" : ""));
}

// LoadFile4 (ledger: verified on 2026 SP1.1 from compiled C#; GOTCHAS 20: not OpenDoc6). params.importData:
// "file" (default) passes GetImportFileData's ImportStepData, as SW-Agent's own import does
// (ClosedNeutralImport.cs); "null" passes null, as run_r1.py did. The options are off only around it.
// A document already open under the STEP's name stops it before LoadFile4 (no same-title import).
ModelDoc2 LoadStep(string path, Dictionary<string, object> rec)
{
    if (!File.Exists(path)) throw new FileNotFoundException(path);
    rec["file"] = path;
    var titlesBefore = OpenDocs().Select(d => d.GetTitle()).ToList();
    var stem = Path.GetFileNameWithoutExtension(path);
    var clash = titlesBefore.FirstOrDefault(t => string.Equals(Path.GetFileNameWithoutExtension(t), stem, StringComparison.OrdinalIgnoreCase)
        || string.Equals(t, stem, StringComparison.OrdinalIgnoreCase));
    if (clash != null) throw Stop("a document titled " + clash + " is already open; refusing to load " + path);
    var mode = OptString("importData") ?? "file";
    var err = 0;
    ModelDoc2 doc = null;
    var original = ImportOptionsOff();
    try
    {
        object data = null;
        if (mode == "file")
        {
            data = Timed("GetImportFileData", () => sw.GetImportFileData(path));
            if (data is ImportStepData step) step.MapConfigurationData = false;
        }
        rec["import_data"] = data == null ? "null" : data is ImportStepData ? "ImportStepData, MapConfigurationData false" : "other";
        var watch = System.Diagnostics.Stopwatch.StartNew();
        doc = Timed("LoadFile4", () => (object)sw.LoadFile4(path, "r", data, ref err)) as ModelDoc2;
        rec["load_seconds"] = watch.Elapsed.TotalSeconds;
        if (doc != null)
        {
            // Owned at once, so a failed restore or a later throw cannot leak it; never a document that was open before.
            var title = doc.GetTitle();
            if (titlesBefore.Contains(title)) { doc = null; throw Stop("LoadFile4 returned " + title + ", which was already open"); }
            opened.Add(doc);
            rec["title"] = title;
        }
    }
    finally
    {
        ImportOptionsRestore(original);
    }
    rec["load_error"] = err;
    if (doc == null) throw new InvalidOperationException("LoadFile4 did not load " + path + " (error " + err + ")");
    rec["path"] = doc.GetPathName();
    rec["visible"] = doc.Visible;
    return doc;
}
void CloseOwned(ModelDoc2 doc)
{
    if (!opened.Contains(doc)) throw new InvalidOperationException("refusing to close a document this snippet did not open");
    var title = doc.GetTitle();
    TimedVoid("CloseDoc", () => sw.CloseDoc(title));
    opened.Remove(doc);
    if (OpenDocs().Any(d => d.GetTitle() == title)) throw new InvalidOperationException(title + " is still open after CloseDoc");
}
void Activate(ModelDoc2 doc)
{
    var err = 0;
    var title = doc.GetTitle();
    Timed("ActivateDoc3", () => sw.ActivateDoc3(title, false, 0, ref err));
}

// ---- features, bodies, faces ----
List<Feature> Features(ModelDoc2 d)
{
    var list = new List<Feature>();
    var f = d.FirstFeature() as Feature;
    for (var guard = 0; f != null && guard < 2000; guard++)
    {
        list.Add(f);
        f = f.GetNextFeature() as Feature;
    }
    return list;
}
Feature Named(ModelDoc2 d, string name) => Features(d).FirstOrDefault(f => f.Name == name);
HashSet<string> Names(ModelDoc2 d) => new HashSet<string>(Features(d).Select(f => f.Name));
List<Feature> NewSince(ModelDoc2 d, HashSet<string> before) => Features(d).Where(f => !before.Contains(f.Name)).ToList();
int ErrorCode(Feature f) => f.GetErrorCode2(out _);
string ErrorName(int code) => Enum.IsDefined(typeof(swFeatureError_e), code) ? ((swFeatureError_e)code).ToString() : "code " + code + " (not in swFeatureError_e)";
List<object> FeatureRows(ModelDoc2 d) => Features(d).Select(f =>
{
    var code = f.GetErrorCode2(out var warning);
    return (object)new Dictionary<string, object>
        { ["name"] = f.Name, ["type"] = f.GetTypeName2(), ["error"] = code, ["warning"] = warning, ["rolled_back"] = f.IsRolledBack() };
}).ToList();
void Rename(Feature f, string name)
{
    f.Name = name;
    if (f.Name != name) throw new InvalidOperationException("renamed to " + name + " but it reads " + f.Name + " (GOTCHAS 8)");
}
List<Body2> Bodies(ModelDoc2 d, int kind) => Items(((PartDoc)d).GetBodies2(kind, false)).Cast<Body2>().ToList();
List<Face2> FacesOf(object faces) => Items(faces).Cast<Face2>().ToList();
List<Face2> ModelFaces(ModelDoc2 d) => Bodies(d, SolidBody).Concat(Bodies(d, SheetBody)).SelectMany(b => FacesOf(b.GetFaces())).ToList();
List<Face2> SolidFaces(ModelDoc2 d) => Bodies(d, SolidBody).SelectMany(b => FacesOf(b.GetFaces())).ToList();
List<Edge> SolidEdges(ModelDoc2 d) => Bodies(d, SolidBody).SelectMany(b => Items(b.GetEdges()).Cast<Edge>()).ToList();
double FaceDistMm(Face2 f, double[] pointMm)
{
    var m = ToM(pointMm);
    return Dist(ToMm(Doubles(f.GetClosestPointOn(m[0], m[1], m[2])).Take(3).ToArray()), pointMm);
}
double EdgeDistMm(Edge e, double[] pointMm)
{
    var m = ToM(pointMm);
    return Dist(ToMm(Doubles(e.GetClosestPointOn(m[0], m[1], m[2])).Take(3).ToArray()), pointMm);
}
(Face2 Face, double Worst) FaceFor(List<Face2> faces, List<double[]> points)
{
    Face2 best = null;
    var worstBest = double.PositiveInfinity;
    foreach (var f in faces)
    {
        var worst = points.Max(p => FaceDistMm(f, p));
        if (worst < worstBest) { best = f; worstBest = worst; }
    }
    return (best, worstBest);
}
// The face holding every point, within AcceptTolMm; throws otherwise; notes a match over FindTolMm.
(Face2 Face, double Worst) PickFace(List<Face2> faces, List<double[]> points, string what)
{
    var (face, worst) = FaceFor(faces, points);
    if (face == null || worst > AcceptTolMm)
        throw new InvalidOperationException("no face holds " + what + "'s points (closest " + worst.ToString("G3") + " mm, accepted up to " + AcceptTolMm + " mm)");
    if (worst > FindTolMm) notes.Add(what + ": matched at " + worst.ToString("G3") + " mm, over " + FindTolMm + " mm (accepted, flagged)");
    return (face, worst);
}
(Edge Edge, double Distance) PickEdge(ModelDoc2 d, double[] pointMm, string what)
{
    Edge best = null;
    var bestD = double.PositiveInfinity;
    foreach (var e in SolidEdges(d))
    {
        var dist = EdgeDistMm(e, pointMm);
        if (dist < bestD) { best = e; bestD = dist; }
    }
    if (best == null || bestD > AcceptTolMm)
        throw new InvalidOperationException("no edge of the solid holds " + what + " (closest " + bestD.ToString("G3") + " mm, accepted up to " + AcceptTolMm + " mm)");
    if (bestD > FindTolMm) notes.Add(what + ": matched at " + bestD.ToString("G3") + " mm, over " + FindTolMm + " mm (accepted, flagged)");
    return (best, bestD);
}
SelectData SelData(ModelDoc2 d, int mark)
{
    var data = ((SelectionMgr)d.SelectionManager).CreateSelectData();
    data.Mark = mark;
    return data;
}
bool SelectEntity(ModelDoc2 d, object entity, bool append, int mark) => ((Entity)entity).Select4(append, SelData(d, mark));
Dictionary<string, object> BodyCounts(ModelDoc2 d) => new Dictionary<string, object>
    { ["solid"] = Bodies(d, SolidBody).Count, ["sheet"] = Bodies(d, SheetBody).Count };
List<object> WhatsWrong(ModelDoc2 d)
{
    var ext = d.Extension;
    var count = ext.GetWhatsWrongCount();
    var rows = new List<object>();
    if (count == 0) return rows;
    ext.GetWhatsWrong(out object features, out object codes, out object warnings);
    var fs = Items(features);
    var cs = Items(codes);
    var ws = Items(warnings);
    for (var i = 0; i < fs.Length; i++)
    {
        string name;
        try { name = ((Feature)fs[i]).Name; } catch (Exception e) { name = "<unreadable: " + e.GetType().Name + ">"; }
        rows.Add(new Dictionary<string, object>
            { ["feature"] = name, ["code"] = i < cs.Length ? cs[i] : null, ["warning"] = i < ws.Length ? ws[i] : null });
    }
    if (rows.Count == 0) rows.Add(new Dictionary<string, object> { ["count"] = count });
    return rows;
}
Dictionary<string, object> ModelIds(ModelDoc2 d)
{
    var ids = new Dictionary<string, object>();
    foreach (var b in Bodies(d, SolidBody)) ids["solid:" + b.Name] = FacesOf(b.GetFaces()).Select(f => (object)f.GetFaceId()).ToList();
    foreach (var b in Bodies(d, SheetBody)) ids["sheet:" + b.Name] = FacesOf(b.GetFaces()).Select(f => (object)f.GetFaceId()).ToList();
    return ids;
}

// ---- faces.json sidecars; STEPs are staged as <case>-<file> so two cases never share a document title ----
System.Text.Json.Nodes.JsonObject LoadCase(string inputs, string name)
{
    var folder = Path.Combine(inputs, name);
    var sidecar = System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(Path.Combine(folder, "faces.json"))).AsObject();
    sidecar["folder"] = folder;
    return sidecar;
}
string CaseName(System.Text.Json.Nodes.JsonObject c) => (string)c["case"];
// alias: another staged name for the same bytes (the R-e:R-0 swap copy of cap A), checked against file's sha256.
string CasePath(System.Text.Json.Nodes.JsonObject c, string file, string alias = null)
{
    var path = Path.Combine((string)c["folder"], CaseName(c) + "-" + (alias ?? file));
    using var stream = File.OpenRead(path);
    var digest = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(stream)).ToLowerInvariant();
    if (digest != (string)c["sha256"]?[file]) throw Stop(path + " differs from faces.json's sha256 of " + file);
    return path;
}
double[] Pt(System.Text.Json.Nodes.JsonNode n) => n.AsArray().Select(x => (double)x).ToArray();
System.Text.Json.Nodes.JsonNode Row(System.Text.Json.Nodes.JsonObject c, string list, string role) =>
    c[list].AsArray().FirstOrDefault(r => (string)r["role"] == role);
List<System.Text.Json.Nodes.JsonNode> Rows(System.Text.Json.Nodes.JsonObject c, string list) => c[list].AsArray().ToList();
List<double[]> PointsOf(System.Text.Json.Nodes.JsonNode row) => row["interior_points"].AsArray().Select(p => Pt(p["point"])).ToList();
string ParentRole(System.Text.Json.Nodes.JsonObject parent) => Row(parent, "parent_faces", "upper") != null ? "upper" : "skin";

// Face-ID uniqueness (spec step 3), as the C# port's run 2 found it: SolidWorks copies a stamped ID onto the
// bodies made from that face (the knit solid, the distance-0 offset probes), so whole-model uniqueness cannot
// hold. The rule: the ID is on no other face of the body being stamped, and on no face of a body outside
// allowedBodies (the old feature's own body and the bodies derived from it; null: none at all). A real clash
// (the ID on, say, the parent's sheet) stops the snippet. Which bodies hold each ID is recorded, never stopped on.
Dictionary<string, int> IdHolders(ModelDoc2 d, int id)
{
    var holders = new Dictionary<string, int>();
    foreach (var b in Bodies(d, SolidBody).Concat(Bodies(d, SheetBody)))
    {
        var n = FacesOf(b.GetFaces()).Count(f => f.GetFaceId() == id);
        if (n > 0) holders[b.Name] = n;
    }
    return holders;
}
Dictionary<string, object> HoldersRow(ModelDoc2 d, int id) => IdHolders(d, id).ToDictionary(k => k.Key, k => (object)k.Value);
Dictionary<string, object> Census(ModelDoc2 d, IEnumerable<int> ids) => ids.Distinct().ToDictionary(i => i.ToString(), i => (object)HoldersRow(d, i));
List<int> SidecarIds(System.Text.Json.Nodes.JsonObject c, string list) => Rows(c, list).Select(r => (int)r["face_id"]).ToList();
Dictionary<string, object> CheckStampable(List<Face2> bodyFaces, Face2 face, int target, ModelDoc2 model, HashSet<string> allowedBodies, string what)
{
    var others = bodyFaces.Count(f => f.GetFaceId() == target) - (face.GetFaceId() == target ? 1 : 0);
    if (others > 0) throw Stop("face ID " + target + " is already on " + others + " other faces of the body being stamped (" + what + ")");
    var holders = IdHolders(model, target);
    var clash = holders.Where(h => allowedBodies == null || !allowedBodies.Contains(h.Key)).Select(h => h.Key + " (" + h.Value + ")").ToList();
    if (clash.Count > 0) throw Stop("face ID " + target + " is already on " + string.Join(", ", clash) + ", not derived from the feature being stamped (" + what + ")");
    return holders.ToDictionary(k => k.Key, k => (object)k.Value);
}
// SetFaceId on the face holding each sidecar row's points (ids overrides role -> id, for R-x).
Dictionary<string, object> Stamp(List<Face2> faces, System.Text.Json.Nodes.JsonObject c, string list,
    Dictionary<string, int> ids, ModelDoc2 model, HashSet<string> allowedBodies)
{
    var stamped = new Dictionary<string, object>();
    foreach (var row in Rows(c, list))
    {
        var role = (string)row["role"];
        var what = CaseName(c) + " " + list + " " + role;
        var (face, worst) = PickFace(faces, PointsOf(row), what);
        var target = ids != null && ids.ContainsKey(role) ? ids[role] : (int)row["face_id"];
        var holdersBefore = CheckStampable(faces, face, target, model, allowedBodies, what);
        var before = face.GetFaceId();
        face.SetFaceId(target);
        stamped[role] = new Dictionary<string, object>
        {
            ["distance_mm"] = worst, ["exact"] = worst <= FindTolMm, ["id_before"] = before, ["id_stamped"] = target,
            ["id_read_back"] = face.GetFaceId(), ["holders_before"] = holdersBefore, ["holders_after"] = HoldersRow(model, target),
        };
    }
    return stamped;
}
Dictionary<string, object> ReadIds(List<Face2> faces, System.Text.Json.Nodes.JsonObject c, string list)
{
    var read = new Dictionary<string, object>();
    foreach (var row in Rows(c, list))
    {
        var (face, worst) = FaceFor(faces, PointsOf(row));
        read[(string)row["role"]] = new Dictionary<string, object>
            { ["distance_mm"] = double.IsFinite(worst) ? (object)worst : null, ["id"] = face != null && worst <= AcceptTolMm ? (object)face.GetFaceId() : null };
    }
    return read;
}
// ===== end common.cs =====
