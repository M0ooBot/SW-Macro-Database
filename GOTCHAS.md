# Gotchas

Things that cost somebody an afternoon. Read this before writing a new macro.

## 1. The unversioned ProgID can point at the wrong SolidWorks

`GetObject(, "SldWorks.Application")` failed with error **429, ActiveX
component can't create object**, on a machine with SolidWorks visibly open.

It was not a permissions problem and not a sandboxing problem. Several major
versions were installed, and the registry looked like this:

| ProgID | CLSID | Version |
|---|---|---|
| `SldWorks.Application` | `{afbec3b2-…}` | 32 (SW 2024) |
| `SldWorks.Application.32` | `{afbec3b2-…}` | 32 (SW 2024) |
| `SldWorks.Application.34` | `{666aaee2-…}` | 34 (SW 2026) |

The unversioned ProgID resolved to the 2024 class id, so the Running Object
Table lookup searched for a class that was not running, while the live 2026
session sat registered under the other one.

**Two fixes, both in this repo.** Ask the registry which
`SldWorks.Application.*` ProgIDs exist and try them newest first, or skip
ProgIDs entirely and walk the Running Object Table matching on the moniker
name `SolidWorks_PID_<pid>`, which is the same across versions. See
[connect/01](entries/connect/01-attach-from-vbscript.md) and
[connect/02](entries/connect/02-attach-from-python.md).

**The general lesson:** a COM failure that looks like an environment or
elevation problem can just be a ProgID resolving to the wrong install.

**It happens in the other direction too.** On a machine with 2024, 2025 and
2026 installed and only 2024 running, the unversioned ProgID resolved to the
**2026** class id (`{666aaee2-…}`, the same as `SldWorks.Application.34`).
From PowerShell, `[Marshal]::GetActiveObject("SldWorks.Application")` failed
with **`0x800401E3 MK_E_UNAVAILABLE`**, "Operation unavailable", while
`GetActiveObject("SldWorks.Application.32")` attached. Whichever version
registered last wins the unversioned name; do not assume it is the newest or
the oldest. The ROT moniker attached on the first try.

One attempt with `.32` failed earlier in the same session, before it later
worked, and its error message came back empty, so why it failed is not known.
SolidWorks 2024 SP5 (32.5.0), 2026-10-01.

It moves: on the same machine on 2026-11-03 the unversioned
`SldWorks.Application` named `{666aaee2-…}`, the 2026 class, with `.32`
`{afbec3b2-…}` and `.33` `{6af263bb-…}` (registry read, Plane-Builder probe run
`pv1_facts-20261103-034206`). The table above is a snapshot, not a constant.

## 2. The API is in metres, always

The file format takes a `mm` suffix and honours it. The API does not take
units at all: everything is metres, whatever the document is set to.

Recording the import dialog proved both halves at once. A file written as
`-50.000000mm` came back as:

```vb
boolstatus = Part.InsertCurveFilePoint(0, 0, -0.05)
```

Radians for angles, on the same principle. See
[sketches/05](entries/sketches/05-units-and-number-format.md).

## 3. `InsertCurveFile` is on the document, not the feature manager

Calling it on `IFeatureManager` raises **error 438, object doesn't support
this property or method**, which reads like the method does not exist. It
does. It is on `IModelDoc2`.

From pywin32 the same mistake is `AttributeError: <unknown>.InsertCurveFile`,
and `GetIDsOfNames` on `IFeatureManager` refuses the name; on `IModelDoc2` it
returned True and made one `CurveInFile`. SolidWorks 2026 (34.0.0),
Plane-Builder probe run `pv1_facts-20261103-034206`.

## 4. A bare `None` is a type mismatch for an absent COM object

`ModifyDefinition(data, doc, component)` takes a component, which a part does
not have. In Python, passing `None` fails. It needs a typed null:

```python
VARIANT(pythoncom.VT_DISPATCH, None)
```

`GetObjectByPersistReference3` has the same shape of problem in the other
direction: an out parameter that must be supplied as a by-reference integer,
`VARIANT(pythoncom.VT_BYREF | pythoncom.VT_I4, 0)`. Both are silent until they
are not. See [connect/02](entries/connect/02-attach-from-python.md).

## 5. In late-bound COM, a zero-argument method is a property get

In Python with `win32com.client.dynamic`, `RevisionNumber` comes back as a
string just by attribute access, and `ActiveDoc` comes back as a document.
*Invoking* either raises "Member not found". Testing `callable()` does not save
you, because a member returning a document is itself callable.

The rule that works: call only members that take arguments.

```python
def call(obj, name, *args):
    member = getattr(obj, name)
    return member(*args) if args else member
```

**It has an exception.** A zero-argument member that *returns nothing* is not
invoked by attribute access: `IAssemblyDoc.FixComponent` came back as a Python
`method` object and never ran. Called with parentheses, `asm.FixComponent()`,
it ran and worked. So does a member returning an **array**: `IBody2.GetEdges`
and `IFace2.GetTessTriangles` both come back as uncalled methods. See §31 for
the first case and **§55 for the rule that covers all of them**.

## 6. The Running Object Table hands back an `IUnknown`

Late binding cannot ask it for type information until it has been asked for
its `IDispatch` face:

```python
_dynamic.Dispatch(raw.QueryInterface(pythoncom.IID_IDispatch))
```

## 7. `Marshal.GetActiveObject` does not exist on modern .NET

It was dropped after .NET Framework. On .NET 8 you P/Invoke `GetActiveObject`
from `oleaut32.dll` yourself, or walk the Running Object Table via
`GetRunningObjectTable` and `CreateBindCtx` from `ole32.dll`. Both are in
[`code/csharp/ComActivation.cs`](code/csharp/ComActivation.cs).

## 8. SolidWorks quietly renames on collision

Set `feature.Name = "S9"` when an `S9` already exists and you get `S91` or
similar, with no error. A record holding a name that does not exist is a
silent failure. On SolidWorks 2026 (34.0.0) the rename was simply dropped: a
curve renamed to a name another curve held kept its **default** name,
`Curve8`, again with no error, and `FeatureByName` still found the other one
(Plane-Builder probe run `pv1_facts-20261103-034206`). **Always read the name
back:**

```python
feature.Name = new
return str(call(feature, "Name"))
```

## 9. Rebuilding per change is both slow and wrong

Update twelve curves with the rebuild live and you get a real but transient
error partway through, because mid-refresh some curves carry the old geometry
and some the new, so a surface over them genuinely does not close. Suppress,
change everything, restore, rebuild once.

**Restore the flag in a `finally`.** A document left suppressed looks fine and
silently stops updating, which is about the worst state to hand back to
someone. See [curves/08](entries/curves/08-rebuild-once-at-the-end.md).

## 10. A transform's rotation is stored by columns

`IMathTransform.ArrayData` is sixteen doubles: nine of rotation, three of
translation, then a scale. The first three are where the local X axis ends up,
the next three the local Y, the next three the local Z.

Reading them as rows transposes the rotation. This is **silent on the Front
plane**, whose transform is the identity, and wrong everywhere else. The
symptom was the Top plane reporting a normal of −Y and the Right plane −X. See
[reading/05](entries/reading/05-sketch-to-model-transform.md).

## 11. `InsertCurveFile` tells you True or False and nothing else

It does not hand back the feature it made. Diff the feature names either side
of the call. If the diff is not exactly one name, stop rather than guess.

## 12. Composite Curve reads its inputs from selection mark 1

At mark 0, `InsertCompositeCurve` returns `False` and says nothing about why.
See [curves/06](entries/curves/06-composite-curve.md).

## 13. A point-streamed curve has no file association

If you created a curve with `InsertCurveFileBegin`/`Point`/`End` rather than
from a file, it carries no path, so the 2025 Reload button has nothing to
reload from. It can still be refreshed with `LoadPointsFromFile` afterwards,
which was tested and works, but the dialog route is closed to it.

## 14. Inserting a curve does not add it to your surface

`InsertCurveFile` creates the curve and stops. Adding it to a boundary surface
or loft is still a human job. (Making a *new* loft over curves from code is
not: [features/12](entries/features/12-guided-loft.md), since 2026-09-16.
Adding a curve to a surface or loft that already exists still is.) An automatic insert therefore leaves a curve that
looks connected and is not, which is a quieter failure than a missing curve.
This is why insertion should be opt-in.

A Boundary Surface made from code is no exception. Its feature data
(`IBoundaryBossFeatureData`) lists the curves as `D1Curves` / `D2Curves`, but
36 puts of a longer or shorter array from late-bound Python were ignored, and
committing the data capped the surface (§134). Early binding, VBA and arrays from
the selection manager were not tried. Deleting the surface and inserting it
again from code with the new lists works (0.4 s), and takes anything built on
it along. SolidWorks 2026 (34.0.0), run `p10c_modify-20261103-042939`. See
[surfacing/06](entries/surfacing/06-boundary-surface-from-code.md).

## 15. Never text-merge SolidWorks binaries

Part, assembly and drawing files are opaque binaries. In git, mark them binary
and track them with LFS. Conflicts get prevented with file locks, not resolved.

**LFS is not free, and generated parts blow through it.** Writing one file per
configuration turns a 9-part folder into 315 files, and a whole library into a
few thousand. That is ordinary storage but an expensive LFS quota. A nested
`.gitattributes` in the generated folder can opt those files back out to plain
blobs while the hand-built masters above it stay in LFS.
As of 2026 the container format also cannot be parsed for references directly,
and the Document Manager API that would do it is behind a subscription licence.
The regular API is the way in. See
[reading/01](entries/reading/01-dependencies-of-a-closed-file.md).

## 16. `ReplaceReferencedDocument` needs the referencing documents closed

Check with `GetOpenDocumentByName` and ask the user to close first, rather than
failing halfway through a batch.

## 17. `check-ignore` and other verifications that read what you control

Not a SolidWorks issue, but it bites automation work generally: a verification
that reads a surface the thing under test controls is not a verification. When
checking what is committed, read the committed object, not the working tree.

## 18. `MoveToFolder` does not move anything

`IFeatureManager.MoveToFolder` returned `False` and changed nothing on
SolidWorks 2026: on a curve, on a plane, on a folder, into an empty folder and
into a full one, with and without the feature selected first, before and after
a rebuild. There is no error and no exception, only the return value.

The only call that puts features in a folder is
`InsertFeatureTreeFolder2`, and it wraps the current selection in a **new**
folder. So an arrangement is rebuilt rather than patched. This is affordable
because deleting a folder deletes only the folder: everything it held stays
where it was. See [curves/11](entries/curves/11-feature-tree-folders.md).

Still so on SolidWorks 2026 (34.0.0) on 2026-11-03: `MoveToFolder("PB Curves",
"PB_S2_extra", False)` returned `False` and the folder still held 7. Deleting the
folder and wrapping all eight again worked (Plane-Builder probe run
`pv1_facts-20261103-034206`).

## 19. A folder is two features in the tree

Walking `FirstFeature`/`GetNextFeature`, a folder appears as itself and again
as a closing tag after its contents, both typed `FtrFolder`. Nesting is the
depth between the two. Count the end tags or your contents will run on into
whatever follows the folder.

**Do not find the end tag by its name.** It is named after the folder's first,
automatic name — `Folder3___EndTag___`, whatever the folder is called now — and
after a renamed folder's part is reopened, SolidWorks reuses `Folder3` and names
the new tag `Folder3___EndTag___0`. A walk matching the `___EndTag___` suffix
(this file said to, until 2026-09-24) reads that tag as a folder opening, and
everything after it as inside. Both features answer `IFeatureFolder.GetFeatures`
with the same contents: the one that comes after its first item is the tag.
SolidWorks 2026 SP0.0.

Walk the top-level chain only. A walk that also descends into
`GetFirstSubFeature` drops absorbed features into the middle of a folder's
contents and the tags stop lining up.

## 20. `OpenDoc6` cannot open a STEP file that `LoadFile4` opens fine

On a vendor's STEP library, `ISldWorks.OpenDoc6` failed every file with error
**2097152, `swFileRequiresRepairError`**. It kept failing with import
diagnostics off, full entity check off, and several combinations of open
options. `ISldWorks.LoadFile4(path, "r", Nothing, err)` imported the same files
with `err = 0`.

`OpenDoc7` is not a way out: it rejects neutral formats before it starts.
`GetOpenDocSpec` on a `.step` returns `DocumentType = -1` and `Error = 1024`,
`swInvalidFileTypeError`. Renaming to `.stp` changes nothing.

The error number reads like the file is damaged. The files were fine.

This is about neutral formats. On native parts and assemblies `OpenDoc6` works
normally and is the call to use. See
[files/01](entries/files/01-batch-convert-step.md).

## 21. A late-bound host cannot call an API with a `ByRef Long` out-parameter

`OpenDoc6` and `LoadFile4` both take one. VBScript and PowerShell are
late-bound, cannot produce `VT_BYREF|VT_I4`, and fail with **"Type mismatch"
before the method runs** — so the failure looks like a bad argument list rather
than a host limitation, and no amount of rearranging the call fixes it.

VBA inside SolidWorks works, because it is in-process. C# compiled against the
interop assemblies works, because it is early-bound. Python gets there with an
explicit typed variant, `VARIANT(pythoncom.VT_BYREF | pythoncom.VT_I4, 0)`, as
in §4.

This is the reason a job may have to be a compiled exe rather than the `.vbs`
that everything else in this repo uses.

## 22. Opening an older file in a newer SolidWorks makes closing it dangerous

The version upgrade alone marks the document modified, so closing prompts
*"Save changes to ...?"* — under a **"SOLIDWORKS CAM Warning"** title, which
gives no clue what is at stake. Answering **yes rewrites the file in the new
format**, in place. For a read-only pass over someone's library that is data
loss with a friendly dialog in front of it.

`CloseAllDocuments` raises this prompt. `ISldWorks.CloseDoc(title)` discards
silently, which is what a batch wants, except that on SolidWorks 2026 with the
CAM add-in loaded, `CloseDoc` and `QuitDoc` on a changed assembly saved by 2024
both raised the add-in's Yes/No box (§100).

## 23. `ShowConfiguration2` returns False when the configuration is already active

Activating a configuration that happens to be the active one returns **False**
having done nothing wrong. In a loop over every configuration in a part, that is
exactly one false failure per part: whichever configuration the file was last
saved in.

Read the name back instead of trusting the return:

```vb
swModel.ShowConfiguration2 cfg
If swModel.ConfigurationManager.ActiveConfiguration.Name <> cfg Then
```

Same shape as §8. A SolidWorks call's return value tells you less than the state
does.

In an assembly, `ShowConfiguration2` also **marks the assembly modified** (its
`GetSaveFlag` False → True before any rebuild) and no part, and it makes every
component handle held from before stale (§108). SolidWorks 2026 (34.1.1) and
2024 SP5. See
[assemblies/13](entries/assemblies/13-assembly-configurations-from-code.md).

Two more from the same area, both silent:

- **A design table owns its configurations.** With the table still in place,
  `DeleteConfiguration2` either fails or the configuration comes back on the
  next edit. `DeleteDesignTable` first.
- **Configurations delete in a cascade.** A derived configuration goes when its
  parent does, so a pass over a name list captured up front tries to delete
  names that are already gone. Re-read `GetConfigurationNames` each pass, and
  assert on what is left before saving.

See [files/02](entries/files/02-explode-configurations.md).

## 24. `GetPartBox` is the exception to §2

The API is in metres everywhere, except that `IPartDoc.GetPartBox` takes a
boolean that decides. `GetPartBox(true)` is metres. `GetPartBox(false)` converts
to **the document's own unit system**, so the same call returns different
numbers for two parts depending on how each file was set up.

Pass `true` and convert yourself, particularly when the result is a check. A
verification that silently depends on a setting in the file being verified is
not a verification — which is §17, arriving from a different direction.

See [reading/09](entries/reading/09-bounding-box.md).

## 25. The default template can be another year's, and in inches

On a SolidWorks 2026 session, `ISldWorks.GetDocumentTemplate(1, "", 0, 0, 0)`
returned `C:\ProgramData\SolidWorks\SOLIDWORKS 2025\templates\Part.prtdot`, and
a part made from it was in **inches** (`swUnitsLinear` 3). The assembly
template was the 2025 one too, also inches. The 2026 folder's own template was
millimetres.

It matters beyond dimensions typed by hand: **equations are in document
units.** A global of 30 linked to a dimension is 30 mm in a millimetre part and
30 inches in an inch one, and nothing errors either way. Read the new
document's units and set them:
`IModelDocExtension.SetUserPreferenceInteger(263, 0, 5)` (swUnitSystem, MMGS)
worked. See [documents/01](entries/documents/01-new-part-from-template.md).

It is per machine and per session, not a fixed fact of 2026: on another 2026
session (34.0.0, 2026-11-03) `GetDocumentTemplate` returned the 2026 folder's
`MMGS 8 Decimals.prtdot` (Plane-Builder probe run
`p10_boundary-20261103-032408`). Read the units every time either way.

## 26. The Equation Manager says no with -1, not an exception

Three calls returned `-1` on SolidWorks 2026 and did nothing:

- `IEquationMgr.Add3` on a part with one configuration, as its help warns. Use
  `Add2(-1, text, True)`.
- `IEquationMgr.SetEquationAndConfigurationOption` changing a global. An
  indexed property put of `Equation(i)` works; from Python it needs
  `Invoke` ([connect/02](entries/connect/02-attach-from-python.md)).
- `Add2` of a malformed equation, of one naming a global that does not exist,
  and of a dimension link added before the dimension exists. `Status` read `-1`
  after the first two (it was not read after the third); no dialog, nothing
  raised.

Check every return. See [equations/01](entries/equations/01-global-variables-from-code.md).

## 27. `sqr ( 0 )` is refused, and `IIF` does not guard it

`"x"= sqr ( 0 )` returned `-1`, and so did `IIF ( 1 > 1 , sqr ( 0 ) , 0 )`,
where the square root is on the branch that is never taken. So a formula like
`sqr ( ( a / b ) ^ 2 - 1 )` is refused whenever `a` equals `b`, however it is
wrapped. `0 ^ 0.5` evaluated to 0. Write square roots as `( ... ) ^ 0.5`. See
[equations/01](entries/equations/01-global-variables-from-code.md).

## 28. An unbracketed comparison binds before the arithmetic

`IIF ( 3 >= 1 + 5 , 1 , 0 )` evaluated to **1**; `IIF ( 3 >= ( 1 + 5 ) , 1 , 0 )`
to 0. The first is what `( 3 >= 1 ) + 5` gives. Bracket both sides of every
comparison in an equation. Unary minus is also looser than `^`: `-2 ^ 2` is -4.

## 29. An Equation Driven Curve's trig is radians, and a degree conversion is refused

`ISketchManager.CreateEquationSpline2` evaluates `cos ( t )` in radians, even
in a part whose Equation Manager evaluates `sin ( 90 )` as 1. The natural fix,
`cos ( t * 180 / pi )`, was refused in every spelling tried: the call returned
`None` and made no curve, with no error. Keep curve expressions in radians and
convert degree-valued globals in their own equations. Curve expressions are in
document units. See [sketches/07](entries/sketches/07-equation-driven-curve.md).

## 30. `sgEQUAL` did nothing to two circles

Two circles of radius 4 and 7 mm, both selected, `sgEQUAL`: no error, and the
radii were still 4 and 7. `sgSAMELENGTH` on the same selection made them both
4. A relation that silently does nothing leaves a sketch that looks related and
is not; check relations by where the geometry went. See
[sketches/03](entries/sketches/03-relation-constants.md).

## 31. A zero-argument method that returns nothing is not called by `call`

The late-bound rule in §5 — reach a zero-argument member by attribute access —
fetched `IAssemblyDoc.FixComponent` as a Python `method` object and never ran
it. Nothing raised. The check after it passed anyway, because the first
component of an assembly is already fixed when it is inserted, which is how
this went unnoticed in a passing probe. Call such members with explicit
parentheses and check their effect: on a rerun, `asm.FixComponent()` on a free
second component returned `None` and its `IsFixed` went from `False` to `True`
(SolidWorks 2026, revision 34.0.0, run 20260914-183429; see
[assemblies/01](entries/assemblies/01-new-assembly-and-insert-components.md)). That pywin32 exposes a zero-argument member
with a return value as a property and one without as a method is the likely
cause; it was not established. Two more of the family, and a test that catches
them without knowing the member, are in **§55**. See
[connect/02](entries/connect/02-attach-from-python.md).

## 32. A through-all cut in the default direction made nothing

`IFeatureManager.FeatureCut4`, through all, single direction, default
direction, from a sketch on the plane the boss was extruded from: returned
`None`, removed nothing. Flipped, or through all in both directions (end
condition 9), it cut the hole. Measure the volume before and after rather than
trusting that a cut cut. See [features/02](entries/features/02-cut-extrude.md)
and [reading/10](entries/reading/10-mass-properties-as-an-oracle.md).

## 33. Find a feature's dimension by its value, not by name or position

A circular pattern's dimensions came back as `[D3 = 2π, D1 = count]`: the
count second, the angle first. An extrusion's came back as its own depth `D1`
**and** its sketch's `OD`. Code that takes the first dimension, or assumes
`D1` is the one it wants, relies on an order and a naming nothing promises.
Match the value you asked for, refuse if more than one matches, then rename it.
See [features/04](entries/features/04-read-a-features-dimensions.md).

## 34. `SaveAs3` overwrites an existing file without a word

`IModelDocExtension.SaveAs3(path, 0, 1, null, null, out, out)` onto an existing
path returned `True` and replaced the file. With by-reference outs it returned a
plain `True`, not a tuple. `IModelDoc2.SaveAs3(path, 0, 1)` returned `0` while
the file was written. If overwriting would be wrong, check the path first. See
[documents/02](entries/documents/02-save-as-and-close.md).

## 35. An entity drawn starting on another's end shares that point

A line created starting exactly on a line's end, an arc's end, or an Equation
Driven Curve's end does not get a point of its own: there is one sketch point
there, and the line's `GetStartPoint2` compares equal to it. A coincident
relation between the two is already true, and trying to add it selects the same
point twice, leaving one object selected. Skip it. A line 0.1 mm away gets its
own point.

That second pick is where a careful selection helper goes wrong: one that judges
a selection by `GetSelectedObjectCount2` going up sees the count stay at 1 and
reports that the second entity could not be selected. Compare the two point
objects first (`a == b` was `True` for the shared point) and skip the relation
when they are the same. See [sketches/01](entries/sketches/01-2d-sketch-as-vba.md) and
[sketches/07](entries/sketches/07-equation-driven-curve.md).

## 36. A new sketch point once could not be selected, and it did not happen again

Observed once, cause unknown: an observation, not a rule. In a gear build on
SolidWorks 2026 (revision 34.0.0), the first relation in a freshly made part, a
circle's centre point to the origin, stopped the build with

```
od.centre could not be selected by Select4 or SelectByID2 (in Part249, with Part249 active and 0 selected).
```

By then the code had tried `ISketchPoint.Select4(False, null)` four times,
0.25 s apart, each judged by `ISelectionMgr.GetSelectedObjectCount2(-1)`, and
then `IModelDocExtension.SelectByID2("", "SKETCHPOINT", x, y, 0, ...)` at the
point's location. The part being built was the active document, and nothing was
selected. The session was shared with a person's own work: a user document that
was open when that build started had been closed by the time the next build
started. The next build, with the same code in the same session, went through.

Fourteen controlled trials did not reproduce it. Each made a new part, opened a
sketch on the first plane, drew a circle and selected its centre point: 8 in a
console process, rebuilds suppressed in every other trial, and 6 inside a Tk GUI
process through its COM worker thread, with rebuilds suppressed and the window
in front for three and withdrawn for three. Every one selected on the first
`Select4`, in 3 to 9 ms. A development run of a probe had earlier failed once
the same way on its first relation ("Entity 1 of 2 could not be selected by any
route"); the selection code it ran then is not recorded.

What held up: judge a selection by the count, retry briefly, fall back to a
second route, and when every route fails stop with a message naming the
document, the active document and the selection count. That message is what
ruled out the wrong document being active. The console trial script is
[`code/python/gear_generator/diagnostics/select_timing.py`](code/python/gear_generator/diagnostics/select_timing.py).
See [sketches/03](entries/sketches/03-relation-constants.md).

## 37. From a sub-feature, `GetNextFeature` walks on through the main tree

A feature walk that descends with `IFeature.GetFirstSubFeature` and then steps
the children with `GetNextFeature` does not stay among the children. On
SolidWorks 2026 (revision 34.0.0) such a walk over a gear part listed a sketch
and the extrusion made from it five times over, then repeated the later features.
Step children with `IFeature.GetNextSubFeature`. Even then each consumed sketch
appears twice: in the top-level chain just before its feature, and as that
feature's sub-feature. See [connect/08](entries/connect/08-find-a-feature-by-name.md).

## 38. With two centrelines in a sketch, the revolve axis has to be selected, at mark 16

`IFeatureManager.FeatureRevolve2` with only the sketch selected revolved about
the sketch's one centreline. A bevel blank's sketch has two construction lines,
and there the axis line was selected as well: `SelectByID2("Line2@<sketch>",
"EXTSKETCHSEGMENT", 0, 0, 0, True, 16, null, 0)` after the sketch, and the ring
weighed exactly 2π r A about the meant line. Mark 16 was the first mark tried
and worked; mark 4 and "sketch only" with two centrelines were never tried. A
revolve about the wrong line still returns a feature, so weigh it. SolidWorks
2026 (revision 34.0.0). See [features/05](entries/features/05-revolve.md).

## 39. `IMathUtility.CreateTransform` is "Member not found" to late binding

From pywin32's dynamic dispatch, `CreateTransform(data)` raised
**`DISP_E_MEMBERNOTFOUND`** with a Python list and with a
`VARIANT(VT_ARRAY | VT_R8, data)` alike, which reads as though the member does
not exist. Invoking the same dispid with `pythoncom.DISPATCH_METHOD` and the
typed array made the transform:

```python
oleobj = utility._oleobj_
raw = oleobj.Invoke(oleobj.GetIDsOfNames("CreateTransform"), 0, pythoncom.DISPATCH_METHOD, True,
                    VARIANT(pythoncom.VT_ARRAY | pythoncom.VT_R8, data))
```

The probe's reading is that late binding asked for a property get with an
argument; that was not isolated. Put the result on `IComponent2.Transform2` by
plain assignment, with the rotation **by columns** (§10), and read it back.
SolidWorks 2026 (revision 34.0.0). See
[assemblies/04](entries/assemblies/04-mates-between-non-parallel-axes.md).

`IMathUtility.CreatePoint` fails as well under late binding, with a different
error. On SolidWorks 2024 SP5 (32.5.0),
`utility.CreatePoint(VARIANT(pythoncom.VT_ARRAY | pythoncom.VT_R8, [x, y, z]))`
from pywin32's dynamic dispatch raised `com_error` **-2147417851** (0x80010105,
"The server threw an exception"). It was raised inside pywin32's `__getattr__`,
which fetches the member as a property get before the arguments are applied.
The `DISPATCH_METHOD` route above was **not tried** on `CreatePoint`. The
run transformed the point by hand instead, from the component's
`Transform2.ArrayData` with the rotation stored by columns
([§10](#10-a-transforms-rotation-is-stored-by-columns)). With `a` the 16
doubles, rotation `r = a[0:9]`, translation `t = a[9:12]` and scale
`s = a[12]`:
`x' = s·(x·r0 + y·r3 + z·r6) + t0`, `y' = s·(x·r1 + y·r4 + z·r7) + t1`,
`z' = s·(x·r2 + y·r5 + z·r8) + t2`, all in metres.

## 40. Interference detection: three `Get` members are properties, `Done` is a method

On `IInterferenceDetectionMgr` through late binding, `GetInterferenceCount` and
`GetInterferences` came back as their values by attribute access, and so did
`IInterference.Volume` (cubic metres). `Done` came back as a Python `method`
and runs only as `manager.Done()` — the §31 trap again, on a member whose name
gives no hint. Also run the check on something that must fail: an
interference check that never reports anything looks exactly like a good fit.
SolidWorks 2026 (revision 34.0.0). See
[assemblies/03](entries/assemblies/03-interference-detection.md).

## 41. `AddComponent5` does not put the part's origin at the point you give

A 10 mm thick cylinder inserted at (60, 0, 0) mm read a translation of
(60.0, 0.0, −5.0) mm. Left where it landed and used as the reference for an
origin-to-origin mate, it put the mated component's origin 5.0 mm from where
its frame said, with the rotation exact. The probe's reading is that the
part's middle goes at the point; only that one part thickness was tried, so
the rule is not established. What worked either way: set **every**
component's frame with `Transform2`, the first included, before mating.
SolidWorks 2026 (revision 34.0.0). See
[assemblies/04](entries/assemblies/04-mates-between-non-parallel-axes.md) and
[assemblies/01](entries/assemblies/01-new-assembly-and-insert-components.md).

## 42. A point-to-plane distance mate is measured along the plane's normal

A component origin placed 8 mm below another component's Top plane (y = −8 mm),
mated to that plane with an 8 mm distance and `AddMate5`'s `Flip` false, moved
to **y = +8 mm** on rebuild: 16 mm from where it was placed, with nothing
reported and the mate's `D1` reading 0.008 either way. With `Flip` (the third
argument) `True` it stayed at −8 mm. Pass the distance positive and flip it
when the point is on the plane's negative side. SolidWorks 2026 (revision
34.0.0). See [assemblies/04](entries/assemblies/04-mates-between-non-parallel-axes.md).

## 43. An angle dimension on the Top plane: give its placement point in model space

The Top plane's sketch x is model +X and its sketch **y is model −Z**
(`top_sketch_axes_in_model = {'x': [1.0, 0.0, 0.0], 'y': [0.0, 0.0, -1.0]}`).
An angle dimension between two lines on it, placed with
`IModelDoc2.AddDimension2` at a point inside the angle given in **model**
coordinates, read the angle, 29.999999999999996° for 30°. The probe's own
findings record that placed at that point's **sketch** coordinates, which lie
mirrored across X and outside the angle, it had read the supplement; that
earlier run's log is not among the evidence kept here, so that half is
unverified in this repo. Either way the dimension is created without complaint,
and a supplement linked to a global drives the geometry to the wrong angle.
SolidWorks 2026 (revision 34.0.0). See
[sketches/04](entries/sketches/04-dimensions.md).

## 44. A Move/Copy Body turn records no dimension, so no global can drive it

`IFeatureManager.InsertMoveCopyBody2(0, 0, 0, 0, 0, 0, 0, 0, radians(30), 0,
False, 1)`, with the body selected at mark 1 through `IBody2.Select2`, made a
`MoveCopyBody` feature (`Body-Move/Copy1`) and the body's centre of mass turned
30° about Y as expected, (19.82050807568877, ~0, −5.6698729810778055) mm from
(20, 0, 5). But the feature's dimensions were `[]`: the turn is not a dimension,
and an equation cannot change it. A part that has to follow a global angle has
to be built in its final orientation instead (planes and sketches that carry
the angle as dimensions: [features/06](entries/features/06-reference-plane-normal-to-a-line.md),
[features/03](entries/features/03-circular-pattern.md) for an axis from a line).
SolidWorks 2026 (revision 34.0.0), run 20260915-015506, probe
`move_body_rotate`, in
[`p2_bevel.py`](code/python/gear_generator/probe/p2_bevel.py).

## 45. A sweep's twist sign is ignored: the other hand is `D1ReverseTwistDir`

`IFeatureManager.InsertProtrusionSwept4` with constant twist along path (8) and
a twist of **−π/2** made exactly the same solid as +π/2: the same volume,
565.6302 mm³, and the same centre of mass, (7.6397, +7.6400, 9.9998) mm, to
every printed digit. Both were a right-hand helix, turning counter-clockwise
about +Z as z increases, and so was a sweep whose path ran toward −Z. Nothing
reports that the sign was dropped. The direction is a flag on the definition:
`IFeature.GetDefinition`, `ISweepFeatureData.AccessSelections(doc, null)`,
`D1ReverseTwistDir = True`, then `IFeature.ModifyDefinition(data, doc, null)`,
which returned `True` and moved the centre to y −7.6401. The tool reverses its
`InsertCutSwept5` tooth spaces the same way, and a left-hand space came out
mirrored in y. SolidWorks 2026 (revision 34.0.0), runs 20260915-002812 and
20260915-023929. See [features/09](entries/features/09-twisted-sweep.md) and
[features/10](entries/features/10-swept-cut.md).

## 46. `arctan` is refused; the inverse tangent is `atn`

In the Equation Manager, `"Probe Arctan"= arctan ( 1 )` made `IEquationMgr.Add2`
return **-1**, while `"Probe Atn"= atn ( 1 )` was accepted and read 45 in a part
whose trig is degrees. `arcsin ( 0.5 )` and `arccos ( 0.5 )` were accepted and
read 30 and 60: inverse trig answers in the document's angle unit, as `sin`
takes it, and only the tangent has the short name. Nested,
`atn ( tan ( "Probe Alpha" ) / cos ( "Probe Beta" ) )` with 20 and 15 read
20.646896487046472 against 20.64689648704647 worked by hand. Not tried inside
an Equation Driven Curve, whose trig is radians (§29). SolidWorks 2026
(revision 34.0.0), runs 20260915-002812 and 20260915-023929. See
[equations/01](entries/equations/01-global-variables-from-code.md).

## 47. Mirroring a body: the body goes at mark 256, and a wrong mark returns `None`

`IFeatureManager.InsertMirrorFeature2(True, False, True, False, 0)` with the
plane at mark 2 and the body at mark 1 returned `None` and made nothing; so did
body and plane both at mark 1. With the body at **mark 256** and the plane at
mark 2 it made one `MirrorSolid` body of twice the volume, centred on the plane.
The body is selected through `IBody2.Select2(True, data)` with the mark set on
an `ISelectionMgr.CreateSelectData` object, so there is no mark argument to
notice. SolidWorks 2026 (revision 34.0.0), runs 20260915-002812 and
20260915-023929. See [features/11](entries/features/11-mirror-body.md).

## 48. Twisted and patterned spline cuts weigh close to the arithmetic, not exactly

Extrusions and straight cuts matched hand arithmetic to sixteen significant
figures ([reading/10](entries/reading/10-mass-properties-as-an-oracle.md)).
Features with spline surfaces did not. A quarter-turn sweep of A·L =
565.487 mm³ measured 565.630 (2.5e-4 out). A twisted cut of 282.743 mm³
measured 282.743 when it started ahead of the face and 282.701 when it started
on it. Six patterned twisted cuts left 10869.773 mm³ against 10869.911. A ring
gear's single tooth-space cut weighed 157.494 mm³ on its own against 157.345
per space when sixty were patterned, which put the ring 2.8e-4 off "blank less
sixty spaces". None of these is an error in the feature. Compare such parts
with a relative tolerance (the Gear Generator uses 5e-4), or like with like: an
updated ring and a fresh build of the same ring agreed to 1e-13
(34284.14386641376 and 34284.143866418235 mm³). SolidWorks 2026 (revision
34.0.0), run 20260915-023929. See [features/09](entries/features/09-twisted-sweep.md),
[features/10](entries/features/10-swept-cut.md).

## 49. Deleting a composite curve deletes the loft built on it

A loft whose profile is a composite curve goes with the composite: delete the
composite and the loft is deleted too, not left with a dangling reference.
Changing which curves an existing composite joins was no way out either;
editing its sources could not be made to work. So when a composite's pieces
change, rename the old one aside (it keeps holding up the loft), make a new one
under the old name, and tell the user to re-pick it in the loft. Profiles must
also be cut into the same number of pieces: a three-piece composite lofted only
to another three-piece composite. SolidWorks 2026. See
[curves/06](entries/curves/06-composite-curve.md). (That last rule is the loft's.
A Boundary Surface took a one-piece profile against three-piece composites:
[surfacing/06](entries/surfacing/06-boundary-surface-from-code.md).)

## 50. The order guides are picked in can change the loft

Two lofts identical except for the order their guide curves were selected
(all at mark 2) came out different by up to **0.04 mm** on one loft; on
another, not at all. Nothing reports it. When comparing one run with the next,
pick the guides in a fixed order. SolidWorks 2026. See
[features/12](entries/features/12-guided-loft.md) and
[surfacing/03](entries/surfacing/03-how-a-loft-fills-between-profiles.md).

## 51. Clearing the selection during a user's pick crashed SolidWorks

A tool polling the selection and clearing it after each read
(`IModelDoc2.ClearSelection2(True)`), so that each click was an event, crashed
SolidWorks 2026 twice on 2026-09-16: an access violation in SolidWorks' own
`ClearSelectionsNotify`, while the user was in a sketch with the Point property
page open on the point just clicked. The read and the clear were the last API
calls both times. Read the selection only, tell clicks apart by the selection
changing, and refuse to start anything that selects while
`ISketchManager.ActiveSketch` is not `None`. See
[reading/04](entries/reading/04-read-the-selection.md), which recommended the
clear until this.

## 52. Guides too close to a sharp corner break a loft, sometimes silently

On an offset profile that came to a sharp corner at its nose, surface guides
starting at 1 to 1.5 % of the chord made the loft **fail**; starting at 0.5 %
it built, as a garbage dome, with no error; starting at 2 % it was right.
Check the shape, not just that the feature built. SolidWorks 2026. See
[surfacing/03](entries/surfacing/03-how-a-loft-fills-between-profiles.md).

## 53. A curve file with near-duplicate points is refused

SolidWorks 2026 refused Curve Through XYZ Points files in which two
neighbouring points were all but coincident, as an offset or a trim leaves
them. Dropping every point within **0.01 mm** of the one kept before it
(keeping both ends) fixed it. A closed curve's deliberate repeat of its first
point as its last is fine. See
[curves/01](entries/curves/01-sldcrv-file-format.md).

## 54. Walking the feature tree every second makes SolidWorks stutter

API calls are served on SolidWorks' own thread, the one that draws the view.
A once-a-second `FirstFeature`/`GetNextFeature` walk of a 120-feature part took
about 650 ms of that thread each second, and orbiting the model stuttered for
as long as the tool was open; nothing in the tool's own process showed it.
Poll `IModelDoc2.GetFeatureCount` and `GetUpdateStamp` instead (under a
millisecond together) and read the tree only when they move. SolidWorks 2026.
See [reading/11](entries/reading/11-cheap-change-detection.md).

## 55. A zero-argument member that returns nothing *or an array* comes back uncalled

§5's rule — reach a zero-argument member by attribute access — and §31's
exception for `FixComponent` are the same fact seen twice. On SolidWorks 2026
it has a third and fourth case, and together they give the rule that works:

| Member | Attribute access gives | Symptom |
|---|---|---|
| composite feature data `ReleaseSelectionAccess` | an uncalled `method` | the tree silently stays rolled back |
| `IBody2.GetEdges` | an uncalled `method` | `TypeError: 'method' object is not iterable` |
| `IFace2.GetTessTriangles(True)` | an uncalled `method` | the same |
| `IAssemblyDoc.FixComponent` | an uncalled `method` | nothing happens (§31) |

A member that returns **nothing or an array** is handed over as a bound method;
a member that returns a value is invoked for you. A *value* never comes back
looking like a method object, so testing what came back is safe where testing
the member's name is not:

```python
member = getattr(obj, name)
if args:
    return member(*args)
if type(member).__name__ == "method":
    return member()
return member
```

Members observed **not** to need this on the same session: `GetFaces`,
`GetBody`, `GetCurve`, `GetCurveParams2`, `GetMassProperties`, `IsRolledBack`,
`Name`, `GetTypeName2`, `GetNextFeature`, `EditRebuild3` and
`InsertPlanarRefSurface` — the last two of which *do* something and still come
back as their result.

One case this does not cover: `IMassProperty.AddBodies` reached by `getattr`
answered a `bool` — it had already run, with no bodies — and then could not be
called with its bodies at all (`'bool' object is not callable`). Where a member
both takes arguments and might be exposed as a property, check the effect.
SolidWorks 2026 SP0.0. See [connect/02](entries/connect/02-attach-from-python.md).

The same happened to `IModelDocExtension.DeleteDisplayStateSpecificRenderMaterial`
on SolidWorks 2024 SP5 (32.5.0): one argument-less run that deleted nothing,
then `'bool' object is not callable`. Invoking its dispid with
`pythoncom.DISPATCH_METHOD`, as in §39, made it take its arguments and work.
See [appearance/01](entries/appearance/01-read-and-remove-a-part-appearance.md).


On SolidWorks 2024 SP5 (32.5.0), drawing work met more members that attribute
access had already run, where adding parentheses failed:
`IModelDocExtension.CreateBalloonOptions` ("Member not found"),
`IEdge.GetCurveParams2`, `IModelDoc2.EditRebuild3` and
`INote.GetBalloonStyle` (`'tuple'`/`'bool'`/`'int' object is not callable`). Reach them
through `call`. See [drawings/02](entries/drawings/02-bom-table-and-balloons.md)
and [drawings/09](entries/drawings/09-add-dimensions-and-tolerances.md).

`IMeasure.Calculate` is the same case, on SolidWorks 2026 (34.1.1): reached by
attribute access it answered a `bool`, and the call with its argument failed
with `'bool' object is not callable`. Invoked by its dispid with
`DISPATCH_METHOD` and a typed null dispatch it returned `True` and the measure
read the right distance, on 2026 and 2024 SP5. The failing form is recorded in
the probe's source, not in a kept result. See
[reading/16](entries/reading/16-measure-between-two-selections.md).

`ISldWorks.ExitApp` is the plain case, and a pywin32 late-binding point rather
than a SolidWorks one: it returns nothing, so `call(app, "ExitApp")` only
fetched it and SolidWorks stayed open (seen once, on 2026, in a run whose
results were not kept); `app.ExitApp()` ended it, on 2026 (34.1.1) and 2024 SP5. See [`code/python/gear_train/`](code/python/gear_train/README.md).

## 56. Reloading a curve is charged for the whole tree below it

`IFeature.ModifyDefinition` after `LoadPointsFromFile` cost **25 seconds per
curve** on a 397-feature part with the tree rolled forward — 39 curves, sixteen
and a half minutes, which was the whole of a seventeen-minute export. With or
without `ISldWorks.CommandInProgress`, which suppresses the *rebuild* and not
this.

Put the rollback bar just after the last curve first
(`IFeatureManager.EditRollback(4, name)`) and the same reload is **0.5
seconds**, because everything built on the curve is rolled back and has nothing
to say. SolidWorks 2026 SP0.0. See
[curves/12](entries/curves/12-roll-the-tree-back-before-reloading.md).

## 57. `EditRollback` to the previous position answers True and moves nothing

`IFeatureManager.EditRollback(2, "")` —
`swMoveRollbackBarToPreviousPosition` — returned `True` in 0.1 s and left the
bar where it was. The part stayed rolled back, its lofts reading 0 faces and
0 mm², the splits and inserts under them gone from view, and two whole pushes
handed it back that way before it was noticed.

Roll to **End** (`1`) instead, and then ask
`IModelDoc2.FeatureByPositionReverse(0)` whether it `IsRolledBack` — that is a
genuine bool. `IFeatureManager.GetRollbackBarPosition`, which would have made
this visible, is not reachable through pywin32 late binding at all.
SolidWorks 2026 SP0.0. See
[curves/12](entries/curves/12-roll-the-tree-back-before-reloading.md).

## 58. `EditRebuild3` returns False whenever anything in the part is in error

Including features that were in error before you touched the part. A part
carrying 13 such features answered `False` to every `EditRebuild3` while doing
exactly what it was asked, geometry and all. The return is not "did not run",
and code that treats it as one stops for no reason.

While you are there: `EditRebuild3` was **0.8 s** where `ForceRebuild3(False)`
was **25 s** on that part, for geometry identical to twelve digits. Rebuild
what changed. SolidWorks 2026 SP0.0. See
[curves/08](entries/curves/08-rebuild-once-at-the-end.md).

## 59. `AccessSelections` rolls the tree back, and the release that undoes it never ran

Reading what a composite curve joins is not a read-only act:
`AccessSelections` on its feature data rolls the model back to just before the
feature (the help says so, and it is easy to read past). Afterwards the loft
built on that composite read 0 faces and the splits below it were gone.

`ReleaseSelectionAccess` puts it back — in 0.9 s — but it is a `Sub`, so late
binding hands it over as an uncalled method object and reaching it through a
helper that only fetches zero-argument members did nothing at all (§55). Every
push the tool made while that check existed left the part rolled back.
SolidWorks 2026 SP0.0. See [curves/06](entries/curves/06-composite-curve.md).

## 60. A planar cap can span a sliver instead of the end, and answer True

`IModelDoc2.InsertPlanarRefSurface` across the four edges of a loft's end loop
returned `True` and made a `PlanarSurface` feature — of **0.078 mm²**, where
the section it was meant to close encloses **4,046.8 mm²**. It had capped a
sliver face's own little loop instead of the wing.

Compare the cap's `IFace2.GetArea` with the area the profile encloses, and
refuse a cap that is a fraction of it. Better still, refuse before capping:
count the edges of the end loop against the number of pieces the profile is
cut into — one edge per piece is what an end of a two-profile loft is.
SolidWorks 2026 SP0.0. See
[surfacing/04](entries/surfacing/04-cap-a-refused-loft-into-a-solid.md).

Allow a few tenths of a percent the other way: a cap on a closed 48-point curve
measured **+0.25 %** over the area of the polygon through its points (5,735.43
against 5,720.97 mm²), because the spline bulges outside the chords. Against the
analytic section it was −0.0012 % (`p11_nose-20261103-035854`) and +0.002 %
(a cap that also closed a fairing's end, `p13_fairing-20261103-043914`).
SolidWorks 2026 (34.0.0), Plane-Builder probe run `p12_junction-20261103-043842`
for the polygon comparison.

## 61. A knit asked for a solid can sew a sheet and still make a feature

`IFeatureManager.InsertSewRefSurface(True, True, False, 1e-4, 1e-4)` — with
`TryToFormSolid` `True` — took three sheet bodies to one sheet body, made a
`SewRefSurface` feature, and answered as though it had done what was asked.
The part gained **no** solid body, and the resulting body's
`GetMassProperties` volume slot read 439,803,896.6 mm³ against a real
2,551,504.3: a meaningless number off an unclosed shell.

Count `IPartDoc.GetBodies2(0, False)` before and after, and delete the knit if
the count did not go up. SolidWorks 2026 SP0.0. See
[surfacing/04](entries/surfacing/04-cap-a-refused-loft-into-a-solid.md).

## 62. Suppressing one feature suppresses what is built on it, and unsuppressing does not undo it

`IFeature.SetSuppression2(0, 1, None)` on one body feature — to write another
body alone to STEP — suppressed **74 other features**: the splits and inserts
built on that body, their folders, and the planes and sketches under those. The
part went from 16 solid bodies to 6. Unsuppressing the feature that had been
suppressed brought back **none** of them.

Restoring by name does not work either: one of the 74 is called `Sketch9<3>`,
which a name walk cannot find. Snapshot every feature's `IsSuppressed` with the
feature **objects**, in tree order, before; restore from that, parents first,
after. SolidWorks 2026 SP0.0. See
[reading/12](entries/reading/12-snapshot-suppression-before-you-suppress.md).

## 63. A six-decimal curve file can make a flat loft end "3D", and the solid loft is refused

Written to six decimals of a millimetre, a planar section stands up to 5e-7 mm
off its plane, and SolidWorks' test for a flat loft end is stricter than that.
On one wing 9 of 22 flat sections were refused as the end of a solid loft —
at random-looking places, neighbours of the same shape passing — and
`InsertProtrusionBlend2` said so only by returning `Nothing`. The Loft page
says it outright: *"A 3D section that does not bound a face or surface cannot
be used as an end section."* Written to ten decimals, every one lofted as a
solid. A surface loft never asks, so it builds either way and hides the cause.
SolidWorks 2026 SP0.0. See
[curves/01](entries/curves/01-sldcrv-file-format.md).

## 64. Guides that land on each section's nearest point zigzag, and two of them refuse the loft

Through many sections close together, a guide pinned to each section's point
*nearest* its chord fraction wanders chordwise by up to half the point
spacing between neighbours a tenth of a millimetre apart. Through 22 such
sections any two surface guides made SolidWorks refuse the loft — even as a
surface — while one alone built. Give each section a point at exactly the
guide's place, or have the guide follow the same numbered point of every
section. SolidWorks 2026 SP0.0. See
[surfacing/03](entries/surfacing/03-how-a-loft-fills-between-profiles.md).

## 65. A round nose cut into two curves comes out a wedge

Each half of a Curve Through XYZ Points is a natural spline with zero
curvature at its ends, so a smooth nose split into upper and lower curves
flattens where they meet: a loft through such sections was 0.36 mm off at the
nose and 0.5 % light. Draw a smooth nose as one curve; cut only where there is
a real corner. SolidWorks 2026 SP0.0. See
[surfacing/03](entries/surfacing/03-how-a-loft-fills-between-profiles.md).

**This applies to open curve files only.** A closed file, first row repeated as
the last, is drawn as a periodic spline with no ends, so its seam is smooth
(§137). Every piece of a composite is open, though, so every cut pays it, and it
is more than a flat spot: the two natural ends lean in and the joint is a
**kink**. Cutting a smooth 15–22 mm radius at a sample point turned 23.0° at
about 9 mm point spacing, 10.3° at 4.4 mm, 1.21° at 0.54 mm and 0.30° at
0.135 mm, roughly linear in the spacing, with the curvature at the joint exactly
0 every time. At a real corner with curved sides it makes the corner wrong: a
23.9° chine came out 30.2°. Pack points toward every cut on both sides.
SolidWorks 2026 (34.0.0), Plane-Builder probe runs `p9_creases-20261103-040649`
and `-040239`. See [curves/06](entries/curves/06-composite-curve.md#a-composites-corner-is-set-by-its-pieces-ends).
A profile converted into a sketch from an open curve file keeps the zero end
curvature: [features/13](entries/features/13-surface-revolve-from-an-imported-curve.md).

## 66. Diffing the tree around every insert costs two full listings

Finding what `InsertCurveFile` (or any insert that returns a boolean) made by
listing the tree before and after cost 3.7 s a listing on a 560-feature part,
plus 2.9 s to walk to it again by name: ten seconds of bookkeeping around one
second of work, per curve. `IModelDoc2.GetFeatureCount` either side and
`IModelDocExtension.GetLastFeatureAdded` answer the same question in a
hundredth of a second, with the tree rolled back or not, and
`IPartDoc.FeatureByName` finds a feature in one call. SolidWorks 2026 SP0.0.
See [curves/02](entries/curves/02-insert-curve-from-file.md),
[connect/08](entries/connect/08-find-a-feature-by-name.md).

## 67. Deleting a surface loft deletes the caps built on its edges

Planar surfaces made across a surface loft's end edges go when the loft goes.
Code that deleted the loft and then asked for each cap by name failed on the
first (`No feature called ...`) after it had already deleted the knit, leaving
no loft at all. Delete in the reverse of building — knit, caps, surface —
checking each is still there. SolidWorks 2026 SP0.0. See
[surfacing/04](entries/surfacing/04-cap-a-refused-loft-into-a-solid.md).

The same on SolidWorks 2026 SP1.1 (34.1.1), from C#: `DeleteSelection2(0)`
(neither `swDelete_Children` nor `swDelete_Absorbed`) on a knit, then on the
imported cap surface in it, took out the distance-0 offset surfaces made from
the cap's faces and a reference point on its edge; a 3D sketch with a cap edge
converted stayed, stale with warning 51. To change such a body without losing
what is built on it, swap the body inside the feature instead:
[surfacing/05](entries/surfacing/05-replace-an-imported-body-in-place.md).

## 68. A surface loft has no feature data

`IFeature.GetDefinition` on a surface loft (`BlendRefSurface`) returns
`Nothing`; on a solid loft (`Blend`) it returns an object. A surface loft's
profiles and guides cannot be changed through its definition — keep the
profile count and names constant and reload the curves instead, which a loft
follows. SolidWorks 2026 SP0.0. See
[features/12](entries/features/12-guided-loft.md).

A Boundary Surface (`NetBlend`) is different: `GetDefinition` returns
`IBoundaryBossFeatureData`. That is not a way in either; see §14 and §134.

## 69. The journal records a program's calls, but not all of them, and not always as made

`%APPDATA%\SolidWorks\SOLIDWORKS 2026\swxJRNL.swj` records API calls an
external program makes over COM, next to what the user clicks, and is often
the only record of what a program did. But `IFeature.Select2` and renames
through `IFeature.Name` do not appear at all, a STEP export through
`IModelDocExtension.SaveAs` with the copy option appears as `Part.Save3`, and
only the current and previous sessions are kept. SolidWorks 2026 SP0.0. See
[reading/14](entries/reading/14-the-journal-records-api-calls.md).

## 70. `DeleteDisplayStateSpecificRenderMaterial` wants two arrays, and says only `False`

`IModelDocExtension.DeleteDisplayStateSpecificRenderMaterial` takes the first
IDs of the appearances to delete as one array and their second IDs as another,
the two IDs coming from `IRenderMaterial.GetMaterialIds(out, out)`. Passed one
array holding both, `[11, 0]`, it returned `False` and deleted nothing. Passed
`[11]` and `[0]` it returned `True` and the appearance was gone. Reached by
attribute access it also runs once with no arguments first (§55). SolidWorks
2024 SP5 (32.5.0). See
[appearance/01](entries/appearance/01-read-and-remove-a-part-appearance.md).

## 71. Zeroing an appearance's transparency does not make the part look like the others

A part whose every body drew see-through had a `color.p2m` appearance applied
to the whole part, at transparency 0.75. With the transparency set to 0 in
SolidWorks the part still looked glossy and unlike the user's other parts.
Those parts had **no applied appearance at all**, and the odd one's carried
reflectivity 0.15. Removing the appearance, rather than editing it, gave the
same values as the other parts. Compare `GetRenderMaterialsCount2` on a part
that looks right before editing anything. SolidWorks 2024 SP5 (32.5.0). See
[appearance/01](entries/appearance/01-read-and-remove-a-part-appearance.md).

## 72. `hh.exe -decompile` made nothing from the `.chm`'s install path, and said nothing

Unpacking `sldworksapi.chm` from
`C:\Program Files\SOLIDWORKS Corp\SOLIDWORKS (2)\api\` gave an empty output
folder three ways, with no error. Copied to `%TEMP%\swapi.chm` first, it
unpacked to 17,392 files. The spaces and brackets in the install path are
the likely cause, being the one thing that changed; that was not isolated
further. Count the files afterwards; an empty folder is the only sign. See
[connect/12](entries/connect/12-read-the-api-help-offline.md).

## 73. Placing a component and rebuilding ignores gear mates

Setting a component's `Transform2` and calling `EditRebuild3` enforces
positional mates (a fully defined plate snapped back to 0°) but **not gear
mates**: a pinion placed 30° round left its gear-mated ring at 0°, with no mate
errors once the rest of the assembly was suppressed, and with many mates at
`GetErrorCode2` 51 otherwise. It also let a linkage arm sit at 10° that a drag
could only take to under 9°. To ask whether something can move, drag it with
`IDragOperator`; use a `Transform2` put only to restore a snapshot. SolidWorks
2024 SP5 (32.5.0). See
[assemblies/05](entries/assemblies/05-test-motion-with-the-drag-operator.md).

## 74. `swcom.connect()` refuses SolidWorks 2024 and 2025

`connect()` raised `WrongVersion: Found SolidWorks 2024 (revision 32.5.0). This
needs SolidWorks 2026 (revision 34) or newer.` with 2024 open. The floor
(`MINIMUM_MAJOR = 34`) is the Airfoil Converter's, the app `swcom.py` came
from, not a limit of the attach: a read-only tool taking its session from
`find_candidates()` read a whole 2024 SP5 assembly. Set the floor for your own
tool; do not lower the shared one. See
[connect/05](entries/connect/05-choosing-among-versions.md#the-floor-belongs-to-the-application-not-to-swcom).

## 75. A gear mate's numerator belongs to its *second* entity, and is not the geometry

Read back from `IGearMateFeatureData`, `GearRatioNumerator` goes with
`IMate2.MateEntity(1)` and the denominator with `MateEntity(0)`: a mate listing
(pinion, ring) had the ring's diameter as numerator, and dragging the ring
turned the pinion by that ratio. Every gear mate in the assembly fit. Reading it
the other way round makes a correct gear train look inconsistent. The ratio is
also only what was typed: an internal gear's picked face was about a third
larger than its mates said, and 1 : 1 "gear" mates joined faces of different
sizes. Never derive a ratio from `EntityParams`. SolidWorks 2024 SP5 (32.5.0). See
[assemblies/06](entries/assemblies/06-read-every-mate.md#which-gear-the-numerator-belongs-to).

## 76. Mate folders do not contain their mates

Under `MateGroup`, `GetFirstSubFeature` / `GetNextSubFeature` returns a folder's
mates as siblings between the folder's `FtrFolder` and its `___EndTag___`
(§19 again), and asking the folder for sub-features gave none: every record
came back at the top level. Track the nesting as a stack in walk order. End tag
names neither match their folder (`Folder3___EndTag___` closed a folder the
user had renamed)
nor are unique (`Folder1___EndTag___` twice in one assembly). Also,
`MateGearDim` is the gear mate's type name, and a limit distance mate shares
`IMate2.Type` 5 with a plain one. SolidWorks 2024 SP5 (32.5.0). See
[assemblies/06](entries/assemblies/06-read-every-mate.md#folders-are-markers-not-parents).

## 77. A drawing's first model view rescales the sheet

On a sheet set to 2:1 before any view, the first
`IDrawingDoc.CreateDrawViewFromModelView3` reset the **sheet** to suit the model
(2:1 came back 1:2) and placed its view at 0.5. Set `IView.UseSheetScale = True`
on the view and call `ISheet.SetScale` again *after* the first view, then read
`ScaleDecimal` on every view. SolidWorks 2024 SP5 (32.5.0). See
[drawings/01](entries/drawings/01-new-drawing-and-place-views.md#one-model-view-then-projected-views-from-it).

## 78. A BOM inserted from code lists nothing until its configuration is switched on

`IView.InsertBomTable5` returned a table with a header row only — no QTY column,
no parts — because no configuration was visible in it
(`IBomFeature.GetConfigurationCount(True)` 0, `(False)` 1).
`SetConfigurations(True, [True], [name])` filled it: 10 rows × 4 columns. Nothing
in the insert's return says the table is empty. SolidWorks 2024 SP5 (32.5.0). See
[drawings/02](entries/drawings/02-bom-table-and-balloons.md).

## 79. `InsertNote` puts the note in the active view

Straight after views are created from code, a view is active, and
`IModelDoc2.InsertNote` attaches the note to it: it moves with that view and is
listed under it. `IDrawingDoc.EditSheet` and `ClearSelection2` first make it a
sheet note. SolidWorks 2024 SP5 (32.5.0). See
[drawings/03](entries/drawings/03-notes-title-block-and-deleting-annotations.md#a-sheet-note).

## 80. `IAnnotation.Select3` then `EditDelete` deleted nothing

Nine balloons, each `GetAnnotation().Select3(True, null)`, then one `EditDelete`:
no error, and nine balloons still there. `IModelDocExtension.SelectByID2` with
`"<note name>@<view name>"` and type `"NOTE"` selected all nine and the same
`EditDelete` removed them. Count before and after any delete. Centre marks, by
contrast, delete through `ICenterMark.Select`. SolidWorks 2024 SP5 (32.5.0). See
[drawings/03](entries/drawings/03-notes-title-block-and-deleting-annotations.md#deleting-an-annotation).

## 81. Auto-balloon skips parts it cannot see, without saying so

`IDrawingDoc.AutoBalloon5` on an isometric of nine parts made seven balloons; the
two parts inside others got none, and the return was just the seven. Compare the
balloon count with the BOM's rows and balloon the rest in a view that shows them.
SolidWorks 2024 SP5 (32.5.0). See
[drawings/02](entries/drawings/02-bom-table-and-balloons.md#balloons).

## 82. A drawing view can name a configuration and draw another one's pose

A base view whose `ReferencedConfiguration` read one end-of-travel configuration
drew the mechanism where the assembly had last been solved — the other end.
`ForceRebuild3` on the drawing changed nothing. `ShowConfiguration2` in the
assembly, `ForceRebuild3` there, then on the drawing, drew the right pose. Check
the exported picture, not the property. SolidWorks 2024 SP5 (32.5.0). See
[drawings/06](entries/drawings/06-alternate-position-views.md#make-sure-the-solid-pose-is-the-configurations).

## 83. Component positions are not stored per configuration

A configuration stores suppression, not where free components sit. Two
configurations whose only difference was where a part had been dragged showed
the same position. Each configuration needs its own mates that fix the position
**uniquely** and do not fight the rest: distances to planes beside an existing
limit mate, a second limit mate, and a target point 0.001 mm off the pin's circle
all added with `AddMate5` error 5 and put mates at error 51; the moving axis
coincident with an *exact* point in an assembly sketch solved in every
configuration. SolidWorks 2024 SP5 (32.5.0). See
[assemblies/07](entries/assemblies/07-configurations-that-hold-different-positions.md).

**Qualified by a later measurement that found the opposite under another
procedure.** On SolidWorks 2026 (34.1.1) and 2024 SP5, a component held by an
axis mate and a distance along it, turned by a `Transform2` put in one
configuration and followed by a top-only rebuild (`ForceRebuild3(True)`), held
its own turn in each configuration, read through freshly fetched handles, and
kept it through a save and reopen; a put held in the active configuration only.
The clean case is the component with no gear mate. A second component, whose
gear mate was suppressed in the configuration of the put and on in the other,
came back to its old turn in the other configuration too, but there its gear
mate re-solved, so its result is consistent with positions kept per
configuration, not proof of it. The drag sentence above records neither how
the positions were set nor how they were read; the instrumented reads in
assemblies/07 (show, then `ForceRebuild3(False)`) were of mates per
configuration, and its one instrumented "same position" was of an attempt
whose mates were in error (51). Not tried, so neither statement is known to
reach the other's case: a drag instead of a put; a full rebuild (`ForceRebuild3(False)`) after a show; a put on a component whose gear mate is on in every configuration; a component free to slide as well as turn. Stale handles do not explain the later
result: a stale handle answers `Transform2` with None, not an old position. See
[assemblies/13](entries/assemblies/13-assembly-configurations-from-code.md#where-components-stand-in-each-configuration).
Two later readings on 2024 SP5: a put made with the gear mate suppressed in
the active configuration only, then unsuppressed, held in that configuration
([assemblies/13](entries/assemblies/13-assembly-configurations-from-code.md#teeth-in-phase-in-every-configuration));
and with gear mates on in every configuration, a drive or a drag in one
configuration moved components in the others (§125).

## 84. Deleted smart-explode-line segments come back

Smart Explode Lines make a 3D sketch (`3DExplode1`, `ExplodeLineProfileFeature`).
Selecting five of its segments and `EditDelete` — inside
`InsertExplodeLineSketch` or by editing the feature — left the count unchanged,
and after the rebuild all five were there. Accept them, or make your own lines.
SolidWorks 2024 SP5 (32.5.0). See
[drawings/07](entries/drawings/07-explode-lines-in-a-drawing-view.md#segments-you-do-not-want).

## 85. Explode lines are hidden in a drawing view that already existed

An exploded drawing view did not show the assembly's explode lines. Selecting
the sketch through the view — `SelectByID2("3DExplode1@<root>-N@<view>", "SKETCH", …)`
— and `UnblankSketch` showed them. `UnblankSketch` returns nothing, so it must be
called, not reached by attribute ([§55](#55-a-zero-argument-member-that-returns-nothing-or-an-array-comes-back-uncalled)).
SolidWorks 2024 SP5 (32.5.0). See
[drawings/07](entries/drawings/07-explode-lines-in-a-drawing-view.md#showing-them-in-an-existing-view).

## 86. A drawing view's `Position` is its outline's centre, not its model's

Two views of one assembly at the same `IView.Position` were offset on the sheet
by a part's travel, because one view's outline included an extra phantom position. Align views
by where each puts the model origin — `ModelToViewTransform.ArrayData` items 9
and 10 — not by `Position`. SolidWorks 2024 SP5 (32.5.0). See
[drawings/01](entries/drawings/01-new-drawing-and-place-views.md#laying-views-out).

## 87. A line sketched in a drawing view uses the view's coordinates

`ISketchManager.CreateLine` in an active drawing view takes the **view's sketch
coordinates**: offset from the view's position and turned by its rotation. A
section line given in sheet coordinates on a view rotated 90° landed off the
sheet and the section cut through nothing. Convert with `IView.GetXform`
(`[x, y, scale]`) and `IView.Angle`. SolidWorks 2024 SP5 (32.5.0). See
[drawings/08](entries/drawings/08-section-views-from-code.md#the-cutting-line-is-sketched-in-the-views-own-coordinates).

## 88. A section view can come out upside down, and a diagonal cut stays tilted

`CreateSectionViewAt5` with option 0 drew an assembly section upside down,
wherever it was placed; option 4 (change direction) fixed it. A 45° cutting
line gave a section drawn at 45° even with option 1 (not aligned). Rotate the
parent view with `IView.Angle` and cut it straight instead. SolidWorks 2024 SP5
(32.5.0). See [drawings/08](entries/drawings/08-section-views-from-code.md).

## 89. Silhouette edges are unusable through late binding

`IView.GetVisibleEntities2(null, 4)` returns a cylinder's silhouette edges, but
through pywin32 `GetCurve` returned `None`, `GetStartPoint` raised "The server
threw an exception" and `Select2` raised "Type mismatch". Dimension a shaft's
diameters in an end view instead, where they are circles. SolidWorks 2024 SP5
(32.5.0). See
[drawings/09](entries/drawings/09-add-dimensions-and-tolerances.md#turned-parts-the-silhouette-edge-cannot-be-used).

## 90. A Toolbox-flagged component reloads from the Toolbox library

An assembly saved with an edited copy of a Toolbox part (status still 1) loaded
the **library** part on reopen, dropping the edits; its mates read clean until
a rebuild. Clearing the flag on the copy and re-saving the assembly was not
enough. Clear the flag, then `ReplaceComponents2` onto the copy, then save.
SolidWorks 2024 SP5 (32.5.0). See
[assemblies/09](entries/assemblies/09-keep-an-edited-toolbox-copy.md).

## 91. Editing a BOM cell writes to the part's property

A `Text(row, col)` put on a BOM's DESCRIPTION cell changed the part's
`Description` custom property and left the part modified. On a read-only
Toolbox part it changed the configuration's property for the session only. Set
properties on the part, or add a column of your own with `InsertColumn2`.
SolidWorks 2024 SP5 (32.5.0). See
[drawings/02](entries/drawings/02-bom-table-and-balloons.md#editing-a-bom-cell-writes-to-the-part).

## 92. Auto-balloons can show each part's quantity, with no option to turn it off

`AutoBalloon5` drew the BOM quantity beside every balloon on one template, and
`IAutoBalloonOptions` has no quantity member. `InsertBOMBalloon2` with
`IBalloonOptions.ShowQuantity = False`, one balloon per selected edge, did
not. `CreateBalloonOptions` is property-style through late binding (§55).
SolidWorks 2024 SP5 (32.5.0). See
[drawings/02](entries/drawings/02-bom-table-and-balloons.md#balloons-one-at-a-time-without-the-quantity).

## 93. `ForceRebuild3(False)` on an assembly marks every component modified

On an assembly, `ForceRebuild3(False)` marked every component document modified
(`GetSaveFlag` `True`), including parts nothing had changed, so closing asked
to save them all. `ForceRebuild3(True)` and `EditRebuild3` marked only the
documents changed on purpose, still showed every change (a component put, a
skeleton part's moved axis, a changed part), still re-solved mates driven by an
assembly global, and returned `False` while a component failed to rebuild. A
`Transform2` put alone marked nothing; an interference check marks the assembly,
reading component frames does not. SolidWorks 2026 (34.1.1) and 2024 SP5
(32.5.0). See
[assemblies/12](entries/assemblies/12-rebuild-scope-and-the-save-flag.md).
Marks a full rebuild has already left can be thrown away without writing
anything: `IModelDoc2.ReloadOrReplace(False, "", True)` on each such part
returned 0 and left it unmodified (20 documents, a sub-assembly among them, on 2024 SP5). It discards real
changes too, so use it only on documents nothing changed on purpose. See
[assemblies/12](entries/assemblies/12-rebuild-scope-and-the-save-flag.md#undoing-a-rebuilds-marks-without-saving-reload-from-disk).

## 94. Two reference axes cannot be mated concentric

`AddMate5` with `swMateCONCENTRIC` (1) between a component's reference axis and
another's returned `None`, made nothing, and set the status to 0
(`swAddMateError_ErrorUknown`), with no other message. `swMateCOINCIDENT` (0)
between the same two axes held the component on the axis; a cylindrical face
concentric with an axis also worked. SolidWorks 2026 (34.0.0, 34.1.1) and 2024
SP5 (32.5.0). See
[assemblies/10](entries/assemblies/10-mate-a-gear-train-that-turns.md).

## 95. An over-defining mate is still made, and the rebuild still says True

`AddMate5` set its status to 5 (`swAddMateError_OverDefinedAssembly`) and
**made the mate anyway**; `ForceRebuild3` returned `True` afterwards. What
shows it: the new mate's `GetErrorCode2` with the warning flag `False`, the
mates it fights with the flag `True`, the component's `GetConstrainedStatus`
4, and `GetWhatsWrongCount` rising. The codes differ by version for the same
mates: 47 and 46 on SolidWorks 2026, 51 for all of them on 2024 SP5. Treat any
non-zero code as a problem and never read meaning into the number. See
[assemblies/02](entries/assemblies/02-mates-from-code.md#when-a-mate-is-refused-or-over-defines)
(and §83 for 2024's error 5 earlier).

## 96. A gear mate's ratio goes in first-selection-first and comes back reversed

With `AddMate5(10, …, zFirst, zSecond, …)`, driving the first selected gear
30° turned the second 30·zFirst/zSecond: the numerator argument is the first
selection's tooth count. `IGearMateFeatureData` then read `GearRatioNumerator`
= zSecond (§75's rule: the numerator belongs to `MateEntity(1)`), and a ratio
put through the definition had to be given in `AddMate5`'s order again. `Flip`
False gave every external pair and every pinion in a plain annulus its own
sense, but not every toothed ring (§105); the alignment argument was ignored. SolidWorks 2026 and 2024 SP5. See
[assemblies/10](entries/assemblies/10-mate-a-gear-train-that-turns.md#a-gear-mate).

## 97. On SolidWorks 2024, a gear mate changed by `ModifyDefinition` strands its assembly

After `IFeature.ModifyDefinition` changed a gear mate's ratio (returning `True`,
and the ratio right), `CloseDoc` on that assembly raised `0x80010105` ("The
server threw an exception") on SolidWorks 2024 SP5, and later closes left it
open without a word, with its parts, until SolidWorks was killed — saved first
or not, and with that probe alone in a fresh session. SolidWorks 2026 closed
it normally. Delete the gear mate and add it again instead, which carried a new
ratio through a save, a close and a reopen on both versions, each in a fresh
session. See
[assemblies/11](entries/assemblies/11-change-a-mated-gear-train.md#the-ratio-change-that-strands-an-assembly-on-2024).

## 98. A put on a locked or gear-mated gear moves that gear alone, silently

A `Transform2` put on one gear of a mated train turned that gear only: its gear
mate partners did not follow, its **lock** partner did not follow either, and no
mate reported an error after the rebuild; driven afterwards, the locked pair
turned together **at the put's new relative angle**, so the lock silently adopts
whatever relation it finds. `SetTransformAndSolve2` and
`IDragOperator` (`Drag`, `DragAsUI`, several settings; every call `True`) did
the same to the input gear. Suppress every lock of a train around a put; prove
a train's ratio by driving a mate through a global, not by moving a gear.
SolidWorks 2026 and 2024 SP5. See
[assemblies/11](entries/assemblies/11-change-a-mated-gear-train.md) and
[assemblies/05](entries/assemblies/05-test-motion-with-the-drag-operator.md#a-third-assembly-a-mated-gear-train-on-2026-and-2024)
(and §73).

## 99. `AddComponent5` of a part that is not open returns `None`

A part saved and closed, inserted by path, gave `None`: no error, no component.
Opened by `OpenDoc6` first, the same part went in. A part of the same file name
from another folder cannot be opened beside it at all (`OpenDoc6` error 65536,
`swFileWithSameTitleAlreadyOpen`). SolidWorks 2026 (34.0.0, 34.1.1) and 2024
SP5. See
[assemblies/01](entries/assemblies/01-new-assembly-and-insert-components.md#inserting-a-part-that-is-not-open-and-two-parts-of-one-file-name).

## 100. Closing an assembly can raise a modal dialog that hangs the script

On SolidWorks 2024 SP5, `CloseDoc` on an assembly whose saved parts had been
changed through the assembly (its full rebuild marks every component, §93)
opened "Save Modified Documents" and the script hung; 2026 did not ask.
Observed once, not reproduced since.
`QuitDoc` (close without saving) closed modified documents with no dialog on
both. But on SolidWorks 2026 (34.1.1), `QuitDoc` on an assembly **saved by
2024** raised the SOLIDWORKS CAM add-in's "Save changes to <assembly>?",
although `GetSaveFlag` had read `False` after the open (it was not read again
before the close). A later probe, on 2026 with 2024-saved assemblies it had
changed, raised the same box from `CloseDoc`: a modal with Yes and No only,
which ignored `WM_CLOSE` and Escape; answered No, every file on disk was left
as it was. So it follows the file's older version and the add-in, not the
close call (an unsaved close of a same-version assembly asked nothing). An assembly with unsaved changes whose changed parts were
open in their own windows closed with no question by either call, on both
versions, and nothing was written. Why one case asked and the other did not is
not known: the cause is a reading of the two cases, not isolated (see
documents/02). See
[documents/02](entries/documents/02-save-as-and-close.md#closing-an-assembly-closedoc-quitdoc-and-the-dialogs-they-raised).

## 101. The drag operator did not turn a gear train held by axis-coincident mates

[assemblies/05](entries/assemblies/05-test-motion-with-the-drag-operator.md)'s
recipe (`AddComponent(gear, False)`, `TransformType` 0, `UseAbsoluteTransform`
`False`, `DragMode` as it came, relative `Drag` steps, `EndDrag`), repeated call
for call on a mated gear train with its driving mates suppressed, turned **only
the dragged gear**, each case asking 10°: the output in 1, 10 and 30 steps; the
input; and the second gear of a locked compound pair, whose lock partner stayed
put too. Every `Drag` returned `True` and no mate reported an error. That
entry's case where a drag did carry through a gear mate differed in three ways
none of which was varied: its gears were concentric to sketch points (here
their axes were **coincident** with shaft axes), its mesh was a ring (internal)
gear (here external meshes only), and it dragged 30° (here 10°). Its own second
assembly, gears concentric to faces, showed no carry either. So that result
stands for its own assembly but must not be relied on for a gear train without
testing. Prove a train by
driving a mate through a global instead. SolidWorks 2026 (34.1.1) and 2024 SP5.
See [assemblies/05](entries/assemblies/05-test-motion-with-the-drag-operator.md#a-third-assembly-a-mated-gear-train-on-2026-and-2024).

## 102. Forcing lightweight needs two flags, and the CAM add-in then blocks the open

`OpenDoc6` with `swOpenDocOptions_LoadLightweight` (128) alone left every
component fully resolved. With `swOpenDocOptions_OverrideDefaultLoadLightweight`
(64) added, every component read lightweight (`GetSuppression2` 1), and the
SOLIDWORKS CAM add-in put up a modal "SOLIDWORKS CAM Error" box ("…loading of
lightweight parts has been detected") that blocked `OpenDoc6` until something
closed it. Worse, lightweight, a mated gear train's first drive (transforms
read, a global set, a top-only rebuild, transforms read again) read one gear at
−24.17° where 2.5° was right; after that step every component read 2 (fully
resolved), and which call resolved them was not separated. The wrong reading
may be a stale transform read while lightweight. Read `GetSuppression2` on every
component and require 2 before reading transforms, driving or changing a train.
SolidWorks 2026 (34.1.1) and 2024 SP5, with that add-in loaded. See
[assemblies/11](entries/assemblies/11-change-a-mated-gear-train.md#with-the-components-lightweight).

## 103. A suppressed mate reads error code 0, and unsuppressing an unsuppressed mate marks the assembly

`GetErrorCode2` on a suppressed mate read 0 with the warning flag `False`, even
for the mate that over-defined the assembly when it was on: a check that reads
only codes passes it. `SetSuppression2(1, 1, None)` on a mate already on returned
`True` and did nothing visible, yet `GetSaveFlag` read straight before and
straight after it, nothing in between, went from `False` to `True` for the
assembly alone: the call itself marks it. SolidWorks 2026 (34.1.1) and 2024
SP5. See
[assemblies/02](entries/assemblies/02-mates-from-code.md#suppressed-mates-read-clean).

## 104. "No interference" after a gear change proves nothing without a half-pitch control

After a tooth-count change, gears left at their **old** phases clashed in one
train (4 interferences) and happened to clear in another (0). Put half a tooth
pitch off the new phase, both clashed (4 and 6). Run the check once at the
intended phase and once half a pitch off; only the pair of readings shows that
the check can see the mesh. SolidWorks 2026 (34.1.1) and 2024 SP5. See
[assemblies/11](entries/assemblies/11-change-a-mated-gear-train.md#a-whole-tooth-count-change-in-place)
and [assemblies/03](entries/assemblies/03-interference-detection.md).

## 105. The `Flip` a toothed ring gear's gear mate needs differs between versions; read the mate back

For a pinion inside a toothed internal ring gear, the `Flip` that `AddMate5`
needed for the pair to turn as it meshes was **opposite on SolidWorks 2026 and
2024**, and on each version, on opposite-sense shafts, it also differed
between spur and helical rings. Plain
annuli with no teeth, and external pairs, needed `Flip` False on both, so a test
on annuli misses it. No rule from what is known before the mate is made is right
on both versions. What does tell, in 52 of 52 cases on each version: read the
made mate back. It turns its gears as they mesh exactly when
`(IGearMateFeatureData.Reverse == the two IMateEntity2.EntityParams directions
point the same way) == internal`. Correct a wrong one by deleting it and adding
it again with the other `Flip`. Driven off its built phase, a wrong sense
interferes and a right one does not. A follow-up round found the same for
helical rings of the other hand and of 15°, a herringbone ring and a spur ring
with a shifted pinion (each opposite between the versions; these on one shaft
sense combination only), and `Flip` False for an external pair in every shaft
sense. There, the read marked no document, and it agreed with the drive read
straight after `AddMate5`, after a top-only rebuild, after a remake, after a
save and reopen, and under `CommandInProgress` (wrong-to-right remake under it
shown on 2026 only). A train mated right on 2024 and opened in 2026 kept its
stored `Reverse` and turned right (2024 to 2026 only; 2024 cannot open a 2026
file). Nor is the `Flip` stable for one ring on one version: on 2024 a ring
mate made straight after its pinion was moved 2 mm along its shaft (a put with
the other mates suppressed and a top-only rebuild) needed `Flip` True, where the
same mate made after a reopen, pinion unmoved, needed False; the cause (the
move, the put and rebuild, or the missing reopen) was not separated. Never
carry a `Flip` from one make to the next. The same holds for a 1 : 1 gear mate
between two components on one axis: the `Flip` that turned them together was
False on 2026 and True on 2024 in the case measured, and the read-back named it
on both ([assemblies/10](entries/assemblies/10-mate-a-gear-train-that-turns.md#a-1--1-gear-mate-between-two-components-on-one-axis)). See
[assemblies/10](entries/assemblies/10-mate-a-gear-train-that-turns.md#checking-a-gear-mates-sense-after-making-it).

## 106. A gear mate between non-parallel axes: the `Flip` does not tell its sense; read it back

`AddMate5` makes a gear mate between axes that meet at an angle or pass each
other, and it solves (status 1, nothing moves when it is made). But which way
it turns cannot be taken from `Flip`: on SolidWorks 2026, `Flip` False gave
`Reverse` False at 30°–90° between the own axes and True at 120°–150°, and the
right `Flip` was False for some meeting and skew pairs and True for others.
What told the sense in all 40 turned cases measured: the mate turns the two
components the same way about their `IMateEntity2.EntityParams` directions
exactly when `IGearMateFeatureData.Reverse` is True. Measured for meeting axes
at 30°–150° and skew axes at 60°–120° on plain cylinders (SolidWorks 2026
34.1.1), and with real teeth in three meshes on 2026 and 2024 SP5; outside
those ranges nothing is measured, and each entity pointed along its own
component's axis in every case. See
[assemblies/04](entries/assemblies/04-mates-between-non-parallel-axes.md#a-gear-mate-between-axes-that-are-not-parallel).

## 107. A gear mate holds its ratio relative to the line between the axes, not the fixed frame

In a planetary, a sun–planet gear mate is the mesh equation in the carrier's
frame: with the sun held and the carrier turned 30°, a sun–planet mate of equal
tooth counts turned the planet +60° in the fixed frame. So give a planet's gear
mate the **tooth ratio**. Mating each body to the sun at its absolute speed
ratio instead was accepted, mate by mate, and turned the planets wrong (−3.75°
where −15° was right) with interferences. One sun–planet mate per planet plus
one planet–ring mate drove the train with nothing over-defined. SolidWorks 2026
(34.1.1) only. See
[assemblies/10](entries/assemblies/10-mate-a-gear-train-that-turns.md#a-gear-mate-whose-axis-rides-a-carrier-planetary).

## 108. Component handles go stale after every `AddConfiguration2` and `ShowConfiguration2`, silently

After each add or show, every `IComponent2` held from before answered
`Transform2` with **None** and `IsFixed` with **False**, a fixed part's
included. No exception and no error code: a check such as "fix it unless
`IsFixed`" acts on a wrong answer. Re-fetch every component with
`IAssemblyDoc.GetComponentByName` after every add and show; those handles
answered correctly. Handles held across `DeleteConfiguration2` of a
configuration that was not active stayed good. SolidWorks 2026 (34.1.1) and
2024 SP5. See
[assemblies/13](entries/assemblies/13-assembly-configurations-from-code.md#component-handles-go-stale-on-every-add-and-show).

## 109. `SetSuppression2` per configuration straight after `AddConfiguration2` misreports both ways

With no rebuild after adding configurations, the first
`IFeature.SetSuppression2(0, 3, names)` on a mate **raised `0x80010105` and
still took effect**, and the second **returned False and did nothing**, in
every run that reached them (four on 2026, one on 2024 SP5). After a top-only
rebuild every call returned True and did what it said. Rebuild first, ignore
the return value, and read each flag back with `IsSuppressed2(3, names)`. See
[assemblies/13](entries/assemblies/13-assembly-configurations-from-code.md#a-mates-suppression-per-configuration).

## 110. A dimension's value per configuration: `GetSystemValue3` reads 0 until set, and `SystemValue` ignores the configuration

`IDimension.SetSystemValue3(m, 3, [name])` sets one configuration's value (it
returned 0, also for a configuration that was not active), and
`GetSystemValue3(3, names)` reads each without showing it. But before a
configuration has a value of its own, `GetSystemValue3` read **0** for it, and
`IDimension.SystemValue` read another configuration's 30 mm while the shown
one stood at 10 mm. Set every configuration's value before reading any, and
read with `GetSystemValue3` and the name. Linking the dimension to a global by
`IEquationMgr.Add2` instead returned −1 once several configurations existed.
SolidWorks 2026 (34.1.1) and 2024 SP5. See
[assemblies/13](entries/assemblies/13-assembly-configurations-from-code.md#a-distance-mates-value-per-configuration).

## 111. A section view's excluded components can be ignored at creation

`CreateSectionViewAt5`'s excluded-components array left the parts hatched on a
four-configuration assembly, under every option tried. Passing the same array
afterwards to `IView.GetSection`'s `SetExcludedComponents`, through `Invoke`
because late binding sees it as a property, worked. SolidWorks 2024 SP5
(32.5.0). See
[drawings/08](entries/drawings/08-section-views-from-code.md#excluding-components-after-the-fact-idrsectionsetexcludedcomponents).

## 112. Section hatching is missing until the drawing is force-rebuilt

Section views saved to PDF straight after creation had no hatching on any cut
face. `ForceRebuild3(False)` on the drawing before `SaveAs` filled it in;
`EditRebuild3` did not. SolidWorks 2024 SP5 (32.5.0). See
[drawings/08](entries/drawings/08-section-views-from-code.md#hatching-appears-only-after-forcerebuild3-on-the-drawing).

## 113. Mate entities read before a configuration switch go stale

Entities from an existing mate, read and then used after `ShowConfiguration2`,
gave `AddMate5` out code 1 but a mate with **no entities**, error 51, that
raised −2147417851 when selected. Delete it from a configuration where it is
suppressed, and read entities after switching. This is the mate-entity side
of §108. SolidWorks 2024 SP5 (32.5.0). See
[assemblies/07](entries/assemblies/07-configurations-that-hold-different-positions.md#read-the-entities-after-switching-configuration).

## 114. `ShowConfiguration2` can raise and still switch

On an assembly with an in-context part, `ShowConfiguration2` and the
`ForceRebuild3` after it raised "The server threw an exception" (−2147417851) on
some switches while the configuration did change. Catch it and read
`ActiveConfiguration.Name`. §109 saw the same exception from `SetSuppression2`. SolidWorks 2024 SP5 (32.5.0). See
[assemblies/07](entries/assemblies/07-configurations-that-hold-different-positions.md#showconfiguration2-and-forcerebuild3-can-raise-and-still-succeed).

## 115. In-context geometry is per part configuration, not per assembly configuration

Drawing views of two assembly configurations drew an in-context part at the
same size, the last one rebuilt. Give the part a configuration per state and set
each assembly configuration's `ReferencedConfiguration`. Reading the size from
the part document reported its own active configuration and hid the problem.
SolidWorks 2024 SP5 (32.5.0). See
[assemblies/14](entries/assemblies/14-in-context-part-across-configurations.md).

## 116. Equation calls refuse a virtual in-context part, but `Delete` does not

On a virtual in-context part with several configurations, `Add2`, `Add3` and
`SetEquationAndConfigurationOption` all returned −1; `Delete(0)` returned 0 and
removed the equation for good. Close without saving to get it back. Never delete
before an add has worked on that document. SolidWorks 2024 SP5 (32.5.0). See
[equations/01](entries/equations/01-global-variables-from-code.md#on-a-virtual-in-context-part).

## 117. A concentric mate with Lock rotation set stops the part turning, and a mate dump that skips it looks clean

A concentric mate can carry **Lock rotation** (the check box in its
PropertyManager). The part then cannot turn about that axis, and nothing in the
tree says so: the feature is still `MateConcentric`, `IMate2.Type` 1, error code
0. The walk in [assemblies/06](entries/assemblies/06-read-every-mate.md) does
not try `LockRotation`, so its dump shows such a mate as answering only
`MateAlignment`, and a reader concludes the part is free to spin.

What it looked like on SolidWorks 2024 SP5 (32.5.0): a shaft with a D flat sat
in a bore with a matching flat, the two flats about 120° apart around the axis.
The shaft was held to the bore by a concentric with Lock rotation set (the shaft
in one flexible sub-assembly, the bore in another, the concentric at the top
level). A parallel mate (`AddMate5` type 3) between the two flats, with
alignment 2 and again with 1, returned status 1 and moved nothing. After
`ForceRebuild3(True)`, the new mate and the locked concentric read
`GetErrorCode2` 51, and `GetWhatsWrongCount` read 6. The `EditRebuild3` run
right after the first add had left every code at 0. Only the forced rebuild
showed the errors. An angle mate (type 6) set to the flats' **current** angle
returned status 5 (over-defined), with 51 on it and on the concentric. Deleting
the added mate brought every code back to 0. Unticking Lock rotation was the fix.

**The tell:** a mate that asks for the position the part is already in is
refused as over-defined. The freedom it would take is already taken. Before
suspecting the solver, read `LockRotation` on every `MateConcentric` that
touches the part:

```python
d = call(f, "GetDefinition")             # f: a MateConcentric feature
lock = getattr(d, "LockRotation", "?")
```

See [assemblies/06](entries/assemblies/06-read-every-mate.md#a-concentrics-lock-rotation)
for the run.

## 118. `ISurface.GetBSurfParams3` needs its `VP0` from `ISurface.Parameterization2`; with Nothing, SolidWorks ended inside the call

`GetBSurfParams3(WantCubic, WantNonRational, VP0, Tolerance, out Sense)` types
`VP0` as a plain `IDispatch` in the type library, so Nothing goes through. The
SolidWorks API help, as quoted by its search index, says: "Before calling this
method, call ISurface:Parameterization2 to populate VP0", and its C# example
passes the result of `Parameterization2` with a `Tolerance` of 0.01 ("the allowed
deviation, in metres; default 0.01").

What happened without it, on SolidWorks 2026 (34.1.1), from Python over pywin32:
`GetBSurfParams3(False, False, VARIANT(VT_DISPATCH, None), 1e-10, sense)` on a
lofted B-spline face ran for 19.2 s and then failed with `0x800706BE`, "The
remote procedure call failed": SolidWorks had ended. **One observation, with
confounds**: `Tolerance` was also 1e-10 rather than 0.01; the part read was not
the saved file opened fresh but a copy already open in SolidWorks with unsaved
changes (opened read-only for viewing, its view changed); another SolidWorks
session and parallel builds were running, and the machine was reported short of
memory at the time; and an access violation in `slduiu.dll` was reported logged
then. None of these was examined further. So Nothing is not proven to be the cause on its own. The
documented requirement is the fact; the crash is why it is worth obeying.

With `VP0 = surface.Parameterization2` (a zero-argument member, reached by
attribute access) and `Tolerance` 0.01, the same call on the same face returned
an `IBSurfParamData` in about 0.01 s in each of the three later runs; in the
last, the surface it described was exact (the second stopped at
`GetControlPoints(0, 0)`, the third's check failed on the point layout). Never pass Nothing; if `Parameterization2` returns nothing,
stop rather than call `GetBSurfParams3`. Code and evidence:
[entries/reading/17](entries/reading/17-read-exact-b-spline-geometry.md).

## 119. `IBSurfParamData.GetControlPoints` is 1-based, answers an empty array out of range, and on 2026 `Row` runs to `ControlPointColumnCount`

`IBSurfParamData.GetControlPoints(Row, Column)` (from
`ISurface.GetBSurfParams3`) gives one control point per call. Two things about its
indices fail silently, seen on SolidWorks 2026 (34.1.1) from Python over pywin32:

- **It is 1-based, and out of range it returns an empty array, not an error.**
  `GetControlPoints(0, 0)` came back empty.
- **The bounds are swapped against the counts' names.** The SolidWorks API help, as
  quoted by its search index, says "1 <= index of row <= ControlPointRowCount",
  likewise for columns, and that "The U direction of surface is in the row
  direction". What SolidWorks 2026 did: `ControlPointColumnCount` held the u pole
  count (`len(UKnots) - UOrder`) and `ControlPointRowCount` the v pole count, and a
  point came back only for `Row <= ControlPointColumnCount` and
  `Column <= ControlPointRowCount`. Looping as the help words it gave 16 points from
  a surface of 4 × 98 poles (counts: 98 rows, 4 columns) and 9,604 from one of
  179 × 98 (98 rows, 179 columns); every other call returned an empty array.
  `Row` did index u: a surface rebuilt with `Row` as u matched SolidWorks' own
  `ISurface.Evaluate` to 2.4e-13 mm, with `Column` as u it was hundreds of
  millimetres off.

What to do: take the pole counts from the knots, `n_u = len(UKnots) - UOrder` and
`n_v = len(VKnots) - VOrder`; check that they are the same pair as the two counts;
loop `Row` 1..`n_u` and `Column` 1..`n_v`; and **fail on any call that does not
return exactly `ControlPointDimension` numbers**. A reader that appends whatever
comes back loses most of the surface without a word. Only 2026 was tried; whether
2024 or 2025 swap the counts too is not known, and other bindings were not tried.
Code and evidence: [entries/reading/17](entries/reading/17-read-exact-b-spline-geometry.md).

## 120. Editing a part the open assembly uses locks the assembly, and AddDimension2 on a hidden part crashed SolidWorks

Code that edits the sketch or features of a part through that part's own
document, while an open assembly uses it, left the assembly showing "One of
the components of this assembly is in rollback state. The assembly is
inaccessible now." The user could then select nothing and had to restart.
SolidWorks 2024 SP5 (32.5.0), twice:

- **`InsertRefPlane` and `ChangeSketchPlane`** on a part opened with `OpenDoc6`.
- **`EditSketch` then `AddDimension2`** on a part open hidden as a reference.
  This one also **crashed SolidWorks in `slduiu.dll`** (0xc0000005). The call
  came back as `com_error` -2147417851 (0x80010105, "The server threw an
  exception").

`ISketchManager.InsertSketch(True)` did not leave the sketch on the hidden
part. `EditRebuild3` cleared `GetActiveSketch2`, but the lock still appeared
later.

What to do instead:
- Do not edit sketches or features of a part an open assembly uses.
- Change sizes through an existing driving dimension, or ask the user.
- Treat 0x80010105 as a crash: stop writing, and have the user save and restart.

See [assemblies/15](entries/assemblies/15-edit-a-part-the-open-assembly-uses.md).

## 121. After an `Equation(i)` put, `EditRebuild3` can leave the geometry as it was

On SolidWorks 2024 SP5 (32.5.0), three gear parts each had a backlash global
changed with the indexed put `IEquationMgr.Equation(i) = text` (the
`_put_indexed` route in
[connect/02](entries/connect/02-attach-from-python.md#setting-an-indexed-property)),
and `Equation(i)` read the new text back in every one. `IModelDoc2.EditRebuild3`
then ran on each part, with no feature errors and one solid body afterwards, and
the parts were saved. In one part a bore-diameter global changed in the same
batch did reach the geometry: the bore measured Ø8.35 mm afterwards. **The
backlash change did not**: the part's volume read the same to 0.001 mm³ before
and after (8981.381 mm³ in one part), and nothing reported a problem.

A later pass ran `ForceRebuild3(False)` on each part with nothing else changed.
Two of the three parts changed volume, by 39.15 mm³ and 39.69 mm³. The third
part's geometry does not depend on that global, and its volume did not change.
Parts whose globals had been set by a routine that ends in `ForceRebuild3(False)`
showed no change under the same check. This run did not check whether the
difference is that the bore dimension is linked to its global directly while
the backlash reaches the teeth only through other equations.

After changing equations, rebuild the **part** with `ForceRebuild3(False)`, as
[equations/01](entries/equations/01-global-variables-from-code.md) does. Do
not do this on an assembly: see [§93](#93-forcerebuild3false-on-an-assembly-marks-every-component-modified).
Reading the equation back proves only the text. To notice the problem, measure
something the change should move, such as the volume from
[reading/10](entries/reading/10-mass-properties-as-an-oracle.md), before
and after.

## 122. `EditSuppress2` suppresses a mate in the active configuration only

On SolidWorks 2024 SP5 (32.5.0), a top assembly had two configurations. A
concentric mate in it was selected with `IFeature.Select2(False, 0)` and
suppressed with `IModelDoc2.EditSuppress2` (reached by attribute access, see
[§55](#55-a-zero-argument-member-that-returns-nothing-or-an-array-comes-back-uncalled)). The call returned
`True` and `IFeature.IsSuppressed` read `True`, and the active configuration
rebuilt with no mate errors. **The other configuration still had the mate
on**. When that configuration was checked later, the mate reported
`GetErrorCode2` 51, because the face it used had since been suppressed in the
part.

`IFeature.SetSuppression2(0, 2, None)` (2 is `swAllConfiguration`) returned
`True` and suppressed the mate in both configurations. After
`ShowConfiguration2` and a rebuild, each configuration read `IsSuppressed`
`True` and no mate errors.

To change a mate's suppression in every configuration, use
`SetSuppression2(action, 2, None)` rather than selecting it and calling
`EditSuppress2`. For named configurations see
[assemblies/13](entries/assemblies/13-assembly-configurations-from-code.md#a-mates-suppression-per-configuration).
In either case, read the result back in each configuration.

## 123. `SetSystemValue3(v, 2, [name])` does not set that configuration

`IDimension.SetSystemValue3`'s second argument `2` is
`swSetValue_InAllConfigurations`; the name list does not narrow it. A distance
mate's dimension given four values in turn, each as `SetSystemValue3(v, 2,
[its configuration])`, read back by `GetSystemValue3(2, names)` as
`[0, 40.5, 0, 0]` mm: the last value, in the active configuration, and 0 for
the rest (§110). Use `3` with the names, or show each configuration and use `1`
with `None`, which put 55.5, 55.5, 48.0 and 40.5 mm where they belonged.
SolidWorks 2024 SP5 (32.5.0). See
[assemblies/13](entries/assemblies/13-assembly-configurations-from-code.md#a-dimensions-value-in-this-configuration-or-in-all).

## 124. On SolidWorks 2024, mates read warning 51 after a drag, and a flexible sub-assembly can keep one

A drag with the drag operator that did carry through a differential's gear
mates left every mate of the parts it moved at `GetErrorCode2` 51 with the
warning flag `True` (eleven mates, and twenty with a lock engaged); putting
the recorded frames back and `EditRebuild3` cleared them all. In a top
assembly, a flexible sub-assembly's component stayed in What's Wrong with 51
(warning) after failed mates near it were deleted; `ForceRebuild3(True)` did
not clear it, and putting its `IComponent2.Solving` to rigid and back to
flexible did, **but re-solved its parts to other angles** (175.9°) until their
frames were put back. As in §95, 51 is the number 2024 gives for many mate
states; read the warning flag, and record frames before anything that solves.
SolidWorks 2024 SP5 (32.5.0). See
[assemblies/05](entries/assemblies/05-test-motion-with-the-drag-operator.md#a-bevel-differential-and-a-planetary-on-2024)
and [assemblies/18](entries/assemblies/18-flexible-sub-assemblies.md).

## 125. A drive or a drag in one configuration moved components in the others

In an assembly with four configurations and gear mates on in all of them, a
temporary drive mate turned in one configuration and deleted, and drags undone
by `Transform2` puts in one configuration, each left components moved in
**every** configuration, including a gear that the drive did not turn in its
own configuration; a relative angle that had read 236.6°, 287.9°, 236.6° and
91.7° across the four read 287.9° in all of them. Re-putting a recorded frame
for every component in every configuration fixed it, but took two rounds: the
first round's puts in later configurations disturbed earlier ones once. Which
step moved the other configurations was not separated. Record every
configuration's frames before driving or dragging, restore in a loop until a
verify pass is clean. SolidWorks 2024 SP5 (32.5.0). See
[assemblies/17](entries/assemblies/17-turn-a-mechanism-with-a-temporary-drive.md#putting-every-configuration-back).

## 126. `cmd.exe /c start "title" …` from WSL puts a "Windows cannot find" box on the screen

The quotes round `start`'s window title did not survive the trip from a WSL
shell, so `start` took the title for the program, failed, and showed a modal
"Windows cannot find '<title>'" box on the user's desktop; nothing was
started. `powershell.exe -NoProfile -Command "Start-Process -FilePath
python.exe -ArgumentList … -WorkingDirectory … -WindowStyle Hidden"` started
the same process hidden, with no box. `cmd.exe /c start "" <exe>` (an empty
title) started SolidWorks but did not return to WSL within 450 s. See
[connect/10](entries/connect/10-driving-from-outside-windows.md#launching-a-hidden-helper-from-wsl-not-cmdexe-start-title).

## 127. A Toolbox part's own mate reference fails once its face changes, and the component shows error 51

A Toolbox part carries a `MateReference` feature (`GetTypeName2`
`PosGroupFolder`, in a `MateReferences` folder). After a copy's bore was
changed, the part's feature walk read it at error 51, and the **assembly's**
walk read the component itself as a `Reference` feature at error 51, while every
mate read clean. Deleting the part's `MateReference` (`FeatureByName`,
`Select2`, `EditDelete()`) cleared both. SolidWorks 2024 SP5 (32.5.0). See
[assemblies/09](entries/assemblies/09-keep-an-edited-toolbox-copy.md#the-toolbox-mate-reference-that-failed-afterwards).

## 128. A face ID set with `SetFaceId` was gone after the part was saved as a copy and reopened, though it survived a rebuild

The remarks for `IFace2.SetFaceId` and `GetFaceId` in the help installed with
SolidWorks 2026 say: "Face IDs are saved with the document, but face IDs are
removed whenever the document is rebuilt." On SolidWorks 2026 SP1.1 (34.1.1),
from compiled C#, it was the other way round:

- IDs stamped on a body's faces (copied with `IBody2.Copy2(true)`, inserted with
  `IPartDoc.CreateFeatureFromBody3`) were still there after `ForceRebuild3(false)`
  in the same session, and SolidWorks had copied them onto the knit solid and
  the offset surfaces made from those faces (§129).
- After the part was saved as a copy (`IModelDocExtension.SaveAs3`, silent +
  copy) and the copy opened with `OpenDoc6`, **every** face of the solid and of
  four offset sheets read `GetFaceId` 0.

So code that relies on the IDs to map faces in `IFeature.SetBody2(body, true)`
must keep its own record of which face is which (points on each face, say) and
stamp the old faces again right before every `SetBody2`; done that way, the
swap after the reopen worked in full. A swap after a reopen **without**
re-stamping was not run; with `ApplyUserIds` false (no mapping at all) the swap
returned true and the features on the swapped faces errored, which is what it
would be expected to look like. Only a `SaveAs3` copy reopened was tested, not a
`Save3` of the same document. See
[entries/surfacing/05](entries/surfacing/05-replace-an-imported-body-in-place.md).

## 129. SolidWorks copies a stamped face ID onto the knit solid and onto offset surfaces of that face, so it is no longer unique

The `SetFaceId` remarks advise checking that an ID is unique in the model
before setting it. On SolidWorks 2026 SP1.1 (34.1.1), an ID stamped on a face of
an imported sheet was, after `InsertSewRefSurface` and a few
`InsertOffsetSurface(0.0, false)` features, on several faces at once: the
original sheet's face (seen with the tree rolled back past the knit), the
matching face of the **knit solid**, and the face of **each distance-0 offset
surface** made from that face. One ID read on 3 faces of the model with the tree
rolled forward. `InsertSewRefSurface` and `InsertOffsetSurface` carry the IDs
over by themselves; nothing in the code set them there.

A check of the form "this ID is on at most one face of the model" therefore
refuses to re-stamp the old faces before `IFeature.SetBody2` as soon as
anything has been built on them; it stopped the first run here before
`SetBody2` was reached. Check instead that the ID is on no other face of the
body being stamped and on no body that is not derived from that feature, and
record where it is. See
[entries/surfacing/05](entries/surfacing/05-replace-an-imported-body-in-place.md).

## 130. `LoadFile4` from Python never returned on SolidWorks 2026 SP1.1, and the next import after an abandoned call crashed SolidWorks

On SolidWorks 2026 SP1.1 (34.1.1), from Python 3 over pywin32,
`ISldWorks.LoadFile4(path, "r", Nothing, err)` on a STEP file of one sheet body
(late-bound: `Nothing` passed as `VARIANT(VT_DISPATCH, None)` and `err` as
`VARIANT(VT_BYREF | VT_I4, 0)`; early-bound: `None` and `0`) **imported the file and never returned**:
SolidWorks showed the new part, stayed idle and answered other clients, and the
call was still blocked when a watchdog ended the script (after 300 s, 300 s
and 180 s). This
happened three times, late-bound (dynamic dispatch) and early-bound (a makepy
wrapper), with 3D Interconnect on and off.

Worse, after a caller had abandoned a hung `LoadFile4`, the **next**
`LoadFile4` in that SolidWorks session answered error 1 within 0.1 s and
SolidWorks crashed within a second (Application Error 1000, `c0000005` in
`mfc140u.dll`). Twice. A system option changed with `SetUserPreferenceToggle`
just before was back at its old value after the restart.

From compiled C# (early-bound .NET, one STA thread) on the same machine and
revision, `LoadFile4(path, "r", importStepData, ref err)`, with the
`ImportStepData` from `ISldWorks.GetImportFileData(path)`, returned in 2.2-5.6 s on
all 28 calls, over two runs. **Three things differ** between the routes: the
binding, the import data (`Nothing` against `ImportStepData`), and the host
(the C# ran in a worker with a COM message filter and a heartbeat that pumps
its thread during outgoing calls). These runs do not separate them. Until someone does: import STEP from compiled C# with
`GetImportFileData`'s data, and after any hung import restart SolidWorks before
the next one. See
[entries/files/01](entries/files/01-batch-convert-step.md) and
[entries/surfacing/05](entries/surfacing/05-replace-an-imported-body-in-place.md).

## 131. With 3D Interconnect on, a STEP opens as a linked `MBimport` feature, not as a plain imported surface

On SolidWorks 2026 SP1.1 (34.1.1), with the system option
`swMultiCAD_Enable3DInterconnect` (toggle 691) on, which was this install's
setting, `LoadFile4` of a STEP holding one sheet body made a part whose only
feature with faces was `<file>.step<1> ->`, `GetTypeName2` **`MBimport`**: 3D
Interconnect's linked import, the arrow marking an external reference to the
STEP. With the toggle off (and `swImportAutoRunImportDiagnostics`, 291, off as
well), the same file came in as `Surface-Imported1`, type **`RefSurface`**, with
no reference arrow.

Code that expects an imported body it can work on as a plain feature (for
example `IFeature.SetBody2`, which its help ties to imported geometry) should
read `GetTypeName2` after the import and stop on `MBimport`. To turn the option
off from code, read both toggles first with `GetUserPreferenceToggle`, set them
with `SetUserPreferenceToggle` only around the `LoadFile4` call, and restore and
read back the originals in `finally`: they are the user's system settings.
`SetBody2` on an `MBimport` feature was not tried. See
[entries/surfacing/05](entries/surfacing/05-replace-an-imported-body-in-place.md).

## 132. `InsertReferencePoint` along a curve by percentage takes 0 to 100, and 0.5 puts the point at 0.5 %

`IFeatureManager.InsertReferencePoint(swRefPointAlongCurve, swRefPointAlongCurvePercentage, value, 1)`
on a selected edge, SolidWorks 2026 SP1.1 (34.1.1), compiled C#: with `value`
**0.5** it made a reference point without complaint, 0.0050 of the way along the
edge by arc length (22.5 mm from the midpoint); with **50** it made one at
0.50000000 of the way, 1e-7 mm from the edge's midpoint. The value is a
percentage, not a fraction, and a fraction is accepted silently. Read the point
back (`IRefPoint.GetRefPoint` from `GetSpecificFeature2`, metres) and check it
against the edge. See
[entries/surfacing/05](entries/surfacing/05-replace-an-imported-body-in-place.md).

## 133. Native STL export writes the active document, not the one you call SaveAs3 on

On SolidWorks 2026 (34.0.0), `doc.SaveAs3("…\\x.STL", 0, 3)` on a part returned
`0` but exported whatever document was **active**. An assembly had been loaded
invisibly by opening a part with an in-context reference to it. After that part
was closed, the assembly was active, and `ISldWorks.OpenDoc` on a part already
loaded through it returned the part without activating it. Each STL call then
wrote one file per assembly component, named `x - <component>-<n>.STL`, and
nothing at `x.STL`. The `.STEP` call on the same `doc` wrote that part
correctly, so the two formats disagree.

Before an STL export, call `ISldWorks.ActivateDoc(title)` and check that
`ISldWorks.ActiveDoc` has the part's title. Afterwards, confirm a file exists at
the exact path you passed. A `" - "` in the output names is the symptom. Seen
from pywin32, but the trap is in the translator, not the binding. Details:
[entries/files/07](entries/files/07-export-a-part-to-stl-natively.md).

## 134. `ModifyDefinition` on a Boundary Surface turns it into a capped solid

`IFeature.ModifyDefinition(data, doc, null)` with a Boundary Surface's own
feature data (`IBoundaryBossFeatureData` from `GetDefinition`) returned `True`,
raised nothing, left `GetErrorCode2` at 0 — and turned the open sheet into a
**solid**: faces 1 → 3 (two planar end caps), sheet bodies 1 → 0, solid bodies
0 → 1, area 188,544.5 → 202,844.4 mm². It does so **with nothing changed**, and
with or without `AccessSelections` first. `AccessSelections` followed by
`ReleaseSelectionAccess()` alone left the surface as it was. The data has no
property for surface against solid or for capped ends; its readable properties
were the same before and after. On a Boundary Surface built against a revolve,
the same commit swallowed a face the revolve's size into the new solid as well.

Read a Boundary Surface's data if you need to, but never commit it, and count
bodies after any `ModifyDefinition` on one.

It can also fail outright. On a Boundary Surface whose two direction-1 curves
were both edges, `SetGuideTangencyType` then `ModifyDefinition` returned
**False** — with and without `AccessSelections` — and left the feature at
`GetErrorCode2` 1 with **0 faces** (`p13_fairing-20261103-041711`, `-041920`).

SolidWorks 2026 (34.0.0), runs
`p10c_modify-20261103-042859` (access and release: unchanged),
`-042906` (modify only: capped), `-042914` (access and modify: capped),
`p11_nose-20261103-040238`. See
[surfacing/06](entries/surfacing/06-boundary-surface-from-code.md). The same
family as §61: a call that answers success and changes the body type.

## 135. A Boundary Surface's Tangency or Curvature to Face set from code never reaches the feature

**Observed, cause not established.** A Boundary Surface made from code with a
revolve's end edge as its first profile, and
`IFeatureManager.SetNetBlendCurveData(0, 0, 4, …)` (curvature to face) or
`(0, 0, 3, …)` (tangency to face), built with error 0 and came out identical to
six digits to tangency 0: the same 2.1029° kink across the joint. The value was
stored: read inside `AccessSelections`,
`IBoundaryBossFeatureData.GetGuideTangencyType(0, 0)` gave 4 or 3. No lever
tried applied it: `applyToAll` False, plain marks, the edge picked by point,
five setter call styles, a solid's edge instead of a sheet's, and the condition
written afterwards with `SetGuideTangencyType` and committed (which also hit
§134). The direction influence in `SetNetBlendDirectionData` **does** change the
shape, so the call's data is used.

Two traps sit in front of this one. Outside `AccessSelections` every getter
reads 0 whatever was set, which looks like "not stored"; and the per-curve
`GetTangentInfluence` reads −1.0 until set, separately from the per-direction
`D1CurveInfluence`.

**The PropertyManager check (by hand, 2026-11-03).** On such a part, Edit
Feature showed the edge's end condition as **None**, although
`GetGuideTangencyType(0, 0)` read 4. So that getter does not report what the
feature applies, and the value from code never reached it. Set by hand to
Curvature To Face, SolidWorks warned *"The guide or profile curve's tangent at
the constrained point(s) does not match the tangent of the constraint. The
discrepancy will be propagated."* On one part the condition stuck and the joint
got worse: 1.52° at the guides, unchanged, and 3.04° between them, from 2.10°.
On another it silently reverted to None. The conflict is the **guides**: they
are open curve files, so their natural ends lean at the joint (§65).

**What works instead (G1, not G2).** Leave the condition at None and make the
geometry agree. Write the revolve's profile as a sketch spline
(`CreateSpline2`, which keeps the end slope), and add profiles packed just aft
of the joint (+0.3, 1, 3, 10, 30 mm), with the guides through their rows. The
kink fell to 0.017°, against 1.87° unpacked. A curvature step of about
0.003 /mm remains. Packing only the guides' rows removed the step at the
guides (0.003°) but left 0.62° between them.
A second fixture behaved the same: a fairing with tangency or curvature to
face on both its direction-1 edges was identical to seven digits to one with
none, with 16 or 64 sections (a 3.2–4.7° kink at both edges).
SolidWorks 2026 (34.0.0), runs `p11_nose-20261103-035854`, `-040039`,
`-040333`, `-040739`, `-042911`, `-042950`, `-043530`;
`p13_fairing-20261103-042019`, `-042108`; the hand check
`p11_handcheck-*` and the packed geometry `p11_nose-20261103-115242`,
`-115417` (Plane-Builder results). See
[surfacing/06](entries/surfacing/06-boundary-surface-from-code.md#what-it-does-not-do).

## 136. `GetErrorCode2` and `GetWhatsWrong` put their outs in the VARIANTs, not in a tuple

Through pywin32, `IFeature.GetErrorCode2(VARIANT(VT_BYREF | VT_BOOL, False))`
returned the error code as a **plain int** and wrote the warning flag into the
VARIANT's `.value`; code that unpacks a tuple fails or reads the wrong thing.
`IModelDocExtension.GetWhatsWrong` with three `VARIANT(VT_BYREF | VT_VARIANT,
None)` outs returned a bare `True`, with the features, codes and warnings in the
three VARIANTs (all empty on a part with nothing wrong). Accept both forms:

```python
def error_of(self, feature: Any) -> Dict[str, Any]:
    """``IFeature.GetErrorCode2``: 0 is clean (API-LEDGER, Airfoil Converter)."""
    flag = out_bool()
    res = call(feature, "GetErrorCode2", flag)
    if isinstance(res, tuple):
        code, warning = int(res[0]), bool(res[1])
    else:  # pywin32 writes the by-reference out into the VARIANT, and returns the code alone
        code, warning = int(res), bool(flag.value)
    return {"feature": str(call(feature, "Name")), "type": str(call(feature, "GetTypeName2")),
            "code": code, "warning": warning}
```

SolidWorks 2026 (34.0.0), the Plane-Builder probe harness, run
`p10_boundary-20261103-032408`. The run's record keeps the normalised result,
so which form came back is from the write-up of that run, not the record. See
[surfacing/06](entries/surfacing/06-boundary-surface-from-code.md). The `whats_wrong` reader in
[assemblies/02](entries/assemblies/02-mates-from-code.md) accepts both forms the same way.

## 137. A closed curve file is periodic, and a corner at its seam is rounded away

Repeat the first row as the last and SolidWorks 2026 fits one **periodic**
cubic through the loop, not an open spline that happens to close. The seam is
always G2. So a corner placed at the seam row — a V keel, say — is not kept at
any angle: corners of 16–102° all came out with a 0.000° turn, the curve
swinging up to 0.88 mm outside the V, and a Boundary Surface over those sections
had no keel at all. A guide lying exactly on the corner did not help. Cut the
section at the corner into open pieces and join them, or end the file 0.0001 mm
short of closing (that gave a natural, clamped spline and kept the corner). Do
not assume a closed file's seam behaves like the end of an open one, in either
direction. SolidWorks 2026 (34.0.0), Plane-Builder probe runs
`p9_creases-20261103-040014` and `-043213`. See
[curves/01](entries/curves/01-sldcrv-file-format.md#closed-curves).

## 138. On the Right Plane, sketch x is model −Z

A sketch on the Right Plane reads, through `ModelToSketchTransform` by columns
(§10), sketch x = model **−Z**, sketch y = +Y, normal +X. A point drawn at
sketch x = +60 mm is at model Z = −60. [surfacing/02](entries/surfacing/02-axis-conventions.md)
said "Z right" until 2026-11-03; code written from that table puts a profile on
the Right Plane mirrored front to back. Put model points through the sketch's
own transform rather than mapping axes by hand. SolidWorks 2026 (34.0.0),
Plane-Builder probe run `p11_nose-20261103-035854`.

## 139. An edge held across a delete and rebuild goes stale: `RPC_E_DISCONNECTED`

An `IEdge` fetched before a feature was deleted and the part rebuilt raised
**`0x80010108 RPC_E_DISCONNECTED`, "The object invoked has disconnected from its
clients"** on its next `Select4`. Nothing was wrong with SolidWorks, which
carried on with the next probe. Fetching the edge again after the change fixed
it. Do not keep `IEdge` (or face) objects across a delete, an insert or a
rebuild; keep what finds them (the feature, and where the edge is) and look them
up again. SolidWorks 2026 (34.0.0), Plane-Builder probe runs
`p9_creases-20261103-040530` (failed) and `-041135` (the edge fetched again per
attempt: built).

The same family as §108 and §113, where component handles and mate entities go
stale after a configuration change.

## 140. `ISurface.EvaluateAtPoint` returned `None` on points off the face's own edge

Points read off an edge's curve (`IEdge.GetCurve`, `GetCurveParams2`,
`ICurve.Evaluate2`) and handed to `ISurface.EvaluateAtPoint` of a face that edge
bounds came back `None`, and the code that indexed the result
raised `TypeError: 'NoneType' object is not subscriptable`. Projecting each
point onto the face first with `IFace2.GetClosestPointOn`, and evaluating
there, worked. Check for `None` before indexing anything `EvaluateAtPoint`
returns. Why those points were refused (a tolerance, or the edge lying on the
face's boundary) was not established. SolidWorks 2026 (34.0.0), Plane-Builder
probe run `p11_nose-20261103-034016`.

## 141. Sketch inference moves lines drawn from code

With a sketch open, `ISketchManager.CreateLine` for a line 2.2° off horizontal
made it **exactly horizontal**: SolidWorks added a Horizontal relation, as it
would for a user's mouse, and one end moved 0.395 mm. Nothing reported it; the
sketch read back 0.395 mm off what was drawn and its corner 50.0° instead of
47.763°. With `ISketchManager.AddToDB = True` while drawing (restored after)
the same calls came out exactly as given. Lines far from horizontal or vertical
were not moved. Set `AddToDB` for any sketch drawn from computed points, and
read it back if it matters. SolidWorks 2026 (34.0.0), Plane-Builder probe runs
`p1_sketch_read-20261103-043300` (moved) and `-043327` (with `AddToDB`). See
[reading/18](entries/reading/18-read-a-sketch-as-one-ordered-loop.md).

## 142. An extrusion from a plane offset to −Z still grows toward +Z

`InsertRefPlane(8 | 256, d, …)` from the Front plane puts the plane at Z = −d,
but its sketch still faces +Z, and `FeatureExtrusion3` with the arguments of
[features/01](entries/features/01-boss-extrude.md) extrudes along the sketch
normal. A box sketched at Z = −150 to be 200 mm deep came out from −150 to
**+50**, out through the front of the part, with no error. The flip moves the
plane; it does not turn its sketch over. Sketch on the face the body grows away
from in +Z, or check a body's extent after making it. SolidWorks 2026
(34.0.0), Plane-Builder probe runs `p6_bodies-20261103-041327` and `-041508`.

## 143. An extrusion kept as its own body is typed `ICE`, like a cut

`FeatureExtrusion3` with Merge (the eighteenth argument) `False`, made while
another solid body existed, reported `GetTypeName2` **`ICE`** — the type name
a cut extrude has — and still added a solid body. The first such extrusion in
the part, made with no body there yet, was `Extrusion`. Code that tells bosses
from cuts by type name, or finds "the extrusions", gets these wrong. Ask the
feature for its faces and bodies instead
([reading/19](entries/reading/19-bodies-of-a-feature-and-their-tessellation.md)).
SolidWorks 2026 (34.0.0), Plane-Builder probe run `p6_bodies-20261103-041508`.

## 144. Saving a part view as PNG drops the zebra stripes; `SaveBMP` keeps them

With `IModelView.DisplayZebraStripes = True` (it reads back True) on a part,
`IModelDocExtension.SaveAs(path.png, 0, 3, null, out, out)` returned `True` and
wrote a shaded picture **without** the stripes; so did a `.jpg` three seconds
later. `IModelDoc2.SaveBMP(path, 0, 0)` wrote the graphics window as drawn,
stripes included (a 3440 × 1241 BMP); convert it yourself. To hide curves,
planes and sketches for the shot, `IModelDocExtension.SetUserPreferenceToggle(198,
0, True)` (`swViewDisplayHideAllTypes`, read from `swconst.tlb`), and put it back
after. SolidWorks 2026 (34.0.0), Plane-Builder probe run
`pz_capture-20261103-032233`; the stripes' presence and absence were judged by
looking at the files. Turning on zebra stripes and saving the window changes the
user's view: do it only on a document your program owns.

## 145. Pick a surface body by ray, not by point; and `PreTrimSurface` clears the selection

`IModelDocExtension.SelectByID2("", "SURFACEBODY", x, y, z, …)` at a point
lying exactly on a sheet (projected onto it with `IFace2.GetClosestPointOn`)
returned **False** every time and selected nothing.
`IModelDocExtension.SelectByRay(start, direction, 0.0005, 75, True, mark, 0)` —
type 75 `swSelSURFACEBODIES`, from 3 mm before the point — selected the same
body every time. By name (`SelectByID2(body.Name, "SURFACEBODY", 0, 0, 0, …)`)
works when you want the whole body; a piece of a body about to be trimmed has
no name, so the ray it is.

In the same command, `IFeatureManager.PreTrimSurface` **empties the
selection** (2 → 0): the tools are selected before it, the pieces after it.
With nothing selected before it, `PostTrimSurface` made no feature. SolidWorks
2026 (34.0.0), Plane-Builder probe runs `p12_junction-20261103-043842` and
`-040255`. See [surfacing/07](entries/surfacing/07-trim-a-surface-from-code.md).

## 146. Combine and Trim features report no faces

`IFeature.GetFaces` on a `CombineBodies` feature and on a `TrimRefSurface`
feature returned **nothing** (0 faces) while each had done its job: the combine
had made one solid of two, the trim had removed 5,058.8 mm² of sheet. A check
that a feature "made faces" — the usual cheap test — deleted good trims in one
run. Judge these by the bodies: count them, and sum the sheets' areas before
and after. SolidWorks 2026 (34.0.0), Plane-Builder probe runs
`p12_junction-20261103-043842` and `-040027`. See
[features/14](entries/features/14-combine-solid-bodies.md),
[surfacing/07](entries/surfacing/07-trim-a-surface-from-code.md).

## 147. A loft without guide curves does not reliably follow reloaded profiles

**Observed, cause not established.** A loft through two closed profiles and
nothing else, solid or surface, was reloaded in place from shape A to shape B
and back to A. Every curve's stored `PointArray` equalled its file, every
feature read `GetErrorCode2` 0 and `EditRebuild3` returned True — and the loft
was not back on A: up to **10.33 mm** off, the body 16,500 mm³ light.
`ForceRebuild3(False)`, and reopening the part and forcing a rebuild, changed
nothing. On a second pair of shapes it did not even follow A → B (0.83 mm off).
**The same loft with two guide curves through the profiles' own leading- and
trailing-edge rows came back exactly**: volume equal to 8e-11, in five
route-runs on both pairs. A Boundary Surface over the fuselage curves in the same
parts came back exactly every time; one with leading- and trailing-edge guides
over the fin came back to its own 0.03 mm.

Nothing reports this; only measuring the surface after the push does. Give a
loft that will be reloaded guide curves, and measure it after each push.
[curves/04](entries/curves/04-reload-curve-in-place.md)'s "the loft followed"
was a loft with guides.

A related caution from the same runs: **fresh builds of the same files are not
bit-identical.** One combined part measured 5,479,315.146 and 5,479,316.598 mm³
built twice from the same curves (guided), and 5,479,200.165 and 5,479,276.9
unguided. Compare a reloaded part with a fresh build to about 2e-6, not 1e-9.
SolidWorks 2026 (34.0.0), Plane-Builder probe runs
`p12_junction-20261103-040514`, `-040701`, `-041027` (the failures),
`-044202` (the second pair, unguided), `-043842`, `-043955`, `-044130`,
`-041351` (guided). See [features/12](entries/features/12-guided-loft.md).

## 148. Breaking external references leaves them listed; the status changes, not the count

Three parts in an open assembly each had one in-context reference to another
assembly. `IModelDocExtension.ListExternalFileReferences` listed each as a
sketch feature with data type `Point` or `Derived Profile`, and its status
out-array read **4, 4 and 3**. `IModelDoc2.BreakAllExternalReferences()` on each
part, reached through `IComponent2.GetModelDoc2`, returned without error, and
`ListExternalFileReferencesCount()` **still read 1** on each, which looks as if
nothing happened. The status out-array then read **0** for all three.

Running it again with each part active in its own window (`ActivateDoc3`), then
`IModelDocExtension.BreakAllExternalFileReferences2(true)` and
`IModelDoc2.LockAllExternalReferences()`, changed nothing further: count 1,
status 0. The parts rebuilt with no rebuild issues. A copy of the assembly,
opened with every other document closed, loaded none of the referenced
assemblies (none had loaded in that session before the break either).

Judge a break by the status out-array, not by the count: a broken reference
stays listed. **Open:** what each status value means; the values were only
observed, not looked up. SolidWorks 2024 SP5 (32.5.0), 2026-12-08.

## 149. Pack and Go from the API mirrors the whole source path when a document lies outside the assembly's folder

`IModelDocExtension.GetPackAndGo` on an open assembly with 90 document names,
`FlattenToSingleFolder = false` and `SetSaveToName(true, folder)`:
`SavePackAndGo` returned 89 zeros and wrote every file under
`folder\<source path below the drive letter>\…`, for example
`folder\Users\…\<project>\Modules\…` instead of `folder\Modules\…`. Two of the
90 names from `GetDocumentNames` lay outside the assembly's folder: the STEP file
a part had been imported from, in another folder, and a virtual component's
temporary path. Every other document was under the assembly's folder.

`SetDocumentSaveToNames` with an array of 90 full paths, built from
`GetDocumentSaveToNames` with that prefix removed, returned **false**, both with
the destination folders absent and with them created first; `SavePackAndGo`
then wrote the drive-rooted layout again. With `SetDocumentSaveToNames` failed
and no `SetSaveToName` call, `SavePackAndGo` returned a single element, 2, and
wrote nothing.

What worked: let it write the deep tree, move the subtree below the project
folder up to the destination root, and delete the copied STEP file. The relative
layout is kept, so the references still resolve: the moved copy, opened with all
other documents closed, loaded its 87 SolidWorks documents from inside the
destination, 248 components and none unresolved. **Open:** whether the outside
STEP name, the virtual component, or both make the root the drive and make
`SetDocumentSaveToNames` refuse. SolidWorks 2024 SP5 (32.5.0), 2026-12-08.

## 150. A file saved by a newer SolidWorks fails OpenDoc6 with 8192, and VersionHistory finds such files without opening them

`ISldWorks.OpenDoc6(path, 2, 1, "", out errors, out warnings)` from SolidWorks
2024 SP5 (32.5.0) on an assembly returned nothing, errors **8192**, warnings 0. The
assembly had last been saved from SolidWorks 2026 (34.0.0) in another session.

`ISldWorks.VersionHistory(path)` reads a closed file without opening it. Its last
element read `19000[2025/260]` for files last saved by 34.0.0 and
`17000[2024/282]` for files saved by 32.5.0. Run over 199 files of one project it
picked out the 90 saved from 2026 in about 2.5 s, loading nothing.

The older version cannot open, repair or re-save such a file: restore it from
version control or from a copy saved by the older version, then redo the later
changes there. When more than one SolidWorks major is installed, check
`ISldWorks.RevisionNumber` of the attached instance before any save. See also
the `VersionHistory` and `OpenDoc6` rows of [API-LEDGER.md](API-LEDGER.md).

## 151. A Split can lose its pieces and still read error 0 until a full rebuild

A saved part opened with `GetErrorCode2` 0 on every feature. Two of its `Split`
features had **no result pieces stored**. The first `ForceRebuild3(false)` returned
`False` and put 10 features in error. Two later splits had three pieces stored
before that rebuild and **none after it**: a split that fails loses its picks, so
one empty split empties the splits that cut its pieces further. SolidWorks 2026
(34.0.0). What first emptied the two splits was not found.

Before trusting or saving a part with splits, call `ForceRebuild3(false)` on a
**copy** and read the errors there. To find the empty split, read
`GetSplitBodiesCount` inside `AccessSelections`: outside it the count is 0 on sound
splits too. `SetSplitBodies2` could not refill an empty split; the property page
could. Where a split only removes material, use a cut, which has no pieces to lose.
See [features/17](entries/features/17-split-a-body-from-code.md).

## 152. A broken Insert into New Part link shows another body, with error 0

A part made with Insert into New Part (`IPartDoc.SaveToFile2`) lost the feature its
body came from, because the source part was closed without saving. The linked part
did not report it. Its `SavedExtBody` feature showed **a different solid of the source
part and read error 0**; only the features built on it failed. Recreating the source
feature with the same name and shape did not bring the link back, because the link
follows the feature's id. A second part, whose source features had been deleted,
opened with error 0 and its old solid, and lost it at the first `ForceRebuild3(false)`.
SolidWorks 2026 (34.0.0).

Save the source before inserting a body from it. Check a link by the body's bounds
and volume after a full rebuild, not by the error code. See
[files/09](entries/files/09-insert-a-body-into-a-new-linked-part.md).
