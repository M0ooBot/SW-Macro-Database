// ===== measure.cs: the shared build-and-measure half of every arrangement snippet =====
// Port of run_r1.py's Arrangement (docs/CAP-REPLACE-SPIKE.md: Build steps 1-6, probes P0-P6, Replace,
// Measuring a probe). stage.py sends common.cs + this file + one arrangement file (2x-*.cs), which
// calls Arrangement(name, replace).
// Route: effects "edits-open-document", newDocument "part", writeContract "agent-v1", recoveryPolicy
// "agent-managed". params: label, resultsFolder, inputs, options, optionsFile, importData (+ allowNativeCopy, R-c).
// Where the part is built:
//   build, R-0, R-a, R-b, R-x, R-c, R-d: in ctx.Document, the empty untitled part SW-Agent creates; both
//     tip_parent and tip_cap go in through CreateFeatureFromBody3 (base = a CreateFeatureFromBody3 body,
//     not a STEP import feature). The part stays open, never saved, for inspection and sw_cleanup_change.
//   R-e:*, run2: in the document the snippet's own LoadFile4 of the base STEP opened (cap.step for R-e,
//     parent_open.step for run 2), so the base is the STEP's imported feature as the plan intends. That
//     document is closed unsaved at the end; ctx.Document is left empty. SW-Agent's check after the call
//     (pre-existing documents unchanged, created part untitled and active) holds either way.
const double ProbeXMm = -545.0;          // P6: circle centre 5 mm outboard of the cut
const double ProbeChordFraction = 0.4;   // ... at 40 % of the cut's chord aft of its nose
const double ProbeDiameterMm = 3.0;
const double ArcFractionTol = 1e-3;      // P3: the point's arc-length fraction on its edge is 0.5 within this
ModelDoc2 work = ctx.Document;
System.Text.Json.Nodes.JsonObject capA = null, parent = null, capNew = null, parentNew = null, capOld = null;
var probeSetup = new Dictionary<string, Dictionary<string, object>>();
string kind = null;
var baseIsCap = false;
var baseFromImport = false;

void Arrangement(string arrangement, Func<object> replace)
{
    baseIsCap = arrangement.StartsWith("R-e:", StringComparison.Ordinal);
    kind = baseIsCap ? arrangement.Substring(4) : arrangement;
    baseFromImport = baseIsCap || kind == "run2";
    res["arrangement"] = arrangement;
    res["base"] = baseFromImport
        ? "the base STEP's own LoadFile4 document: " + (baseIsCap ? "tip_cap" : "tip_parent") + " is the imported base feature; closed unsaved"
        : "ctx.Document: tip_parent is a CreateFeatureFromBody3 body, not a STEP import feature";
    try
    {
        if (ctx.Document == null) throw new InvalidOperationException("no ctx.Document: send newDocument part");
        res["solidworks"] = new Dictionary<string, object> { ["revision"] = sw.RevisionNumber(), ["pid"] = sw.GetProcessID() };
        res["created_part"] = ctx.Document.GetTitle();
        res["documents_before"] = DocRows();
        res["options_before"] = ReadOptions();
        var inputs = ctx.Params.GetString("inputs");
        var bluntA = LoadCase(inputs, "blunt-a");
        var bluntB = LoadCase(inputs, "blunt-b");
        var sharpB = kind == "run2" ? LoadCase(inputs, "sharp-b") : null;
        // capA built first; parent built with it; capNew replaces capA; parentNew is run 2's new parent;
        // capOld is what the probes must no longer sit on (none for R-0, the positive control).
        capA = kind == "run2" ? bluntB : bluntA;
        parent = kind == "run2" ? bluntB : bluntA;
        capNew = kind == "run2" ? sharpB : kind == "R-0" ? bluntA : bluntB;
        parentNew = kind == "run2" ? sharpB : parent;
        capOld = kind == "R-0" ? null : capA;
        res["cases"] = new Dictionary<string, object>
            { ["cap_a"] = CaseName(capA), ["parent"] = CaseName(parent), ["cap_new"] = CaseName(capNew), ["parent_new"] = CaseName(parentNew) };
        Persist();
        Build();
        if (replace == null) res["after"] = Step("measure the build", () => After(capA, null, parent));
        else
        {
            res["replace"] = Step("replace", replace);
            res["after"] = Step("measure after replace", () => After(capNew, capOld, parentNew));
        }
        res["verdict_inputs"] = Summary();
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
        try
        {
            // Leave the created part rolled forward and out of any sketch, as SW-Agent's Health() expects.
            var main = ctx.Document;
            if (main.SketchManager.ActiveSketch != null) main.SketchManager.InsertSketch(true);
            var features = Features(main);
            if (features.Count > 0 && features[features.Count - 1].IsRolledBack())
                main.FeatureManager.EditRollback((int)swMoveRollbackBarTo_e.swMoveRollbackBarToEnd, "");
            Activate(main);
        }
        catch (Exception e) { res["tidy_failed"] = e.Message; }
        try { res["documents_after"] = DocRows(); res["options_after"] = ReadOptions(); } catch (Exception e) { res["read_after_failed"] = e.Message; }
        Persist();
        ctx.SetResult(res);
    }
}

// ---------------------------------------------------------------- building
(ModelDoc2 Side, Body2 Copy) BodyFromStep(System.Text.Json.Nodes.JsonObject c, string file, string list,
    Dictionary<string, int> ids, HashSet<string> allowedBodies, Dictionary<string, object> rec, string alias = null)
{
    var side = LoadStep(CasePath(c, file, alias), rec);
    var sheets = Bodies(side, SheetBody);
    var solids = Bodies(side, SolidBody);
    rec["side_features"] = Features(side).Where(f => FacesOf(f.GetFaces()).Count > 0).Select(f => (object)(f.Name + " : " + f.GetTypeName2())).ToList();
    if (sheets.Count != 1 || solids.Count != 0) throw Stop(file + " loaded as " + sheets.Count + " sheet and " + solids.Count + " solid bodies");
    // Copy2(PreserveFaceIDs: true), api-remarks.md; the side document stays open until the copy is used.
    var copy = Timed("Copy2", () => sheets[0].Copy2(true)) as Body2 ?? throw new InvalidOperationException("Copy2 returned nothing");
    rec["copy2_preserve_face_ids"] = true;
    rec["stamps"] = Stamp(FacesOf(copy.GetFaces()), c, list, ids, work, allowedBodies);
    return (side, copy);
}
object Insert(System.Text.Json.Nodes.JsonObject c, string file, string list, string name)
{
    var rec = new Dictionary<string, object>();
    var (side, copy) = BodyFromStep(c, file, list, null, null, rec);
    try
    {
        Activate(work);
        rec["model_ids_before"] = ModelIds(work);
        var before = Names(work);
        var options = (int)swCreateFeatureBodyOpts_e.swCreateFeatureBodyCheck;
        var feature = Timed("CreateFeatureFromBody3", () => ((PartDoc)work).CreateFeatureFromBody3(copy, true, options)) as Feature;
        rec["create_feature_from_body3"] = new Dictionary<string, object>
            { ["Body"] = file + " sheet copy", ["MakeRefSurface"] = true, ["Options"] = options, ["options_name"] = "swCreateFeatureBodyCheck", ["returned"] = feature != null };
        if (feature == null) throw new InvalidOperationException("CreateFeatureFromBody3 returned nothing for " + file);
        rec["type"] = feature.GetTypeName2();
        rec["new_features"] = NewSince(work, before).Select(f => (object)f.Name).ToList();
        Rename(feature, name);
        rec["ids_on_feature_faces"] = ReadIds(FacesOf(feature.GetFaces()), c, list);
        rec["error"] = ErrorCode(feature);
        rec["model_ids_after"] = ModelIds(work);
        return rec;
    }
    finally
    {
        CloseOwned(side);
        Activate(work);
    }
}
// R-e and run 2: the base STEP opened by LoadFile4 becomes the working document; its one imported
// feature is renamed. A cap base is stamped (spec step 3); a parent base only has its IDs read, as run_r1.py did.
object LoadBase(System.Text.Json.Nodes.JsonObject c, string file, string list, string name)
{
    var rec = new Dictionary<string, object>();
    var doc = LoadStep(CasePath(c, file), rec);
    work = doc;
    var imported = Features(doc).Where(f => FacesOf(f.GetFaces()).Count > 0).ToList();
    rec["imported"] = imported.Select(f => (object)(f.Name + " : " + f.GetTypeName2())).ToList();
    rec["bodies"] = BodyCounts(doc);
    if (imported.Count != 1) throw Stop(file + " did not open as one imported feature");
    var type = imported[0].GetTypeName2();
    rec["type"] = type;
    if (type.ToLowerInvariant().Contains("mbimport") || imported[0].Name.Contains("->")) throw Stop(file + " opened as " + type + ", not a plain imported feature");
    if (Bodies(doc, SheetBody).Count != 1 || Bodies(doc, SolidBody).Count != 0) throw Stop(file + " did not open as one sheet body");
    Rename(imported[0], name);
    var faces = FacesOf(imported[0].GetFaces());
    var ownBody = new HashSet<string>(faces.Select(f => ((Body2)f.GetBody()).Name));
    if (list == "cap_faces") rec["stamps"] = Stamp(faces, c, list, null, doc, ownBody);
    else rec["ids_read"] = ReadIds(faces, c, list);
    rec["model_ids"] = ModelIds(doc);
    return rec;
}
void Build()
{
    var rec = new Dictionary<string, object>();
    res["build"] = rec;
    if (baseIsCap)
    {
        rec["tip_cap"] = Step("load cap.step as the base document (tip_cap)", () => LoadBase(capA, "cap.step", "cap_faces", "tip_cap"));
        rec["tip_parent"] = Step("insert tip_parent", () => Insert(parent, "parent_open.step", "parent_faces", "tip_parent"));
    }
    else
    {
        rec["tip_parent"] = baseFromImport
            ? Step("load parent_open.step as the base document (tip_parent)", () => LoadBase(parent, "parent_open.step", "parent_faces", "tip_parent"))
            : Step("insert tip_parent", () => Insert(parent, "parent_open.step", "parent_faces", "tip_parent"));
        rec["tip_cap"] = Step("insert tip_cap", () => Insert(capA, "cap.step", "cap_faces", "tip_cap"));
    }
    probeSetup["P0"] = TryProbe("P0", () =>
    {
        var (face, worst) = PickFace(FacesOf(Named(work, "tip_cap").GetFaces()), PointsOf(Row(capA, "cap_faces", "upper")), "P0 tip_cap upper");
        var made = OffsetProbe("P0", face);
        made["found_mm"] = worst;
        return made;
    });
    rec["knit"] = Step("knit tip_parent + tip_cap", () => Knit(true));
    MakeProbes();
    rec["probe_setup"] = probeSetup.ToDictionary(k => k.Key, k => (object)k.Value);
    rec["features_after_probes"] = FeatureRows(work);
    rec["ForceRebuild3"] = Timed("ForceRebuild3", () => work.ForceRebuild3(false));
    rec["ids_after_rebuild"] = ModelIds(work);
    rec["tip_cap_ids_after_rebuild"] = CapFeatureIds(capA);
    rec["probes"] = Measure(capA, null, parent);
    rec["health"] = Health();
    Persist();
}
Dictionary<string, object> Health() => new Dictionary<string, object>
{
    ["bodies"] = BodyCounts(work),
    ["whats_wrong"] = WhatsWrong(work),
    ["feature_errors"] = FeatureRows(work).Cast<Dictionary<string, object>>().Where(r => (int)r["error"] != 0)
        .Select(r => (object)(r["name"] + ": " + ErrorName((int)r["error"]))).ToList(),
};
Dictionary<string, object> CapFeatureIds(System.Text.Json.Nodes.JsonObject c)
{
    var faces = FacesOf(Named(work, "tip_cap").GetFaces());
    var o = new Dictionary<string, object>
        { ["faces"] = faces.Count, ["bodies"] = faces.Select(f => ((Body2)f.GetBody()).Name).Distinct().Select(n => (object)n).ToList() };
    if (faces.Count > 0) o["ids"] = ReadIds(faces, c, "cap_faces");
    return o;
}
object Knit(bool firstKnit)
{
    var names = new Dictionary<string, string>();
    foreach (var featureName in new[] { "tip_parent", "tip_cap" })
    {
        var faces = FacesOf(Named(work, featureName).GetFaces());
        if (faces.Count == 0) throw new InvalidOperationException(featureName + " has no faces to knit");
        names[featureName] = ((Body2)faces[0].GetBody()).Name;
    }
    var before = BodyCounts(work);
    work.ClearSelection2(true);
    var picked = new List<object>();
    var append = false;
    foreach (var featureName in new[] { "tip_parent", "tip_cap" })
    {
        // Ledger: SelectByID2(bodyName, "SURFACEBODY", 0, 0, 0, append, 1, null, 0), the way a knit's inputs are picked.
        picked.Add(work.Extension.SelectByID2(names[featureName], "SURFACEBODY", 0, 0, 0, append, 1, null, 0));
        append = true;
    }
    if (picked.Any(p => !(bool)p)) throw new InvalidOperationException("SelectByID2 SURFACEBODY picked " + string.Join(",", picked));
    var feature = Timed("InsertSewRefSurface", () => work.FeatureManager.InsertSewRefSurface(true, true, false, KnitTolM, KnitTolM)) as Feature;
    work.ClearSelection2(true);
    if (feature == null) throw firstKnit ? Stop("InsertSewRefSurface returned nothing on the first knit") : new InvalidOperationException("the knit returned nothing");
    Rename(feature, "tip_knit");
    var counts = BodyCounts(work);
    var rec = new Dictionary<string, object>
    {
        ["bodies_knitted"] = names.ToDictionary(k => k.Key, k => (object)k.Value),
        ["InsertSewRefSurface"] = new List<object> { true, true, false, KnitTolM, KnitTolM },
        ["type"] = feature.GetTypeName2(), ["error"] = ErrorCode(feature), ["bodies_before"] = before, ["bodies_after"] = counts,
        ["whats_wrong"] = WhatsWrong(work), ["model_ids"] = ModelIds(work),
    };
    // GOTCHAS 61: a knit asked for a solid can sew a sheet and still make a feature; count the solids.
    if (firstKnit && ((int)counts["solid"] != 1 || (int)rec["error"] != 0))
    {
        res["first_knit"] = rec;
        throw Stop("the knit gave " + counts["solid"] + " solid bodies (error " + rec["error"] + "): stop and ask (spike step 6)");
    }
    return rec;
}

// ---------------------------------------------------------------- probes
Dictionary<string, object> TryProbe(string key, Func<Dictionary<string, object>> make)
{
    var row = new Dictionary<string, object> { ["step"] = "probe " + key };
    steps.Add(row);
    try
    {
        var made = make();
        made["made"] = true;
        row["ok"] = true;
        return made;
    }
    catch (Exception e)
    {
        row["ok"] = false;
        row["error"] = e.Message;
        if (e.Message.StartsWith("STOP: ", StringComparison.Ordinal)) throw;
        Log("probe " + key + " not made: " + e.Message);
        try { if (work.SketchManager.ActiveSketch != null) work.SketchManager.InsertSketch(true); } catch (Exception) { }
        work.ClearSelection2(true);
        return new Dictionary<string, object> { ["made"] = false, ["error"] = e.GetType().Name + ": " + e.Message };
    }
    finally
    {
        Persist();
    }
}
Dictionary<string, object> OffsetProbe(string name, Face2 face)
{
    var before = Names(work);
    work.ClearSelection2(true);
    if (!SelectEntity(work, face, false, 0)) throw new InvalidOperationException("Select4 did not select the face for " + name);
    TimedVoid("InsertOffsetSurface", () => work.InsertOffsetSurface(0.0, false));
    work.ClearSelection2(true);
    var made = NewSince(work, before);
    if (made.Count != 1) throw new InvalidOperationException("InsertOffsetSurface(0, False) added " + made.Count + " features");
    var type = made[0].GetTypeName2();
    Rename(made[0], name);
    return new Dictionary<string, object> { ["type"] = type, ["error"] = ErrorCode(made[0]) };
}
void MakeProbes()
{
    probeSetup["P1"] = TryProbe("P1", () =>
    {
        var (face, worst) = PickFace(SolidFaces(work), PointsOf(Row(capA, "cap_faces", "upper")), "P1 cap upper on the solid");
        var made = OffsetProbe("P1", face);
        made["found_mm"] = worst;
        return made;
    });
    if (Row(capA, "cap_faces", "strip") != null)
    {
        probeSetup["P2"] = TryProbe("P2", () =>
        {
            var (face, worst) = PickFace(SolidFaces(work), PointsOf(Row(capA, "cap_faces", "strip")), "P2 cap strip on the solid");
            var made = OffsetProbe("P2", face);
            made["found_mm"] = worst;
            return made;
        });
        probeSetup["P3"] = TryProbe("P3", () => ReferencePointProbe());
    }
    probeSetup["P4"] = TryProbe("P4", () => SketchProbe());
    probeSetup["P5"] = TryProbe("P5", () =>
    {
        var role = ParentRole(parent);
        var (face, worst) = PickFace(SolidFaces(work), PointsOf(Row(parent, "parent_faces", role)), "P5 parent " + role + " on the solid");
        var made = OffsetProbe("P5", face);
        made["parent_role"] = role;
        made["found_mm"] = worst;
        return made;
    });
    probeSetup["P6"] = TryProbe("P6", () => CutProbe());
}
// P3 is judged by where its point sits on the edge: within ProbeTolMm of the edge's sampled polyline
// and at arc-length fraction 0.5 within ArcFractionTol. It must pass on cap A or the build stops.
Dictionary<string, object> EdgeJudge(double[] point, System.Text.Json.Nodes.JsonNode edge)
{
    var (onEdge, fraction) = PolylineDistance(point, Samples(edge));
    return new Dictionary<string, object>
    {
        ["to_50_percent_point_mm"] = Dist(point, Pt(edge["point_at_50_percent"])), ["to_edge_mm"] = onEdge, ["arc_fraction"] = fraction,
        ["on"] = onEdge <= ProbeTolMm && Math.Abs(fraction - 0.5) <= ArcFractionTol,
    };
}
Dictionary<string, object> ReferencePointProbe()
{
    var edgeRow = Row(capA, "cap_edges", "strip_upper");
    var target = Pt(edgeRow["point_at_50_percent"]);
    var (edge, found) = PickEdge(work, target, "P3 cap A strip_upper 50 % point");
    var tried = new List<object>();
    foreach (var value in new[] { 0.5, 50.0 })
    {
        work.ClearSelection2(true);
        if (!SelectEntity(work, edge, false, 0)) throw new InvalidOperationException("Select4 did not select edge strip_upper");
        var made = Items(Timed("InsertReferencePoint", () => work.FeatureManager.InsertReferencePoint(
            (int)swRefPointType_e.swRefPointAlongCurve, (int)swRefPointAlongCurveType_e.swRefPointAlongCurvePercentage, value, 1)));
        work.ClearSelection2(true);
        if (made.Length != 1) { tried.Add(new Dictionary<string, object> { ["value"] = value, ["features"] = made.Length }); continue; }
        var feature = (Feature)made[0];
        var point = RefPointMm(feature);
        var judged = EdgeJudge(point, edgeRow);
        tried.Add(new Dictionary<string, object> { ["value"] = value, ["point_mm"] = point, ["judged"] = judged });
        if ((bool)judged["on"])
        {
            Rename(feature, "P3");
            return new Dictionary<string, object>
                { ["edge_found_mm"] = found, ["DDistance_or_Percent"] = value, ["tried"] = tried, ["type"] = feature.GetTypeName2(), ["on_cap_a"] = judged };
        }
        var wrongName = feature.Name;
        work.ClearSelection2(true);
        var deleted = feature.Select2(false, 0) && work.Extension.DeleteSelection2(0);
        work.ClearSelection2(true);
        if (!deleted || Named(work, wrongName) != null) throw Stop("P3: could not delete the misplaced reference point " + wrongName);
    }
    res["p3_tried"] = tried;
    throw Stop("P3: InsertReferencePoint did not sit at 50 % of cap A's strip_upper within " + ProbeTolMm + " mm and fraction " + ArcFractionTol);
}
double[] RefPointMm(Feature feature)
{
    var point = ((RefPoint)feature.GetSpecificFeature2()).GetRefPoint();
    return ToMm(Doubles(point.ArrayData).Take(3).ToArray());
}
Dictionary<string, object> SketchProbe()
{
    var (edge, found) = PickEdge(work, Pt(Row(capA, "cap_edges", "rim")["point_at_50_percent"]), "P4 cap A rim 50 % point");
    var sketches = work.SketchManager;
    var before = Names(work);
    work.ClearSelection2(true);
    sketches.Insert3DSketch(true);
    if (!SelectEntity(work, edge, false, 0)) { sketches.Insert3DSketch(true); throw new InvalidOperationException("Select4 did not select edge rim"); }
    var used = Timed("SketchUseEdge3", () => sketches.SketchUseEdge3(false, false));
    sketches.Insert3DSketch(true);
    work.ClearSelection2(true);
    var made = NewSince(work, before);
    if (made.Count != 1) throw new InvalidOperationException("the 3D sketch added " + made.Count + " features");
    Rename(made[0], "P4");
    return new Dictionary<string, object>
        { ["edge_found_mm"] = found, ["SketchUseEdge3"] = used, ["type"] = made[0].GetTypeName2(), ["length_mm"] = SketchLengthMm(made[0]) };
}
double SketchLengthMm(Feature feature) =>
    MmOf(Items(((Sketch)feature.GetSpecificFeature2()).GetSketchSegments()).Cast<SketchSegment>().Sum(s => s.GetLength()));
double[] ProbeCentreMm(System.Text.Json.Nodes.JsonObject c)
{
    var station = (double)c["attachment_station_mm"];
    var span = Pt(c["span_direction"]);
    var rimEnds = Row(c, "cap_edges", "rim")["ends"].AsArray().Select(p => Pt(p)).ToList();
    var seamEnds = Row(c, "cap_edges", "seam_upper")["ends"].AsArray().Select(p => Pt(p)).ToList();
    var nose = rimEnds.First(p => Math.Abs(p[0] * span[0] + p[1] * span[1] + p[2] * span[2] - station) < 1e-3);
    var tail = seamEnds.OrderByDescending(p => Dist(p, nose)).First();
    return new[] { ProbeXMm, 0.0, nose[2] + ProbeChordFraction * (tail[2] - nose[2]) };
}
Dictionary<string, object> CutProbe()
{
    var planes = Features(work).Where(f => f.GetTypeName2() == "RefPlane").ToList();
    var top = planes[1];
    var sketches = work.SketchManager;
    var before = Names(work);
    work.ClearSelection2(true);
    top.Select2(false, 0);
    sketches.InsertSketch(true);
    var r = Doubles(sketches.ActiveSketch.ModelToSketchTransform.ArrayData);
    var normal = new[] { r[2], r[5], r[8] };
    if (Math.Abs(Math.Abs(normal[1]) - 1.0) > 1e-9)
    {
        sketches.InsertSketch(true);
        throw new InvalidOperationException("the second plane (" + top.Name + ") is not normal to Y");
    }
    var centre = ProbeCentreMm(parent);
    var m = ToM(centre);
    var scale = r.Length > 12 ? r[12] : 1.0;
    var cx = scale * (r[0] * m[0] + r[3] * m[1] + r[6] * m[2]) + r[9];
    var cy = scale * (r[1] * m[0] + r[4] * m[1] + r[7] * m[2]) + r[10];
    var radius = MOf(ProbeDiameterMm / 2);
    sketches.AddToDB = true;
    var circle = sketches.CreateCircle(cx, cy, 0.0, cx + radius, cy, 0.0);
    sketches.AddToDB = false;
    sketches.InsertSketch(true);
    var made = NewSince(work, before);
    if (circle == null || made.Count != 1) throw new InvalidOperationException("the circle sketch: circle " + (circle != null) + ", " + made.Count + " new features");
    work.ClearSelection2(true);
    made[0].Select2(false, 0);
    var end = (int)swEndConditions_e.swEndCondThroughAllBoth;
    var volumeBefore = SolidVolumeMm3();
    // features/02: FeatureCut4's 27 arguments, through all in both directions (GOTCHAS 32).
    var cut = Timed("FeatureCut4", () => work.FeatureManager.FeatureCut4(false, false, false, end, end, 0.01, 0.01,
        false, false, false, false, 0.0, 0.0, false, false, false, false, false, true, true, true, true, false, 0, 0.0, false, false));
    work.ClearSelection2(true);
    if (cut == null) throw new InvalidOperationException("FeatureCut4 returned nothing");
    Rename(cut, "P6");
    return new Dictionary<string, object>
    {
        ["plane"] = top.Name, ["sketch_normal"] = normal, ["centre_mm"] = centre, ["end_condition"] = end,
        ["volume_before_mm3"] = volumeBefore, ["volume_after_mm3"] = SolidVolumeMm3(), ["hole"] = Hole(centre),
    };
}
object SolidVolumeMm3()
{
    var solids = Bodies(work, SolidBody);
    if (solids.Count != 1) return null;
    var props = Doubles(solids[0].GetMassProperties(1.0));
    return props.Length > 3 ? (object)Mm3Of(props[3]) : null;
}
Dictionary<string, object> Hole(double[] centre)
{
    var found = new List<object>();
    foreach (var face in SolidFaces(work))
    {
        var surface = (Surface)face.GetSurface();
        if (!surface.IsCylinder()) continue;
        var p = Doubles(surface.CylinderParams);
        var origin = ToMm(p.Take(3).ToArray());
        var radius = MmOf(p[6]);
        var off = Math.Sqrt((origin[0] - centre[0]) * (origin[0] - centre[0]) + (origin[2] - centre[2]) * (origin[2] - centre[2]));
        if (Math.Abs(radius - ProbeDiameterMm / 2) < ProbeTolMm && Math.Abs(Math.Abs(p[4]) - 1) < 1e-9 && off < ProbeTolMm)
            found.Add(new Dictionary<string, object> { ["radius_mm"] = radius, ["axis"] = new[] { p[3], p[4], p[5] }, ["axis_offset_mm"] = off });
    }
    return new Dictionary<string, object> { ["faces"] = found.Count, ["rows"] = found };
}

// ---------------------------------------------------------------- measuring
List<double> ProbeDistances(Feature feature, List<double[]> points)
{
    var faces = FacesOf(feature.GetFaces());
    if (faces.Count == 0) return null;
    return points.Select(p => faces.Min(f => FaceDistMm(f, p))).ToList();
}
(double Distance, double Fraction) PolylineDistance(double[] point, List<double[]> samples)
{
    var best = double.PositiveInfinity;
    var where = 0.0;
    for (var i = 0; i < samples.Count - 1; i++)
    {
        var a = samples[i];
        var b = samples[i + 1];
        var ab = new[] { b[0] - a[0], b[1] - a[1], b[2] - a[2] };
        var length2 = ab[0] * ab[0] + ab[1] * ab[1] + ab[2] * ab[2];
        if (length2 == 0) length2 = 1e-30;
        var t = Math.Max(0.0, Math.Min(1.0, ((point[0] - a[0]) * ab[0] + (point[1] - a[1]) * ab[1] + (point[2] - a[2]) * ab[2]) / length2));
        var d = Dist(point, new[] { a[0] + t * ab[0], a[1] + t * ab[1], a[2] + t * ab[2] });
        if (d < best) { best = d; where = (i + t) / (samples.Count - 1); }
    }
    return (best, where);
}
List<double[]> Samples(System.Text.Json.Nodes.JsonNode edge) => edge["samples_by_arc_length"].AsArray().Select(p => Pt(p)).ToList();
bool Within(List<double> distances) => distances != null && distances.Max() <= ProbeTolMm;
Dictionary<string, object> MeasureOne(string name, Feature feature, System.Text.Json.Nodes.JsonObject capNow,
    System.Text.Json.Nodes.JsonObject capBefore, System.Text.Json.Nodes.JsonObject parentNow)
{
    if (name == "P0" || name == "P1" || name == "P2")
    {
        var role = name == "P2" ? "strip" : "upper";
        var now = Row(capNow, "cap_faces", role);
        if (now == null) return new Dictionary<string, object> { ["geometry"] = "the new cap has no " + role };
        var onNew = ProbeDistances(feature, PointsOf(now));
        if (onNew == null) return new Dictionary<string, object> { ["geometry"] = "the probe has no faces" };
        var then = capBefore == null ? null : Row(capBefore, "cap_faces", role);
        var onOld = then == null ? null : ProbeDistances(feature, PointsOf(then));
        var rec = new Dictionary<string, object>
            { ["new_points_mm"] = onNew, ["old_points_mm"] = onOld, ["on_new"] = Within(onNew), ["on_old"] = Within(onOld) };
        var lower = role == "upper" ? Row(capNow, "cap_faces", "lower") : null;
        if (lower != null)
        {
            // R-x: an upper-skin probe that follows the swapped IDs lands on the new lower skin.
            var onLower = ProbeDistances(feature, PointsOf(lower));
            rec["new_lower_points_mm"] = onLower;
            rec["on_new_lower"] = Within(onLower);
        }
        return rec;
    }
    if (name == "P5")
    {
        var role = ParentRole(parentNow);
        var onNew = ProbeDistances(feature, PointsOf(Row(parentNow, "parent_faces", role)));
        if (onNew == null) return new Dictionary<string, object> { ["geometry"] = "the probe has no faces" };
        return new Dictionary<string, object> { ["parent_role"] = role, ["new_points_mm"] = onNew, ["on_new"] = Within(onNew), ["on_old"] = false };
    }
    if (name == "P3")
    {
        var point = RefPointMm(feature);
        var target = Row(capNow, "cap_edges", "strip_upper");
        if (target == null) return new Dictionary<string, object> { ["point_mm"] = point, ["geometry"] = "the new cap has no strip_upper edge" };
        var onNew = EdgeJudge(point, target);
        var old = capBefore == null ? null : Row(capBefore, "cap_edges", "strip_upper");
        var onOld = old == null ? null : EdgeJudge(point, old);
        return new Dictionary<string, object>
            { ["point_mm"] = point, ["new_edge"] = onNew, ["old_edge"] = onOld, ["on_new"] = onNew["on"], ["on_old"] = onOld != null && (bool)onOld["on"] };
    }
    if (name == "P4")
    {
        var length = SketchLengthMm(feature);
        var target = (double)Row(capNow, "cap_edges", "rim")["length_mm"];
        var rec = new Dictionary<string, object> { ["length_mm"] = length, ["new_rim_length_mm"] = target, ["on_new"] = Math.Abs(length - target) <= ProbeTolMm, ["on_old"] = false };
        if (capBefore != null)
        {
            var oldLength = (double)Row(capBefore, "cap_edges", "rim")["length_mm"];
            rec["old_rim_length_mm"] = oldLength;
            rec["on_old"] = Math.Abs(length - oldLength) <= ProbeTolMm;
        }
        return rec;
    }
    if (name == "P6")
    {
        var centre = probeSetup.TryGetValue("P6", out var setup) && setup.TryGetValue("centre_mm", out var c) && c is double[] given ? given : ProbeCentreMm(parent);
        var hole = Hole(centre);
        return new Dictionary<string, object> { ["hole"] = hole, ["on_new"] = (int)hole["faces"] > 0, ["on_old"] = false };
    }
    return new Dictionary<string, object>();
}
// Error state first, by its swFeatureError_e name (the enum has no general "dangling" code: names with
// Dangling, Missing or Reference read as dangling, others as error); a warning keeps the geometric verdict.
string Status(Dictionary<string, object> row)
{
    var given = row.TryGetValue("status", out var s) ? s as string : null;
    if (given == "gone" || given == "not made") return given;
    var code = row.TryGetValue("error", out var e) && e is int c ? c : 0;
    var warning = row.TryGetValue("warning", out var w) && w is bool b && b;
    var errorName = code != 0 ? ErrorName(code) : null;
    if (code != 0 && !warning)
    {
        var dangling = errorName.Contains("Dangling") || errorName.Contains("Missing") || errorName.Contains("Reference");
        return (dangling ? "dangling (" : "error (") + errorName + ")";
    }
    var suffix = code != 0 ? " with warning (" + errorName + ")" : "";
    if (row.ContainsKey("measure_failed") || !row.ContainsKey("on_new")) return "rebuilt, not measured" + suffix;
    var onNew = (bool)row["on_new"];
    var onOld = row.TryGetValue("on_old", out var o) && o is bool ob && ob;
    var onLower = row.TryGetValue("on_new_lower", out var l) && l is bool lb && lb;
    if (onNew && !onOld) return "pass" + suffix;
    if (onOld && !onNew) return "stale" + suffix;
    if (onNew && onOld) return "pass (cannot tell caps apart)" + suffix;
    if (onLower) return "on the new lower skin" + suffix;
    return "off both" + suffix;
}
Dictionary<string, object> Measure(System.Text.Json.Nodes.JsonObject capNow, System.Text.Json.Nodes.JsonObject capBefore,
    System.Text.Json.Nodes.JsonObject parentNow)
{
    var o = new Dictionary<string, object>();
    foreach (var name in new[] { "P0", "P1", "P2", "P3", "P4", "P5", "P6" })
    {
        if (!probeSetup.TryGetValue(name, out var setup)) continue;
        var row = new Dictionary<string, object>();
        o[name] = row;
        if (setup.TryGetValue("made", out var made) && made is bool m && !m) { row["status"] = "not made"; continue; }
        var feature = Named(work, name);
        if (feature == null) { row["status"] = "gone"; continue; }
        var code = feature.GetErrorCode2(out var warning);
        row["error"] = code;
        row["error_name"] = code != 0 ? ErrorName(code) : null;
        row["warning"] = warning;
        row["rolled_back"] = feature.IsRolledBack();
        try
        {
            foreach (var kv in MeasureOne(name, feature, capNow, capBefore, parentNow)) row[kv.Key] = kv.Value;
        }
        catch (Exception e) { row["measure_failed"] = e.GetType().Name + ": " + e.Message; }
        row["status"] = Status(row);
    }
    return o;
}
object After(System.Text.Json.Nodes.JsonObject capNow, System.Text.Json.Nodes.JsonObject capBefore, System.Text.Json.Nodes.JsonObject parentNow) =>
    new Dictionary<string, object>
    {
        ["features"] = FeatureRows(work), ["whats_wrong"] = WhatsWrong(work), ["bodies"] = BodyCounts(work),
        ["solid_volume_mm3"] = SolidVolumeMm3(), ["probes"] = Measure(capNow, capBefore, parentNow),
    };

// ---------------------------------------------------------------- replacing
// Roll back to just after the later of the features to be swapped when any of them has no faces or
// faces on the solid (the knit has taken its body), so their own sheet faces can be read and re-stamped.
Dictionary<string, object> RollBackFor(string[] names)
{
    var solidNames = new HashSet<string>(Bodies(work, SolidBody).Select(b => b.Name));
    var rec = new Dictionary<string, object> { ["rolled_back"] = false };
    var needed = false;
    foreach (var name in names)
    {
        var faces = FacesOf(Named(work, name).GetFaces());
        var onSolid = faces.Any(f => solidNames.Contains(((Body2)f.GetBody()).Name));
        rec[name] = new Dictionary<string, object> { ["faces"] = faces.Count, ["on_solid"] = onSolid };
        needed |= faces.Count == 0 || onSolid;
    }
    if (!needed) return rec;
    var order = Features(work).Select(f => f.Name).ToList();
    var target = names.OrderBy(n => order.IndexOf(n)).Last();
    var ok = Timed("EditRollback", () => work.FeatureManager.EditRollback((int)swMoveRollbackBarTo_e.swMoveRollbackBarToAfterFeature, target));
    var knit = Named(work, "tip_knit");
    rec["rolled_back"] = true;
    rec["after_feature"] = target;
    rec["EditRollback"] = ok;
    rec["tip_knit_is_rolled_back"] = knit?.IsRolledBack();
    if (knit != null && !knit.IsRolledBack()) throw Stop("EditRollback(AfterFeature, " + target + ") left tip_knit active");
    foreach (var name in names)
        if (FacesOf(Named(work, name).GetFaces()).Count == 0) throw Stop(name + " has no faces even after rolling back to after " + target);
    return rec;
}
Dictionary<string, object> RollForward()
{
    var ok = Timed("EditRollback", () => work.FeatureManager.EditRollback((int)swMoveRollbackBarTo_e.swMoveRollbackBarToEnd, ""));
    var last = Features(work).Last();
    var rec = new Dictionary<string, object> { ["EditRollback_end"] = ok, ["last_feature"] = last.Name, ["last_rolled_back"] = last.IsRolledBack() };
    // GOTCHAS 57: EditRollback can answer True and move nothing; trust IsRolledBack.
    if (last.IsRolledBack()) throw Stop("rolling forward left " + last.Name + " rolled back");
    return rec;
}
// The bodies a feature's face IDs may legitimately be on: its own body, the knit solid (and P6's cut of it),
// and the probe sheets made from its faces (P0, P1, P2 from the cap; P5 from the parent).
HashSet<string> DerivedBodies(string featureName)
{
    var set = new HashSet<string>(Bodies(work, SolidBody).Select(b => b.Name));
    var probes = featureName == "tip_cap" ? new[] { "P0", "P1", "P2" } : new[] { "P5" };
    foreach (var name in new[] { featureName }.Concat(probes))
    {
        var feature = Named(work, name);
        if (feature == null) continue;
        foreach (var face in FacesOf(feature.GetFaces())) set.Add(((Body2)face.GetBody()).Name);
    }
    return set;
}
// Read the old feature's IDs and put back any missing, under the same rule as Stamp.
Dictionary<string, object> Restamp(string featureName, System.Text.Json.Nodes.JsonObject c, string list)
{
    var faces = FacesOf(Named(work, featureName).GetFaces());
    var allowed = DerivedBodies(featureName);
    var read = ReadIds(faces, c, list);
    var done = new Dictionary<string, object>();
    foreach (var row in Rows(c, list))
    {
        var role = (string)row["role"];
        var id = (int)row["face_id"];
        var got = ((Dictionary<string, object>)read[role])["id"];
        if (got is int have && have == id) { done[role] = new Dictionary<string, object> { ["action"] = "present", ["holders"] = HoldersRow(work, id) }; continue; }
        var what = featureName + " old " + role;
        var (face, _) = PickFace(faces, PointsOf(row), what);
        var holdersBefore = CheckStampable(faces, face, id, work, allowed, what);
        face.SetFaceId(id);
        done[role] = new Dictionary<string, object>
            { ["action"] = "re-stamped (was " + (got ?? "none") + ")", ["holders_before"] = holdersBefore, ["holders_after"] = HoldersRow(work, id) };
    }
    return new Dictionary<string, object>
        { ["allowed_bodies"] = allowed.Select(b => (object)b).ToList(), ["before"] = read, ["restamp"] = done, ["after"] = ReadIds(faces, c, list) };
}
// SetBody2 on tip_cap (and, with withParent, on tip_parent first), each feature re-stamped immediately
// before its own SetBody2, both before the one rebuild (run 2).
object Replace(bool applyIds, Dictionary<string, int> idsForNew, bool withParent)
{
    var rec = new Dictionary<string, object> { ["apply_user_ids"] = applyIds, ["ids_for_new_cap"] = idsForNew == null ? "the sidecar's" : (object)idsForNew };
    var capRec = new Dictionary<string, object>();
    rec["new_body"] = capRec;
    // R-e:R-0: cap A's own cap.step is still open as the base document, so the swap body comes from the
    // staged copy <case>-cap-swap.step (same bytes, sha-checked against cap.step, its own document title).
    var swapAlias = baseIsCap && CaseName(capNew) == CaseName(capA) ? "cap-swap.step" : null;
    capRec["staged_as"] = swapAlias ?? "cap.step";
    // Every cap and parent ID, and which bodies hold it, at each stage: the propagation is itself a finding.
    var watched = SidecarIds(capA, "cap_faces").Concat(SidecarIds(capNew, "cap_faces")).Concat(SidecarIds(parent, "parent_faces"))
        .Concat(SidecarIds(parentNew, "parent_faces")).Distinct().ToList();
    var census = new Dictionary<string, object>();
    rec["id_census"] = census;
    census["start"] = Census(work, watched);
    var capAllowed = DerivedBodies("tip_cap");
    var parentAllowed = withParent ? DerivedBodies("tip_parent") : null;
    rec["allowed_bodies_tip_cap"] = capAllowed.Select(b => (object)b).ToList();
    var (capSide, newCap) = BodyFromStep(capNew, "cap.step", "cap_faces", idsForNew, capAllowed, capRec, swapAlias);
    ModelDoc2 parentSide = null;
    try
    {
        Body2 newParent = null;
        if (withParent)
        {
            var parentRec = new Dictionary<string, object>();
            rec["new_parent_body"] = parentRec;
            rec["allowed_bodies_tip_parent"] = parentAllowed.Select(b => (object)b).ToList();
            (parentSide, newParent) = BodyFromStep(parentNew, "parent_open.step", "parent_faces", null, parentAllowed, parentRec);
        }
        Activate(work);
        var rollback = RollBackFor(withParent ? new[] { "tip_parent", "tip_cap" } : new[] { "tip_cap" });
        rec["rollback"] = rollback;
        census["after_rollback"] = Census(work, watched);
        Persist();
        if (withParent)
        {
            rec["tip_parent_ids"] = Restamp("tip_parent", parent, "parent_faces");
            census["before_setbody2_tip_parent"] = Census(work, watched);
            var parentFeature = Named(work, "tip_parent");
            rec["SetBody2_tip_parent"] = Timed("SetBody2", () => parentFeature.SetBody2(newParent, applyIds));
            census["after_setbody2_tip_parent"] = Census(work, watched);
            Persist();
        }
        rec["tip_cap_ids"] = Restamp("tip_cap", capA, "cap_faces");
        census["before_setbody2_tip_cap"] = Census(work, watched);
        var capFeature = Named(work, "tip_cap");
        rec["SetBody2"] = Timed("SetBody2", () => capFeature.SetBody2(newCap, applyIds));
        census["after_setbody2_tip_cap"] = Census(work, watched);
        rec["ids_model_after_setbody2"] = ModelIds(work);
        Persist();
        if ((bool)rollback["rolled_back"]) rec["roll_forward"] = RollForward();
        rec["ForceRebuild3"] = Timed("ForceRebuild3", () => work.ForceRebuild3(false));
        rec["ids_model_after_rebuild"] = ModelIds(work);
        census["after_rebuild"] = Census(work, watched);
        rec["tip_cap_ids_after_rebuild"] = CapFeatureIds(capNew);
        return rec;
    }
    finally
    {
        CloseOwned(capSide);
        if (parentSide != null) CloseOwned(parentSide);
        Activate(work);
    }
}
Dictionary<string, object> Summary()
{
    var o = new Dictionary<string, object> { ["arrangement"] = res["arrangement"], ["base"] = res["base"] };
    if (res.TryGetValue("replace", out var r) && r is Dictionary<string, object> replace)
    {
        o["SetBody2"] = replace.TryGetValue("SetBody2", out var v) ? v : null;
        if (replace.ContainsKey("SetBody2_tip_parent")) o["SetBody2_tip_parent"] = replace["SetBody2_tip_parent"];
    }
    if (res.TryGetValue("after", out var a) && a is Dictionary<string, object> after)
    {
        o["bodies"] = after["bodies"];
        o["probes"] = ((Dictionary<string, object>)after["probes"]).ToDictionary(k => k.Key,
            k => ((Dictionary<string, object>)k.Value).TryGetValue("status", out var s) ? s : null);
    }
    return o;
}
// ===== end measure.cs =====
