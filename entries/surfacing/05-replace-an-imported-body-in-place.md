---
schema: 2
id: surfacing-05-replace-an-imported-body-in-place
title: Replace the body of an imported surface feature in place, so the features built on its faces follow
answers: "How do I swap the body inside an imported or CreateFeatureFromBody3 surface feature for a new one from code, so offset surfaces, sketches and the knit built on its faces follow the new geometry instead of breaking?"
keywords: [SetBody2, ApplyUserIds, SetFaceId, GetFaceId, face ID, user face ID, CreateFeatureFromBody3, Copy2, PreserveFaceIDs, replace body, swap body, replace imported body, update imported geometry, RefSurface, Surface-Imported, child features, dangling, re-attach, knit, SewRefSurface, OffsetRefSurface, EditRollback, delete and re-insert, wing tip cap]
api: [IFeature.SetBody2, IFace2.SetFaceId, IFace2.GetFaceId, IPartDoc.CreateFeatureFromBody3, IBody2.Copy2, ISldWorks.LoadFile4, ISldWorks.GetImportFileData, IFeatureManager.EditRollback, IFeature.IsRolledBack, IModelDoc2.ForceRebuild3, IModelDocExtension.DeleteSelection2]
language: [csharp-standalone]
status: verified
verified_on: SolidWorks 2026 SP1.1 (34.1.1), C# snippets compiled and run in the SW-Agent worker, 2026-12-01
majors: [34]
evidence: [2026-12-01-surfacing-05-replace-an-imported-body-in-place-csharp-standalone-34, 2026-12-01-surfacing-05-replace-an-imported-body-in-place-csharp-standalone-34-stamp]
recipe_status: null
recipe_evidence: []
superseded_by: null
---

# Replace the body of an imported surface feature in place, so the features built on its faces follow

## What this is for

A body made outside SolidWorks (here a wing-tip cap surface, recomputed every time
the design changes) sits in a part as an imported surface feature, is knitted to
a parent surface into a solid, and later features are built on its faces and
edges. When the outside geometry changes, deleting the feature and inserting the
new body under the same name loses every one of those later features (below,
arrangement R-d). `IFeature.SetBody2` swaps the body **inside** the existing
feature instead, and user face IDs (`IFace2.SetFaceId`) tell SolidWorks which new
face takes over from which old one. This entry is what that did on SolidWorks
2026 SP1.1, measured feature by feature.

## The calls

All excerpts are copied from the C# that ran (compiled, early-bound, in
SW-Agent's worker process, one STA thread); `sw` is the `ISldWorks`, `work` the
part's `IModelDoc2`. Helpers that only log or time a call (`Timed`) are left
as they were. Lengths are **metres**, as everywhere in the API. The full code is
in [`code/csharp/replace-imported-body/`](../../code/csharp/replace-imported-body/common.cs):
each call ran `common.cs`, then `measure.cs`, then one arrangement file
(`21-R-0.cs` … `29-run2.cs`), joined into the body of one SW-Agent snippet. Much
of it is the test harness (sidecar files of face points, probes, measuring);
the excerpts below are the SolidWorks part.

**1. Load the new geometry and copy its body, keeping face IDs.** The STEP is
loaded into a side document with `ISldWorks.LoadFile4`, passing the
`ImportStepData` from `ISldWorks.GetImportFileData` (with 3D Interconnect off, see
[GOTCHAS §131](../../gotchas/131-with-3d-interconnect-on-a-step-opens-as-a-linked.md)):

```csharp
var original = ImportOptionsOff();
try
{
    object data = null;
    if (mode == "file")
    {
        data = Timed("GetImportFileData", () => sw.GetImportFileData(path));
        if (data is ImportStepData step) step.MapConfigurationData = false;
    }
    // ...
    doc = Timed("LoadFile4", () => (object)sw.LoadFile4(path, "r", data, ref err)) as ModelDoc2;
    // ...
}
finally
{
    ImportOptionsRestore(original);
}
```

`ImportOptionsOff` reads `swMultiCAD_Enable3DInterconnect` and
`swImportAutoRunImportDiagnostics` with `GetUserPreferenceToggle`, keeps the
originals, and turns both off; `ImportOptionsRestore` sets the originals back
and reads them back:

```csharp
foreach (var t in authorisedToggles) sw.SetUserPreferenceToggle((int)t, false);
// ... and in ImportOptionsRestore:
if (original.TryGetValue(t.ToString(), out var value)) sw.SetUserPreferenceToggle((int)t, value);
```

The side document's one sheet body is copied with `IBody2.Copy2(PreserveFaceIDs: true)`
and each face of the **copy** is stamped with `IFace2.SetFaceId` (the face is
picked by closest-point distance to known interior points; that matching is
application code and not shown):

```csharp
var copy = Timed("Copy2", () => sheets[0].Copy2(true)) as Body2 ?? throw new InvalidOperationException("Copy2 returned nothing");
// ... for each face role: pick the face, check the ID is free (see below), then
var before = face.GetFaceId();
face.SetFaceId(target);
```

**2. Insert it the first time** with `IPartDoc.CreateFeatureFromBody3`
(`MakeRefSurface` true, `Options` 1 = `swCreateFeatureBodyCheck`). It made a
`RefSurface` feature named `Surface-Imported<n>`, error code 0, and the stamped
IDs read back on the feature's faces:

```csharp
var options = (int)swCreateFeatureBodyOpts_e.swCreateFeatureBodyCheck;
var feature = Timed("CreateFeatureFromBody3", () => ((PartDoc)work).CreateFeatureFromBody3(copy, true, options)) as Feature;
```

The side document is then closed unsaved, by its title:

```csharp
var title = doc.GetTitle();
TimedVoid("CloseDoc", () => sw.CloseDoc(title));
```

Two such sheets were knitted to one solid with
`InsertSewRefSurface(true, true, false, 1e-7, 1e-7)`.

**3. Replace.** Load the new body as in step 1 (copy, stamp the **same** ID on
each new face as on its old counterpart). Roll the tree back to just after the
feature being replaced, so its own sheet faces can be read (after the knit,
`IFeature.GetFaces` on it returned faces of the knit solid); put back any ID the
old faces have lost; call `SetBody2`; roll forward; rebuild:

```csharp
var ok = Timed("EditRollback", () => work.FeatureManager.EditRollback((int)swMoveRollbackBarTo_e.swMoveRollbackBarToAfterFeature, target));
// ... the knit must now read IsRolledBack() == true (GOTCHAS §57)
// ... re-stamp the old feature's faces: for each role whose GetFaceId() is not the expected ID
face.SetFaceId(id);
// ...
rec["SetBody2"] = Timed("SetBody2", () => capFeature.SetBody2(newCap, applyIds));
// ...
var ok = Timed("EditRollback", () => work.FeatureManager.EditRollback((int)swMoveRollbackBarTo_e.swMoveRollbackBarToEnd, ""));
// ... the last feature must read IsRolledBack() == false
rec["ForceRebuild3"] = Timed("ForceRebuild3", () => work.ForceRebuild3(false));
```

`IFeature.SetBody2(BodyIn, ApplyUserIds)` returns a bool. `BodyIn` is the
`Copy2` copy; in every run the side document it was copied from was still open
when the copy was used (`SetBody2` or `CreateFeatureFromBody3`) and was closed
afterwards. Whether the copy outlives its document was not tested.

## Why it is not obvious

- **The help contradicts itself, and the permissive half held.** Its remarks say
  `SetBody2` "replaces the base body or ref-surface body if you created either
  of these features from imported geometry", and also that it returns false
  "if this feature is not the base feature or the body is not an imported body".
  The cap was the **second** `CreateFeatureFromBody3` feature of the part, not
  the base feature, and `SetBody2` returned true and did the swap every time.
  It also returned true on a STEP-imported base `RefSurface` (`Surface-Imported1`
  from `LoadFile4`).
- **Face IDs are what maps faces, and only faces.** With the upper and lower IDs
  swapped on the new body (R-x), the offset surfaces made from the old upper
  face moved onto the new **lower** face, without an error. Edges are not
  mapped by face IDs: in R-x the reference point was 0.195 mm off its intended
  edge's midpoint on cap B (7.8 mm off cap A's), and the 3D sketch converted a
  1.96 mm edge instead of the 62.01 mm rim, both without an error. References to edges held in the
  other arrangements only because the new body had the same topology and face
  order.
- **Without `ApplyUserIds` the swap still succeeds**, and every child on the
  swapped faces breaks (R-b): offset surfaces and the reference point report
  `swFeatureErrorUnknown` (1), the edge sketch goes stale with warning 51
  (`swSketchErrorExtRefFail`) and keeps the old geometry. `SetBody2` still
  returned true.
- **Face IDs do not survive save, close and reopen**, so they must be stamped on
  the old faces again right before every `SetBody2`, from your own record of
  which face is which ([GOTCHAS §128](../../gotchas/128-a-face-id-set-with-setfaceid-does-not-survive.md)).
  They did survive `ForceRebuild3` in the same session, although the help says
  IDs "are removed whenever the document is rebuilt".
- **SolidWorks copies a stamped ID onto bodies made from that face** (the knit
  solid, and each distance-0 offset surface of the face), so "this ID is on
  exactly one face of the model" is false once children exist; a uniqueness
  check written that way stopped the first attempt
  ([GOTCHAS §129](../../gotchas/129-solidworks-copies-a-stamped-face-id-onto-the.md)).
- **Delete and re-insert is far worse** (R-d): deleting the knit and the cap with
  `DeleteSelection2(0)` (neither `swDelete_Children` nor `swDelete_Absorbed`)
  removed the offset surfaces made from the cap's faces and the reference point
  on its edge from the tree, and left the edge sketch stale (warning 51). Same
  family as [GOTCHAS §67](../../gotchas/067-deleting-a-surface-loft-deletes-the-caps-built.md).

## What happened, arrangement by arrangement

Test geometry: a three-face cap sheet (upper skin, lower skin, a narrow strip)
knitted to a three-face parent sheet into one solid. Seven probe features: P0 a
distance-0 offset surface (`InsertOffsetSurface(0.0, false)`) of the cap's upper
face, made before the knit; P1 and P2 the same of the cap's upper face and strip,
made after the knit; P3 a reference point at 50 % along a cap edge; P4 a 3D
sketch with a cap edge converted (`SketchUseEdge3(false, false)`); P5 an offset
of a parent face; P6 a cut-extrude through all both ways from a circle sketched
on the Top plane (the control, which references no cap entity). Cap A is the
original, cap B a different cap of the same topology (rim 62.01 mm against
54.77 mm). "pass" means the probe rebuilt without error **and** sits on cap B's
geometry within 1e-3 mm and not on cap A's.

| Arrangement | `SetBody2` | Solids | P0 | P1 | P2 | P3 | P4 | P5 | P6 |
| --- | --- | ---: | --- | --- | --- | --- | --- | --- | --- |
| R-0: a fresh copy of cap A, same IDs, `ApplyUserIds` true | true | 1 | pass | pass | pass | pass | pass | pass | pass |
| R-a: cap B, same IDs, `ApplyUserIds` true | true | 1 | pass | pass | pass | pass | pass | pass | pass |
| R-b: as R-a, `ApplyUserIds` false | true | 1 | error 1 | error 1 | error 1 | error 1 | stale, warning 51 | pass | pass |
| R-x: as R-a, upper and lower IDs swapped | true | 1 | on the new lower face | on the new lower face | pass | not on the intended edge (0.195 mm off) | a 1.96 mm edge, not the rim | pass | pass |
| R-c: save a copy, reopen it, re-stamp, then as R-a | true | 1 | pass | pass | pass | pass | pass | pass | pass |
| R-d: delete knit and cap, re-insert cap B and knit at the rollback | not called | 1 | gone | gone | gone | gone | stale, warning 51 | pass | pass |
| Run 2: a STEP-imported parent and its cap both replaced by a different topology (no strip) | true, true | 1 | pass | pass | error 1 | error 1 | pass | pass | pass |

Run 2 is the topology change: the new cap has no strip face, so P2 (on the strip)
and P3 (on an edge of the strip) have nothing to map to, and they **report** an
error rather than landing somewhere wrong. What's Wrong listed exactly those two.

## What it does not do

- **Edges.** Only face IDs exist for this (`IEdge.SetId` is documented as "not
  saved with the document" and was not tried). Anything referencing an edge of
  the swapped body holds only while the new body's topology and face order
  match the old one's; R-x shows it can then land on the wrong edge silently.
- **Persistence.** IDs are lost on save and reopen, so the application must keep
  its own record of which face is which (here, interior points of each face) and
  re-stamp from it. `SetBody2` after a reopen **without** re-stamping was not
  run; R-b (no ID mapping at all) is what it would be expected to look like.
- **Open questions.** Whether `SetBody2` needs the rollback (every run rolled
  back to just after the feature first, to read its own sheet faces; a call at
  the end of the tree was not tried). Whether IDs survive a plain `Save3` of the
  same document rather than a `SaveAs3` copy reopened (only the copy was tested).
  Whether it works on a 3D Interconnect (`MBimport`) feature (never tried).
  Each needs one more run of the same arrangement.
- Only one machine, one SolidWorks revision (34.1.1), one geometry family.

## Evidence

SolidWorks 2026 SP1.1 (revision 34.1.1), Windows, 2026-12-01; C# compiled and run
in SW-Agent's worker (bridge 0.1.0+9c8dfb0), each arrangement built from
scratch. R-0 to R-d: a new part, the two sheets loaded with `LoadFile4`
(2.2-5.6 s each, every call returned), copied, stamped, inserted with
`CreateFeatureFromBody3` (`RefSurface`, error 0) and knitted (`SewRefSurface`,
error 0, 1 solid, What's Wrong empty). Run 2: the parent STEP's own `LoadFile4`
document was the part, its `Surface-Imported1` (`RefSurface`) the parent, and
the cap went in through `CreateFeatureFromBody3` as before. Observed:

- `SetBody2` returned **true** in R-0, R-a, R-b, R-x, R-c and twice in run 2
  (once on the imported base `RefSurface`, once on the cap); each call took
  0.15-0.35 s. Afterwards `ForceRebuild3(false)` returned true and the part had one
  solid. Volumes: 754,464.29 mm³ with cap A (R-0), 757,803.31 mm³ with cap B
  (R-a, R-b, R-x, R-c, R-d), 720,652.41 mm³ in run 2.
- The probe results are the table above. In R-a, the IDs stamped on cap B
  read back on the feature after `SetBody2`, and after the rebuild sat again on
  the knit solid and on P0, P1 (upper) and P2 (strip).
- R-c: before the save, the knit solid's faces and the offset sheets held the
  IDs; the copy was saved with `IModelDocExtension.SaveAs3` (`swSaveAsOptions_Silent |
  swSaveAsOptions_Copy`, errors 0, warnings 0) and reopened with `OpenDoc6`: **every** face of the solid
  and of the four offset sheets read `GetFaceId` 0. The cap's old faces were
  re-stamped (each "was 0") and R-a then passed in full.
- R-d: `DeleteSelection2(0)` returned true for the knit and for the cap; after
  the knit's deletion P1, P2, P3, P5 and P6 read error 1 and P4 warning 51; after
  the cap's, P0-P3 were no longer in the tree. Cap B and a new knit inserted at
  the rollback (`EditRollback(4, <parent feature>)`, the next feature read
  `IsRolledBack` true) rebuilt to one solid; P5 and P6 then passed.
- An earlier run the same morning (the build alone, then R-0 stopped by the
  application's own uniqueness check before `SetBody2`) recorded the ID
  propagation first: after the knit and the probes, ID 7101 was on 3 faces (one
  each of the knit solid, P0 and P1). `CreateFeatureFromBody3` kept the IDs stamped on a
  `Copy2(true)` copy, and they survived an in-session `ForceRebuild3`.

## See also

- [surfacing/04 — Cap a refused loft into a solid](04-cap-a-refused-loft-into-a-solid.md) — knitting sheets into a solid
- [files/01 — Batch-convert STEP](../files/01-batch-convert-step.md) — `LoadFile4`, and why not `OpenDoc6`
- [curves/04 — Reload a curve in place](../curves/04-reload-curve-in-place.md) — the same idea for curves: change the geometry, keep the feature
- [curves/12 — Roll the tree back before reloading](../curves/12-roll-the-tree-back-before-reloading.md)
- [connect/12 — Read the API help offline](../connect/12-read-the-api-help-offline.md) — where the remarks quoted here were read
- [GOTCHAS §57, §61, §67, §128, §129, §130, §131, §132](../../GOTCHAS.md)
