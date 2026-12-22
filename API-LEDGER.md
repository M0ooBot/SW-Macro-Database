# API ledger

Every SolidWorks API member used anywhere in this collection, what interface it
lives on, and whether it has been observed working. Sorted by interface.

**Verified** = run against a real SolidWorks and the result observed.
**Unverified** = well-formed against the documented surface, never executed.

"SW 2026 (34.0.0)" rows come from one probe run (20260914-180426, 33 of 33
probes passed) whose code and results are in
[`code/python/gear_generator/probe/`](code/python/gear_generator/probe/harness.py).
They were written from the probe's `--ledger` output and then checked against
the probe code: a member a probe listed but never invoked is not marked
verified. `FixComponent` was not invoked in that run; it was verified in the
rerun 20260914-183429 (33 of 33 passed), whose results sit beside the first. See [connect/11](entries/connect/11-probe-an-api-member-on-a-live-session.md).

Rows marked "dev runs 2026-09-15" come from three later development runs of
the same probe on SolidWorks 2026 (revision 34.0.0): 20260915-015506,
20260915-020933 and 20260915-022314, the last passing all 41 probes it ran.
Their excerpts are in
[`probe-log-excerpts-20260915.txt`](code/python/gear_generator/probe/results/probe-log-excerpts-20260915.txt).
As before, a member a probe listed but never reached is left unverified.

Rows marked "helical runs 2026-09-15" come from two full runs of the same
probe on SolidWorks 2026 (revision 34.0.0): 20260915-002812, 43 of 43 probes
passed, after helical and herringbone gears were added, and 20260915-023929,
54 of 54, after internal, crossed and bevel gears. Their reports and JSON sit
beside the earlier results, with the user's documents and profile path
replaced by placeholders, and `latest.json` is now 20260915-023929.

Rows marked "Airfoil Converter 2026-09-16" come from that tool's lofting and
polling work on SolidWorks 2026, from Python over pywin32: a loft built from
code reproduced the user's hand-made loft, its lofts were written to STEP and
measured, and a stutter was traced to the poll. The evidence is in
[features/12](entries/features/12-guided-loft.md),
[surfacing/03](entries/surfacing/03-how-a-loft-fills-between-profiles.md),
[files/04](entries/files/04-export-a-body-to-step.md) and
[reading/11](entries/reading/11-cheap-change-detection.md). A member that is
in that code but whose result nobody recorded stays unverified; its tests run
against a fake SolidWorks only.

Rows marked "Airfoil Converter 2026-09-22" come from a day of experiments on
SolidWorks 2026 SP0.0 (revision 34.0.0), Windows, Python 3.13 with pywin32,
driving a save-as copy of a **real 397-feature part** (six lofts through about
33 guide curves each, plus splits, inserts and mirrors). Fifty-two numbered
experiments, each with its log; the findings are written up in
[curves/12](entries/curves/12-roll-the-tree-back-before-reloading.md),
[surfacing/04](entries/surfacing/04-cap-a-refused-loft-into-a-solid.md),
[reading/12](entries/reading/12-snapshot-suppression-before-you-suppress.md),
[reading/13](entries/reading/13-measure-a-wall-between-two-bodies.md) and the
updates to [curves/06](entries/curves/06-composite-curve.md),
[curves/08](entries/curves/08-rebuild-once-at-the-end.md) and
[surfacing/03](entries/surfacing/03-how-a-loft-fills-between-profiles.md). They
were carried into the Airfoil Converter's v1.6 and v1.7 releases (commits
f63df5d, 0db0d66, 8566952, a2c1914, 1bdec01, 7caf687, 8555d5f). A member that
was tried and refused is recorded as refused rather than left out.

Rows marked "SW 2024 (32.5.0), 2026-10-01" come from one session on SolidWorks 2024 SP5 (revision
32.5.0), Windows Python 3.13 with pywin32 launched from WSL, attached through
the ROT moniker, reading a user's open parts and removing one appearance. The
evidence is in
[appearance/01](entries/appearance/01-read-and-remove-a-part-appearance.md).
A member found to exist with `GetIDsOfNames` but never run is unverified.

Rows marked "tier 7/8 2026-11-13/14" come from the Gear-Generator probe's tiers 7 and 8 and
its end-to-end checks, run on SolidWorks 2026 (revisions 34.0.0 and 34.1.1) and
SolidWorks 2024 SP5 (32.5.0) on 2026-11-13 and 2026-11-14, Python over pywin32
late binding: a skeleton part with an assembly of fixed components, which
rebuild marks what modified, and gear trains mated so they turn. The evidence is
in [assemblies/10](entries/assemblies/10-mate-a-gear-train-that-turns.md),
[assemblies/11](entries/assemblies/11-change-a-mated-gear-train.md),
[assemblies/12](entries/assemblies/12-rebuild-scope-and-the-save-flag.md),
[reading/16](entries/reading/16-measure-between-two-selections.md) and the
additions to assemblies/01, 02, 05, 06 and documents/02. The decisive runs are
2026 34.1.1 full run 20261114-081921 and runs 20261114-095421 and
20261114-105135, and 2024 SP5 runs 20261114-071324, 20261114-073328,
20261114-102300 and 20261114-111150, each in a SolidWorks
started fresh for it; an earlier 2024 run (20261114-040636) that shared its
session with an assembly SolidWorks could not close is superseded by them. The
result files stay in the Gear-Generator repository.

Rows marked "SW 2024 (32.5.0), 2026-11-16" come from one session on SolidWorks 2024 SP5
(revision 32.5.0) on 2026-11-15 and 2026-11-16, Windows Python 3.13 with pywin32
late binding launched from WSL, editing and checking assemblies a person had
built: a planetary gearbox with sliding dog-clutch sleeves in four
configurations, a bevel differential with a locking collar in three, and a top
assembly holding such sub-assemblies, flexible. The evidence is in
[assemblies/16](entries/assemblies/16-free-a-rotation-without-moving-anything.md),
[assemblies/17](entries/assemblies/17-turn-a-mechanism-with-a-temporary-drive.md),
[assemblies/18](entries/assemblies/18-flexible-sub-assemblies.md) and the
additions to assemblies/01, 02, 03, 05, 09, 10, 12 and 13, features/02 and
connect/10. Its scripts and their output are not kept in this repo; the
entries quote them.

Rows marked "Plane-Builder probes 2026-11-03" come from one night of probe runs
on SolidWorks 2026 SP0.0 (revision 34.0.0), Windows Python 3.13 with pywin32
driven from WSL, building a fuselage-like part from imported curves. Each row
names the result record that showed it (`p10_boundary-…`, `p9_creases-…` and so
on: the probe and its timestamp). Two records whose outcome was later corrected,
`p10c_modify-20261103-040947` and `-041533`, are not cited. The evidence is in
[surfacing/06](entries/surfacing/06-boundary-surface-from-code.md) and the
entries it links.

## ISldWorks (the application)

| Member | Purpose | Status |
|---|---|---|
| `RevisionNumber` | Version string, e.g. `"34.0.0"`. Major 32 = 2024, 33 = 2025, 34 = 2026 | Verified, SW 2024/2025/2026 |
| `ActiveDoc` | The document on screen, or `Nothing` | Verified |
| `GetFirstDocument` | First of the open documents, walked with `GetNext` | Verified |
| `Visible` | Show or hide a launched instance | Verified |
| `CommandInProgress` | Set `True` to suppress rebuilds during a batch. Features made under it came out right after one rebuild | Verified, SW 2026 |
| `ExitApp` | Close an instance you launched. `app.ExitApp()` ended a SolidWorks the script had started (seen on both versions). A pywin32 point, not a SolidWorks one: through pywin32 late binding, attribute access only fetched the method and SolidWorks stayed open (GOTCHAS §55); that fetch-only case was seen once, on 2026, in a run whose results were not kept | Verified, SW 2026 (34.1.1) and SW 2024 SP5 (32.5.0), gear-train runner 2026-11-14 |
| `GetDocumentDependencies2` | References of a **closed** file, without opening it | Verified |
| `ReplaceReferencedDocument` | Repoint a reference: `(referencingPath, oldPath, newPath)`, with the referencing document closed. Returned `True`, and the part then opened against the new file | Verified, SW 2026 SP0 (34.0.0), contribution 2026-12-22, on closed parts |
| `GetOpenDocumentByName` | Check whether a file is open before touching it | Unverified |
| `LoadFile4(path, argString, importData, ByRef err)` | Import a neutral format. **The working route for STEP**, where `OpenDoc6` fails | Verified, SW 2026 SP1.1 |
| `OpenDoc6` | Opens native files. **Failed every STEP file with 2097152**, whatever the options | Verified not to work on STEP, SW 2026 SP1.1 |
| `GetOpenDocSpec` | Document spec before opening. On a `.step` returns `DocumentType = -1`, `Error = 1024` | Verified, SW 2026 SP1.1 |
| `CloseDoc(title)` | Close one document, discarding changes silently. Unlike `CloseAllDocuments`, raises no save prompt | Verified, SW 2026 SP1.1 |
| `SetUserPreferenceToggle` / `SetUserPreferenceIntegerValue` | Set import and other options from code | Verified, SW 2026 SP1.1 |
| `GetUserPreferenceIntegerValue(pref)` | Read an integer option before changing it, so it can be restored. Used by the `convert-step` script. Read `75` `swStepAP` as **203** (AP203) and `142` `swStepExportPreference` as **0** on the installation tested | Verified, SW 2026 (34.1.1), 2026-11-27 |
| `GetConfigurationNames(path)` | Configuration names of a **closed** file. The `IModelDoc2` member of the same name reads an open one | Verified, SW 2026 SP1.1 |
| `VersionHistory(path)` | Saved-version list of a **closed** file, `11000[2018/134] \| 14000[2021/85]`. A file last saved by SW 2024 SP5 ended `17000[2024/282]`, one saved by SW 2026 (34.0.0) `19000[2025/260]` (GOTCHAS §150) | Verified, SW 2026 SP1.1 and SW 2024 SP5 (32.5.0) |
| `GetLatestSupportedFileVersion` | File version this instance writes. Not the `RevisionNumber` major | Verified, SW 2026 SP1.1 |
| `GetDocumentTemplate(type, "", 0, 0, 0)` | Default template path; 1 part, 2 assembly. **Returned the 2025 folder's inch template on a 2026 session** | Verified, SW 2026 (34.0.0) |
| `GetUserPreferenceStringValue(8 / 9)` | Default part / assembly template; same paths as above | Verified, SW 2026 (34.0.0) |
| `NewDocument(template, 0, 0, 0)` | New document from a template; returns it, and it is active | Verified, SW 2026 (34.0.0) |
| `CloseDoc(title)` | Close by title. **Discards unsaved changes without a prompt** | Verified, SW 2026 (34.0.0) |
| `ActivateDoc3(title, False, 0, out long)` | Bring an open document to the front; returned the document, not a tuple | Verified, SW 2026 (34.0.0) |
| `ActivateDoc(title)` | Made an invisible, loaded part the active document (`ActiveDoc` title matched) in a hidden instance; needed before a native STL export | Verified, SW 2026 (34.0.0), pywin32, 2026-12-04 |
| `OpenDoc(path, 1)` on a part already loaded through an assembly | Returned the loaded part but **did not activate it**; `ActiveDoc` stayed the assembly. Opening a part with an in-context reference loaded that assembly and its components invisibly | Verified, SW 2026 (34.0.0), pywin32, 2026-12-04 |
| `GetUserPreferenceToggle` / `SetUserPreferenceToggle(10, bool)` | `swInputDimValOnCreate`: turn off the modal value dialog around `AddDimension2`, then restore | Verified, SW 2026 (34.0.0) |
| `GetMathUtility` | The `IMathUtility`, below | Verified, SW 2026 (34.0.0), dev runs 2026-09-15 |
| `GetDocuments` | Every open document in one call, as a tuple: listed seven parts and an assembly | Verified, SW 2024 (32.5.0), 2026-10-01 |
| `QuitDoc(title)` | Close **without saving**. Closed an assembly and the parts an update had changed, unsaved, with no dialog and nothing left open. On 2026, `QuitDoc` on an assembly **saved by 2024** raised the SOLIDWORKS CAM add-in's modal "Save changes to <assembly>?" (GOTCHAS §100) | Verified, SW 2026 (34.0.0, 34.1.1) and SW 2024 SP5 (32.5.0), tier 7/8 2026-11-13/14 |
| `CloseDoc(title)` on an **assembly**, SW 2024 | Closing an assembly whose saved component parts had been changed through it (its full rebuild) opened a modal "Save Modified Documents" and the script hung; 2026 did not ask. One run, the dialog's title from notes, not reproduced since; with the changed parts open in their own windows instead, neither `CloseDoc` nor `QuitDoc` asked (below; the cause is a reading, see [documents/02](entries/documents/02-save-as-and-close.md)). After `ModifyDefinition` on a gear mate, **raised `0x80010105`** and left the assembly open (GOTCHAS §97, §100) | Observed once (the dialog), SW 2024 SP5 (32.5.0), 2026-11-02; the `0x80010105` verified, tier 7/8 2026-11-13/14 |
| `OpenDoc6(path, type, 1, "", out errors, out warnings)` on a native file | `1` = `swOpenDocOptions_Silent`. Returned the document (not a tuple), errors 0, and made a closed part active. On a part **already open**, including one loaded only as a component, the same document with warning **128** (`swFileLoadWarning_AlreadyOpen`) and **not** brought forward: follow with `ActivateDoc3`. Another folder's file of the same name: nothing, error **65536** (`swFileWithSameTitleAlreadyOpen`) | Verified, SW 2026 (34.0.0, 34.1.1) and SW 2024 SP5 (32.5.0), tier 7/8 2026-11-13/14 |
| `OpenDoc6(path, 2, 1 + 128 + 64, "", out, out)` | `swOpenDocOptions_LoadLightweight` (128) alone left every component fully resolved; with `swOpenDocOptions_OverrideDefaultLoadLightweight` (64) every component read lightweight, and the SOLIDWORKS CAM add-in raised a modal error box that blocked the call until closed. Lightweight, a train's first drive read one gear at −24.17° where 2.5° was right (possibly a stale transform read); require `GetSuppression2` 2 first (GOTCHAS §102) | Verified, SW 2026 (34.1.1) and SW 2024 SP5 (32.5.0), tier 7/8 2026-11-13/14 |
| `OpenDoc6(path, 1, 1 + 2, "", out errors, out warnings)` on a closed part | `2` = `swOpenDocOptions_ReadOnly`, with `1` silent: returned the document, and `IsOpenedReadOnly` then read `True`; its error and warning outs were not read. For a part someone is to look at without changing it | Verified, SW 2026 (34.1.1), 2026-11-27 |
| `CloseDoc(title)` / `QuitDoc(title)` on an assembly with unsaved changes, its changed parts open in their own windows | Neither asked: the assembly closed in 0.3 s with no window, the parts stayed open and modified and then closed silently one by one; nothing written to disk. On 2024 too | Verified, SW 2026 (34.1.1) and SW 2024 SP5 (32.5.0), tier 7/8 2026-11-13/14 |
| `CommandInProgress = True` around mating | 18 `AddMate5` calls under it all answered status 1, mate codes 0, nothing moved; a conflicting mate still answered status 5; it read back `True`, then `False` once set back | Verified, SW 2026 (34.1.1) and SW 2024 SP5 (32.5.0), tier 7/8 2026-11-13/14 |
| `OpenDoc7(spec)` with `GetOpenDocSpec(path)` and `spec.Silent = True` | Open a saved copy silently; returned the document | Verified, SW 2024 (32.5.0), 2026-11-16 |
| `LoadFile4(path, "r", GetImportFileData(path), ref err)`, compiled C# | Import a STEP of one sheet body. With 3D Interconnect off it made `Surface-Imported1`, type `RefSurface`; returned in 2.2-5.6 s on all 28 calls ([surfacing/05](entries/surfacing/05-replace-an-imported-body-in-place.md), GOTCHAS §131) | Verified, SW 2026 SP1.1 (34.1.1), 2026-12-01 |
| `LoadFile4(path, "r", Nothing, err)` from pywin32 | Made the part, then **never returned** (late- and early-bound, three times); the next `LoadFile4` after an abandoned one answered error 1 and SolidWorks crashed (GOTCHAS §130) | Observed three times, SW 2026 SP1.1 (34.1.1), 2026-11-30 |
| `GetImportFileData(path)`, then `MapConfigurationData = false` | For a `.step` path returned an `IImportStepData` (`ImportStepData` in C#); passed on to `LoadFile4` as its import data | Verified, SW 2026 SP1.1 (34.1.1), 2026-12-01 |
| `GetProcessID()` | SolidWorks' Windows process id; matched the running process | Verified, SW 2026 SP1.1 (34.1.1), 2026-12-01 |
| `OpenDoc6(path, 2, 1, "", out errors, out warnings)` on a file last saved by a newer major | Returned nothing, errors **8192**, warnings 0, for an assembly last saved by SW 2026 (34.0.0) opened from SW 2024 SP5. `VersionHistory` names the saving version (GOTCHAS §150) | Verified, SW 2024 SP5 (32.5.0), 2026-12-08 |

## IModelDoc2 (a part, assembly or drawing)

| Member | Purpose | Status |
|---|---|---|
| `GetTitle` | Document name, used to match the part you want | Verified |
| `GetNext` | Next open document | Verified |
| `FirstFeature` | Head of the feature tree | Verified |
| `InsertCurveFile(path)` | Import a curve file as a feature. **Lives here, not on IFeatureManager** | Verified, SW 2026 |
| `InsertCurveFileBegin` / `InsertCurveFilePoint` / `InsertCurveFileEnd` | Stream a curve point by point, in metres | Verified, SW 2025 |
| `InsertCompositeCurve` | Join the selected curves into one | Verified, SW 2026 |
| `ForceRebuild3(topOnly)` | Rebuild. Call once, after the last change | Verified |
| `ClearSelection2(all)` | Empty the selection. **Called while the user was picking in a sketch, it crashed SolidWorks 2026** (access violation in `ClearSelectionsNotify`, GOTCHAS §51); never call it on a selection the user is making | Verified; crash observed, Airfoil Converter 2026-09-16 |
| `SelectionManager` | The selection, for reading what was clicked | Verified |
| `SketchManager` | The sketch API | Partly verified |
| `GetType` | Document type of what you actually got. 1 part, 2 assembly. A neutral import decides this for you | Verified, SW 2026 SP1.1 |
| `GetConfigurationNames` | Configuration names of the open document | Verified, SW 2026 SP1.1 |
| `GetConfigurationByName(name)` | One `IConfiguration` | Verified, SW 2026 SP1.1 |
| `ShowConfiguration2(name)` | Activate a configuration. **Returns False when it is already active**; read the name back | Verified, SW 2026 SP1.1 |
| `ShowConfiguration2(name)` in an assembly | Returned True, no window; **marked the assembly modified** (`GetSaveFlag` False → True before any rebuild) and no part; **every component handle held from before went stale** (GOTCHAS §108); a top-only rebuild after it re-solved the configuration's distance mates ([assemblies/13](entries/assemblies/13-assembly-configurations-from-code.md)) | Verified, SW 2026 (34.1.1) and SW 2024 SP5 (32.5.0), configurations probe 2026-11-14 |
| `DeleteConfiguration2(name)` | Delete one. Takes derived configurations with it | Verified, SW 2026 SP1.1 |
| `DeleteConfiguration2("Default")` in an assembly, another configuration active | Returned True, no window; names read back without it, the active one unchanged, other flags unchanged; component handles held across it stayed good ([assemblies/13](entries/assemblies/13-assembly-configurations-from-code.md)) | Verified, SW 2026 (34.1.1) and SW 2024 SP5 (32.5.0), configurations probe 2026-11-14 |
| `DeleteDesignTable` | Drop the table. Must precede any configuration deletion | Verified, SW 2026 SP1.1 |
| `GetDesignTable` | Non-null means the configurations are table-driven | Verified, SW 2026 SP1.1 |
| `GetEquationMgr` | `IEquationMgr`, below | Verified, SW 2026 SP1.1 |
| `EditRebuild3` | Rebuild the active configuration. Needed after `ShowConfiguration2` before measuring | Verified, SW 2026 SP1.1 |
| `Save3(options, ByRef err, ByRef warn)` | Save in place, silently | Verified, SW 2026 SP1.1 |
| `ConfigurationManager` | `IConfigurationManager`, below | Verified, SW 2026 SP1.1 |
| `SaveAs3(path, version, options)` | Save under a new name. `0` current version, `2` silent | Unverified |
| `Extension` | `IModelDocExtension`, below | Verified |
| `GetType` | 1 part, 2 assembly | Verified, SW 2026 (34.0.0) |
| `GetPathName` | Full path; empty until saved; follows a `SaveAs3` | Verified, SW 2026 (34.0.0) |
| `GetSaveFlag` | Whether the document has unsaved changes | Verified, SW 2026 (34.0.0) |
| `MaterialPropertyValues` (read) | Nine doubles, `[R, G, B, Ambient, Diffuse, Specular, Shininess, Transparency, Emission]` (order from the API help). Read on a part with no applied appearance and on one with `color.p2m` applied; index 7 matched the appearance's transparency | Verified, SW 2024 (32.5.0), 2026-10-01 |
| `ActiveView` | The `IModelView`, for `DisplayMode` below | Verified, SW 2024 (32.5.0), 2026-10-01 |
| `GetMaterialPropertyName2(config, "")` | **Raised `Type mismatch` (-2147352571)** on every part, reached on the `IModelDoc2` through late binding. The second parameter is an out parameter; a by-reference variant was not tried | Verified not to work with those arguments, SW 2024 (32.5.0), 2026-10-01 |
| `GraphicsRedraw2()` | Redraw. Ran without error after deleting an appearance; whether it was needed was not tested | Ran, SW 2024 (32.5.0), 2026-10-01 |
| `SaveAs3(path, 0, 1)` | Save as. **Returned `0` while the file was written**; see the extension's form | Verified, SW 2026 (34.0.0) |
| `SaveAs3(path.STL / path.STEP, 0, 3)` on a part | Silent copy export, format from the extension; returned `0`. **STL exports the active document**, not the one called on: with a loaded assembly active it wrote one STL per component and nothing at `path`; STEP exported the part itself ([files/07](entries/files/07-export-a-part-to-stl-natively.md), GOTCHAS §133) | Verified, SW 2026 (34.0.0), pywin32, 2026-12-04 |
| `GetEquationMgr` | The Equation Manager, below | Verified, SW 2026 (34.0.0) |
| `SketchAddConstraints(constant)` | Add a relation to the selected sketch entities, e.g. `"sgTANGENT"` | Verified, SW 2026 (34.0.0) |
| `AddDimension2(x, y, z)` | Dimension the selection, text at a point in metres; returns an `IDisplayDimension`. On the Top plane an angle placed at a **model-space** point read the angle (GOTCHAS §43) | Verified, SW 2026 (34.0.0) |
| `AddDimension2(.020, .025, 0)` with one horizontal sketch line selected | In a new part with the dimension-value prompt disabled, returned a display dimension for a 25 mm line. The closed sketch had one display dimension whose system value read 0.025 m. | Verified in C# on SW 2024 (32.5.0) and 2026 (34.0.0) |
| `AddDimension2(x, y, z)` on a **hidden** part in sketch edit | Crashed SolidWorks in `slduiu.dll` (0xc0000005); the caller got `com_error` -2147417851 after ~12 s. Never run it on an invisible document, nor on a part an open assembly uses (GOTCHAS §120) | Fails: crashed SolidWorks, SW 2024 SP5 (32.5.0), 2026-11-26 |
| `EditSketch` with the sketch feature selected (`Select2(False, 0)`), on a hidden part | Entered the sketch: `GetActiveSketch2` returned it. On a part an open assembly uses this rolls the part back and can lock the assembly (GOTCHAS §120) | Verified, SW 2024 SP5 (32.5.0), 2026-11-26 |
| `GetActiveSketch2` | The sketch being edited, or `None`. Check it is `None` on every part you touched before handing back (GOTCHAS §120) | Verified, SW 2024 SP5 (32.5.0), 2026-11-26 |
| `GetFeatureCount` | How many features; half of a cheap change key. Its **change** across an insert says how many features the insert made (552 → 553 for one curve, rolled back or not); a different count from a full listing's, which includes sub-features (552 against 559) | Verified, SW 2026, Airfoil Converter 2026-09-16 and 2026-09-23 |
| `GetUpdateStamp` | A number that moves when the model changes and stood still while it was only orbited; with `GetFeatureCount`, under a millisecond | Verified, SW 2026, Airfoil Converter 2026-09-16 |
| `GetUpdateStamp`, what moves it | Inserts, curve reloads, `ForceRebuild3`, rollbacks, deletes, `EditUndo2`, `HideBody`, `SetSuppression2`; **not** a rename, selection, view, zebra, `Save3`, an idle `EditRebuild3`, or a dimension set before rebuilding ([reading/11](entries/reading/11-cheap-change-detection.md#what-moves-the-stamp)) | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p3_stamp-20261103-043931` |
| `InsertLoftRefSurface2(False, keepTangency, False, 1.0, 0, 0)` | Surface loft through the curves at mark 1 along those at mark 2; returns nothing useful, so judge by the tree. A fallback where a solid was refused; that such a surface was made was observed, the arguments' meanings were not examined | Partly verified, SW 2026, Airfoil Converter 2026-09-16 |
| `EditRebuild3` | Rebuild what changed. **0.8 s against `ForceRebuild3(False)`'s 25 s** on a 397-feature part, geometry identical to twelve digits. **Returns `False` whenever any feature in the part is in error**, including ones that were already in error, so its answer is not "did not run" (GOTCHAS §58) | Verified, SW 2026 SP0.0, Airfoil Converter 2026-09-22 |
| `EditSketch` | Open the selected sketch feature for editing; returns `None` and opens it (`ActiveSketch` then not `None`) | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p11_nose-20261103-041026` |
| `EditDelete` in a sketch | Delete the selected sketch spline; returned `None` and the spline was gone | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p11_nose-20261103-041026` |
| `FeatureByPositionReverse(0)` | The last feature in the tree. Ask it `IsRolledBack` rather than believe `EditRollback` | Verified, SW 2026 SP0.0, Airfoil Converter 2026-09-22 |
| `InsertPlanarRefSurface` | A planar surface across the **selected edges**. **No arguments**; reads the selection, returns a bool, 0.2 s. Refuses a reference or composite curve as a boundary, in 0.0 s. Feature type `PlanarSurface`. Can cap a sliver's loop instead of the end and still answer `True` (GOTCHAS §60) | Verified, SW 2026 SP0.0, Airfoil Converter 2026-09-22 |
| `InsertLoftRefSurface2(False, keepTangency, False, 1.0, 0, 0)` | The surface loft again: made the loft at every offset where the solid was refused, 10–15 s, and is the first step of a capped solid ([surfacing/04](entries/surfacing/04-cap-a-refused-loft-into-a-solid.md)). The arguments' meanings were still not examined | Partly verified, SW 2026 SP0.0, Airfoil Converter 2026-09-22 |
| `GetBodies2(type, visibleOnly)` | Also answers on the document, not only `IPartDoc`: `GetBodies2(0, False)` solid bodies, `GetBodies2(1, False)` sheets. Counting these either side of a knit is what tells a solid from a sheet | Verified, SW 2026 SP0.0, Airfoil Converter 2026-09-22 |
| `InsertAxis2(True)` | Reference axis from two selected planes; returns `True`, not the axis. Also from one sketch line selected at mark 0 by `LineN@Sketch`; the axis followed the line's linked angle | Verified, SW 2026 (34.0.0); from a line, dev runs 2026-09-15 |
| `ForceRebuild3(False)` on an **assembly** | **Marks every component document modified**, parts nothing changed included (GOTCHAS §93); returned `False` while a component failed | Verified, SW 2026 (34.1.1) and SW 2024 SP5 (32.5.0), tier 7/8 2026-11-13/14 |
| `ForceRebuild3(True)` on an assembly | Top level only: marked only the documents changed on purpose, still showed a put, a skeleton part's change and a changed part, still re-solved mates driven by assembly globals; returned `False` while a component failed, `True` once fixed; `True` with an over-defining mate ([assemblies/12](entries/assemblies/12-rebuild-scope-and-the-save-flag.md)) | Verified, SW 2026 (34.1.1) and SW 2024 SP5 (32.5.0), tier 7/8 2026-11-13/14 |
| `EditRebuild3` on an assembly | Marked and returned exactly as `ForceRebuild3(True)` did | Verified, SW 2026 (34.1.1) and SW 2024 SP5 (32.5.0), tier 7/8 2026-11-13/14 |
| `GetSaveFlag` (what sets it) | `False` on every document straight after an open from file, a 2024-saved file opened in 2026 included. A `Transform2` put alone did not set it; an interference check set it on the assembly; reading component frames did not | Verified, SW 2026 (34.1.1) and SW 2024 SP5 (32.5.0), tier 7/8 2026-11-13/14 |
| `EditDelete()` on a mate | After `IFeature.Select2(False, 0)` on the mate, deleted it. **Call it with parentheses** (GOTCHAS §31) | Verified, SW 2026 (34.0.0, 34.1.1) and SW 2024 SP5 (32.5.0), tier 7/8 2026-11-13/14 |
| `FeatureByName(name)` on an assembly | Found a renamed mate by its new name after a reopen | Verified, SW 2026 (34.1.1) and SW 2024 SP5 (32.5.0), tier 7/8 2026-11-13/14 |
| `ReloadOrReplace(False, "", True)` | Reload from the file, discarding changes (`ReadOnly`, `ReplaceFileName`, `DiscardChanges`, names from `sldworks.tlb`). Returned 0 and the document read `GetSaveFlag` `False`; used to drop the marks a full rebuild left on 20 untouched documents (GOTCHAS §93). **Throws away real changes too** | Verified, SW 2024 (32.5.0), 2026-11-16 |
| `AddConfiguration3(name, "", "", 0)` on an assembly | Added a configuration and made it active; returned a configuration object; mates suppressed in the configuration shown came over suppressed | Verified, SW 2024 (32.5.0), 2026-11-16 |
| `DeleteDesignTable()` / `DeleteConfiguration2(name)` on a Toolbox copy | Left the one configuration a component used ([assemblies/09](entries/assemblies/09-keep-an-edited-toolbox-copy.md#turning-a-toolbox-part-into-a-plain-part-from-code)) | Verified, SW 2024 (32.5.0), 2026-11-16 |
| `EditSuppress2` with a mate selected, in an assembly | Returned `True` and suppressed the mate **in the active configuration only**; another configuration kept it on, and it errored there (`GetErrorCode2` 51) once its face was gone. Use `IFeature.SetSuppression2(0, 2, None)` for every configuration (GOTCHAS §122) | Verified, SW 2024 SP5 (32.5.0), 2026-11-24 |
| `EditRebuild3` on a part after an `IEquationMgr.Equation(i)` put | Applied a bore-diameter global but **left a backlash global's effect off the teeth**: volume unchanged to 0.001 mm³, no errors. `ForceRebuild3(False)` afterwards changed it by about 39 mm³ (GOTCHAS §121) | Fails, SW 2024 SP5 (32.5.0), 2026-11-24: geometry not updated |
| `IsOpenedReadOnly` | Whether the document was opened read-only; `True` after `OpenDoc6` with option `2`. Read through a helper that calls the member only if it is callable, so whether late binding exposes it as a property get was not checked (GOTCHAS §5 predicts one) | Verified, SW 2026 (34.1.1), 2026-11-27 |
| `ShowNamedView2("*Isometric", 7)` then `ViewZoomtofit2()` | Turn the active part's window to the isometric view and fit the model to it; `7` = `swIsometricView`. Neither raised; the view was not read back | Verified, SW 2026 (34.1.1), 2026-11-27 |
| `InsertOffsetSurface(0.0, false)` on one selected face | Distance-0 offset surface, an `OffsetRefSurface` feature with one sheet body; carries the face's user face ID (GOTCHAS §129) | Verified, SW 2026 SP1.1 (34.1.1), 2026-12-01 |
| `BreakAllExternalReferences()` | Break every external reference of the document. The references stay listed and `ListExternalFileReferencesCount` does not drop; the status entries changed from 4 or 3 to 0 (GOTCHAS §148) | Partly verified, SW 2024 SP5 (32.5.0), 2026-12-08: status changed, count did not |
| `LockAllExternalReferences()` | Lock every external reference. On references already at status 0 it changed nothing (GOTCHAS §148) | Partly verified, SW 2024 SP5 (32.5.0), 2026-12-08: only tried on references already at status 0 |

## IModelDocExtension

| Member | Purpose | Status |
|---|---|---|
| `SelectByID2` | Select a named entity by type string, with a selection mark. `"PLANE"` with a plane's name read from the tree selected it | Verified, SW 2026 |
| `SelectByID2(name, "REFERENCECURVES", 0, 0, 0, append, mark, null, 0)` | An imported or composite curve by name: at mark 1 to join ([curves/06](entries/curves/06-composite-curve.md)), at mark 1 as a loft profile and mark 2 as a loft guide. Straight after an insert it sometimes returned `False` until a `ForceRebuild3` | Verified, SW 2026, Airfoil Converter 2026-09-16 |
| `SelectByID2("LineN@Sketch", "EXTSKETCHSEGMENT", 0, 0, 0, append, mark, null, 0)` | A line of a closed sketch by name; the name from `ISketchSegment.GetName`. At mark 16 as a revolve's axis, at mark 0 for a plane or an axis | Verified, SW 2026 (34.0.0), dev runs 2026-09-15 |
| `SelectByID2("", "EXTSKETCHPOINT", x, y, z, append, mark, null, 0)` | A closed sketch's point by its model location, metres | Verified, SW 2026 (34.0.0), dev runs 2026-09-15 |
| `SelectByID2("Point1@<origin>@<component>@<assembly>", "EXTSKETCHPOINT", 0, 0, 0, append, 1, null, 0)` | A component's origin, for a mate; selected type 25 | Verified, SW 2026 (34.0.0), dev runs 2026-09-15 |
| `SelectByID2(bodyName, "SURFACEBODY", 0, 0, 0, append, 1, null, 0)` | A body by its `IBody2.Name`, at mark 1, which is how a knit's inputs are picked. **The only way that worked**: `IBody2` has no `Select4` and its `Select2` raises through pywin32 | Verified, SW 2026 SP0.0, Airfoil Converter 2026-09-22 |
| `AddDimension2(x, y, z)` | Add a dimension at a placement point, in metres. The `IModelDoc2` member of the same name is the one that has run | Unverified |
| `GetPersistReference3(obj)` | A byte handle to a feature that survives renaming | Verified, SW 2026 |
| `DeleteSelection2(options)` | Delete what is selected. On a folder it removes **only the folder**, leaving its contents in place | Verified, SW 2026 |
| `GetObjectByPersistReference3(ref, out)` | Resolve that handle back. Needs a by-ref out parameter | Verified, SW 2026 |
| `SaveAs(path, version, options, exportData, ByRef err, ByRef warn)` | Save under a new name, with an error and a warning code back. Prefer over `SaveAs3` | Verified, SW 2026 SP1.1 |
| `SaveAs(path.STEP, 0, 1 \| 2, null, out, out)` | Export to STEP, silent (1) **as a copy** (2), so the open document keeps its name; format from the extension | Verified, SW 2026, Airfoil Converter 2026-09-16 |
| `ListExternalFileReferences(out modelPaths, out componentPaths, out features, out dataTypes, out statuses, out refEntities, out featureComponents, out configOption, out configName)` | External references of a document, as parallel arrays, one entry per reference. A broken reference stays listed; its status entry changed from 4 or 3 to 0 (GOTCHAS §148) | Verified, SW 2024 SP5 (32.5.0), 2026-12-08 |
| `GetUserPreferenceInteger(pref, 0)` | Read a document setting, e.g. 47 `swUnitsLinear` (0 mm, 3 inches) | Verified, SW 2026 (34.0.0) |
| `SetUserPreferenceInteger(263, 0, 5)` | Set the document's unit system to MMGS; returned `True` and took | Verified, SW 2026 (34.0.0) |
| `SaveAs3(path, 0, 1, null, null, out, out)` | Save as, silently. Returned plain `True`, not a tuple. **Overwrites an existing file** | Verified, SW 2026 (34.0.0) |
| `CreateMassProperty` | An `IMassProperty` for the document | Verified, SW 2026 (34.0.0) |
| `GetLastFeatureAdded` | The feature the last insert made. Named the new curve in 0.010 s after `InsertCurveFile`, with the tree forward and with the bar rolled back (where the new feature is not the last in the tree). With `GetFeatureCount` either side, replaces diffing two listings of the tree ([curves/02](entries/curves/02-insert-curve-from-file.md)) | Verified, SW 2026 SP0.0, Airfoil Converter 2026-09-23 |
| `GetLastFeatureAdded` after `IFeatureManager.InsertNetBlend2` | Named the Boundary Surface (`Boundary-Surface1`, `NetBlend`), which the insert itself does not return | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p10_boundary-20261103-032408` |
| `GetWhatsWrong(out, out, out)`, the return | Every feature in error, with codes and warnings. Through pywin32 it returned a bare `True` and left the three arrays in the `VARIANT(VT_BYREF \| VT_VARIANT)` outs, empty on a clean part (GOTCHAS §136) | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p10_boundary-20261103-032408` |
| `SelectByID2(name, "REFERENCECURVES", 0, 0, 0, True, 8192·(i+1)+d, null, 0)` | A curve or composite as Boundary Surface curve `i` of direction `d` (1 profiles, 2 guides); selected type 26 ([surfacing/06](entries/surfacing/06-boundary-surface-from-code.md)) | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p10_boundary-20261103-032408`, `p11_nose-20261103-042911` |
| `SelectByID2("", "EDGE", x, y, z, append, mark, null, 0)` | An edge by a point on it, metres; selected the revolve's edge (type 51) at mark 8193 and built the same Boundary Surface as `IEntity.Select4`. So an edge **can** be picked by `SelectByID2`, by position | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p11_nose-20261103-040333`, `-042950` |
| `SelectByID2("", "FACE", x, y, z, False, 8193, null, 0)` | Selected a revolve's face (type 2); `InsertNetBlend2` then refused it as a profile | Verified (the selection), SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p11_nose-20261103-042911` |
| `SelectByID2(bodyName, "SOLIDBODY", 0, 0, 0, append, 2, null, 0)` | A solid body by its `IBody2.Name`, at mark 2, for Combine | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p12_junction-20261103-043842` |
| `SelectByID2("", "SURFACEBODY", x, y, z, True, 0, null, 0)` | At a point exactly on the sheet: **returned False every time** (GOTCHAS §145) | Verified not to work, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p12_junction-20261103-043842` |
| `SelectByRay(x, y, z, dx, dy, dz, 0.0005, 75, True, mark, 0)` | A sheet body (or piece of one, inside a trim) hit by a ray, metres; type 75 `swSelSURFACEBODIES`. Selected every time where the point form above did not | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p12_junction-20261103-043842`, `p13_fairing-20261103-043914` |
| `GetRenderMaterials2(1, None)` | The appearances applied to the document, as `IRenderMaterial`s; `1` is `swThisDisplayState`. Gave one for a part with a part-level `color.p2m`, none for parts with no appearance | Verified, SW 2024 (32.5.0), 2026-10-01 |
| `GetRenderMaterialsCount2(1, None)` | How many; 1 and 0 for the same parts | Verified, SW 2024 (32.5.0), 2026-10-01 |
| `DeleteDisplayStateSpecificRenderMaterial(ids1, ids2)` | Delete appearances by ID. **Two arrays**, the first IDs and the second IDs, each `VT_ARRAY \| VT_I4`. One combined array `[11, 0]` returned `False`; `[11]`, `[0]` returned `True` and the count went to 0. **Must be invoked with `DISPATCH_METHOD`**: by attribute access it ran with no arguments and gave `'bool' object is not callable` ([GOTCHAS §55, §70](GOTCHAS.md)) | Verified, SW 2024 (32.5.0), 2026-10-01 |
| `RemoveMaterialProperty(Config_opt, Config_names)` | Exists (`GetIDsOfNames`). The help says it is meant for features with a changed material property value. Never run | Unverified |
| `SaveAs(path.png, 0, 3, null, out, out)` on a drawing | A PNG of the sheet as the window shows it; silent copy, the drawing keeps its path. `ViewZoomtofit2` first ([drawings/01](entries/drawings/01-new-drawing-and-place-views.md)) | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `SelectByID2("<name>@<view>", "NOTE", 0, 0, 0, True, 0, null, 0)` | Select a note or balloon (`DetailItemNN`) for `EditDelete`. Where `IAnnotation.Select3` deleted nothing, this worked (GOTCHAS §80) | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `SelectByID2("RDn@<view>", "DIMENSION", …)` / `SelectByID2("<view name>", "DRAWINGVIEW", …)` | Select a drawing dimension, or a whole view (for `CreateUnfoldedViewAt3`, `InsertAlternateView`, `AutoBalloon5`, or deleting an alternate position) | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `SelectByID2("<sketch>@<root component>-N@<view>", "SKETCH", …)` | An assembly sketch through a drawing view; selected object type 9. Used to `UnblankSketch` explode lines (GOTCHAS §85) | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `RenameDocument(newName)` | Rename the selected component's file, pending until the assembly is saved with references; returns 0 on success ([files/05](entries/files/05-rename-a-component-file.md)) | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `HasRenamedDocuments` | `True` while a rename is pending | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `CustomPropertyManager("")` | The file-level `ICustomPropertyManager` | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `CreateMeasure` | An `IMeasure` for the current selection, below | Verified, SW 2026 (34.1.1) and SW 2024 SP5 (32.5.0), tier 7/8 2026-11-13/14 |
| `GetWhatsWrongCount` | How many entries What's Wrong lists: 1 for a failed part in an assembly; rose 6 → 8 when a mate over-defined the assembly | Verified, SW 2026 (34.0.0, 34.1.1) and SW 2024 SP5 (32.5.0), tier 7/8 2026-11-13/14 |
| `GetWhatsWrong(out, out, out)` | The features, their codes and warning flags. **Three `VARIANT(VT_BYREF \| VT_VARIANT, None)` outs**; with none passed it raised "Parameter not optional" | Verified, SW 2026 (34.0.0, 34.1.1) and SW 2024 SP5 (32.5.0), tier 7/8 2026-11-13/14 |
| `NeedsRebuild` / `NeedsRebuild2` | Read only (the only zero-argument rebuild-status members `sldworks.tlb` lists). `True` / 1 after an assembly global changed, `False` / 0 after every rebuild route. After a change made in a component's own document: `False` / 0 before any rebuild, so it does not report that ([assemblies/12](entries/assemblies/12-rebuild-scope-and-the-save-flag.md)) | Verified, SW 2026 (34.1.1) and SW 2024 SP5 (32.5.0), tier 7/8 2026-11-13/14 |
| `GetVersionHistory` | Raised `<unknown>.GetVersionHistory` through late binding; not pursued | Verified not to work that way, SW 2026 (34.1.1), tier 7/8 2026-11-13/14 |
| `SaveAs3(path, 0, 1 \| 2, null, null, out, out)` | Silent **copy**: wrote the file; the open source stayed open and unmodified; the copy then opened with `OpenDoc7` | Verified, SW 2024 (32.5.0), 2026-11-16 |
| `GetWhatsWrong(out, out, out)` on a top assembly | Listed a sub-assembly **component** (`GetTypeName2` `"Reference"`, or a flexible sub-assembly) at code 51, warning `True`, with no mate in error (GOTCHAS §124) | Verified, SW 2024 (32.5.0), 2026-11-16 |
| `ListExternalFileReferencesCount()` | Number of external references, broken ones included: still 1 after a break (GOTCHAS §148) | Verified, SW 2024 SP5 (32.5.0), 2026-12-08 |
| `BreakAllExternalFileReferences2(true)` | Returns nothing. On references already at status 0 it changed nothing (GOTCHAS §148) | Partly verified, SW 2024 SP5 (32.5.0), 2026-12-08: only tried on references already at status 0 |
| `GetPackAndGo()` … `SavePackAndGo(packAndGo)` | Pack and Go of an open assembly; `SavePackAndGo` returned an `int[]` of 0s, one per document, with the files written. Folder layout: GOTCHAS §149 | Verified, SW 2024 SP5 (32.5.0), 2026-12-08 |

## IPackAndGo (from `IModelDocExtension.GetPackAndGo`)

| Member | Purpose | Status |
|---|---|---|
| `FlattenToSingleFolder = false`; `SetSaveToName(true, folder)` | Kept the folder structure, but rooted at the drive when a document lay outside the assembly's folder: `folder\Users\…` (GOTCHAS §149) | Verified, SW 2024 SP5 (32.5.0), 2026-12-08 |
| `GetDocumentNames(out names)`; `GetDocumentSaveToNames(out names, out statuses)` | Source and destination full paths, one per document, virtual components and a part's STEP import source included | Verified, SW 2024 SP5 (32.5.0), 2026-12-08 |
| `SetDocumentSaveToNames(names)` with one full path per document | Returned **false**, with the destination folders absent and with them created first; the assembly had a virtual component and an outside STEP name (GOTCHAS §149) | Verified not to work in that case, SW 2024 SP5 (32.5.0), 2026-12-08 |

## IConfigurationManager (from `IModelDoc2.ConfigurationManager`)

| Member | Purpose | Status |
|---|---|---|
| `ActiveConfiguration` | The active `IConfiguration`. Read its `Name` rather than trusting `ShowConfiguration2` | Verified, SW 2026 SP1.1 |
| `AddConfiguration2(name, comment, "", 0, "", "", True)` | Add an assembly configuration; it became the active one ([assemblies/07](entries/assemblies/07-configurations-that-hold-different-positions.md)) | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `AddConfiguration2(name, "", "", 0, "", "", True)`, what follows | Returned an `IConfiguration` and activated it, no window. A fixed component stayed fixed in it (read through a fresh handle). **Every component handle held from before went stale** (`Transform2` None, `IsFixed` False; GOTCHAS §108). The first `SetSuppression2(…, 3, …)` calls straight after it misreported (GOTCHAS §109). A mate made later while a non-template configuration was active came out suppressed in `Default` and on in the others ([assemblies/13](entries/assemblies/13-assembly-configurations-from-code.md)) | Verified, SW 2026 (34.1.1) and SW 2024 SP5 (32.5.0), configurations probe 2026-11-14 |

## IConfiguration

| Member | Purpose | Status |
|---|---|---|
| `Name` | Configuration name | Verified, SW 2026 SP1.1 |
| `Description` | Its description. Can throw; wrap it | Verified, SW 2026 SP1.1 |
| `GetParent` | Non-null means this configuration is derived from that one | Verified, SW 2026 SP1.1 |
| `GetRootComponent3(True)` | The root component; its `GetChildren` are the top-level components | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `AddExplodeStep2(dist, axis, reverse, 0.0, -1, False, False, False, out err)` | Explode the components selected at mark 1 by `dist` **metres** along the assembly's X/Y/Z for `axis` 0/1/2, negative way with `reverse`; `err` 0. Other arguments not varied ([assemblies/08](entries/assemblies/08-exploded-view-from-code.md)) | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `GetNumberOfExplodeSteps` / `GetExplodeStep(i)` / `DeleteExplodeStep(name)` | Read and remove existing steps; names `Explode StepN`, or the user's | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |

## IPartDoc (a part, cast from IModelDoc2)

| Member | Purpose | Status |
|---|---|---|
| `GetBodies2(0, False)` / `GetBodies2(1, False)` | Solid bodies, and sheet bodies. `swBodyType_e` **0 solid, 1 sheet**. The count either side of a call is what says whether it made a body | Verified, SW 2026 SP0.0, Airfoil Converter 2026-09-22 |
| `GetPartBox(useSystemUnits)` | Axis-aligned bounding box, `x1,y1,z1,x2,y2,z2`. **`true` is metres, `false` converts to the document's units** | Verified, SW 2026 SP1.1 |
| `FeatureByName(name)` | A feature by name in one call: 0.01 s against 2.9 s for a walk of 559 features, and it found a curve inside a feature-tree folder. Reached on the `IModelDoc2` through late binding ([connect/08](entries/connect/08-find-a-feature-by-name.md)) | Verified, SW 2026 SP0.0, Airfoil Converter 2026-09-23 |
| `CreateFeatureFromBody3(body, true, 1)` | A temporary sheet body (an `IBody2.Copy2` copy) as a feature: `RefSurface`, error 0; `1` = `swCreateFeatureBodyCheck`. User face IDs on the body's faces read back on the feature ([surfacing/05](entries/surfacing/05-replace-an-imported-body-in-place.md)) | Verified, SW 2026 SP1.1 (34.1.1), 2026-12-01 |
| `SaveToFile2(path, 1, out errors, out warnings)` | Insert into New Part for the selected body: writes a new part with one linked `SavedExtBody` and **makes it the active document** ([files/09](entries/files/09-insert-a-body-into-a-new-linked-part.md)) | Verified, SW 2026 SP0 (34.0.0), contribution 2026-12-22 |

## IEquationMgr (from `IModelDoc2.GetEquationMgr`)

| Member | Purpose | Status |
|---|---|---|
| `GetCount` | How many equations, global variables included | Verified, SW 2026 SP1.1 |
| `Equation[i]` | The raw equation text, in editor order | Verified, SW 2026 SP1.1 |
| `Add2(-1, text, True)` | Append an equation, `"Name"= expression`; returns its index, or `-1` if refused | Verified, SW 2026 (34.0.0) |
| `Add2` linking a mate dimension to a global in an assembly with **several configurations** | Returned **−1** (the global itself went in); the same call had linked another mate's `D1` while only `Default` existed. `Add3` was not tried there ([assemblies/13](entries/assemblies/13-assembly-configurations-from-code.md)) | Verified, SW 2026 (34.1.1) and SW 2024 SP5 (32.5.0), configurations probe 2026-11-14 |
| `Add3(-1, text, True, 2, None)` | **Returned `-1` on a one-configuration part** | Verified not to work there, SW 2026 (34.0.0) |
| `GetCount` | How many equations | Verified, SW 2026 (34.0.0) |
| `Equation(i)` | Read the text. **Indexed put** changes it in place; from Python through `Invoke` | Verified, SW 2026 (34.0.0) |
| `Value(i)` | The evaluated value | Verified, SW 2026 (34.0.0) |
| `GlobalVariable(i)` | Whether it is a global variable | Verified, SW 2026 (34.0.0) |
| `Delete(i)` | Remove one; returned `0` | Verified, SW 2026 (34.0.0) |
| `Status` | `-1` after a refused add | Verified, SW 2026 (34.0.0) |
| `AngularEquationUnits` | Read `1` in a part whose trig evaluated in degrees | Verified, SW 2026 (34.0.0) |
| `SetEquationAndConfigurationOption(i, text, 2, None)` | **Returned `-1` and changed nothing** | Verified not to work, SW 2026 (34.0.0) |
| `SetEquationAndConfigurationOption(i, text, 1 or 3, …)`, `Add3(-1, text, True, 1/2/3, …)`, `Add2(-1, text, True)` on a virtual in-context part with three configurations | **All returned `-1`** ([equations/01](entries/equations/01-global-variables-from-code.md#on-a-virtual-in-context-part)) | Verified not to work, SW 2024 SP5 (32.5.0), 2026-11-15 |
| `Delete(i)` on that part | Returned `0` and **removed the equation**, which could not then be re-added (GOTCHAS §116) | Verified, SW 2024 SP5 (32.5.0), 2026-11-15 |
| `EvaluateAll` | Listed by the probe, never called | Unverified |

## IDisplayDimension and IDimension (from a feature)

| Member | Purpose | Status |
|---|---|---|
| `IFeature.GetFirstDisplayDimension` / `GetNextDisplayDimension(dd)` | Walk a feature's dimensions. There is no all-dimensions collection | Verified, SW 2026 SP1.1 |
| `IDisplayDimension.GetDimension` | The `IDimension` behind the annotation | Verified, SW 2026 SP1.1 |
| `IDimension.FullName` | Qualified name, as the equation editor spells it | Verified, SW 2026 SP1.1 |
| `IDimension.GetSystemValue2(config)` | Value **in metres**. `""` is the active configuration | Verified, SW 2026 SP1.1 |
| `IDimension.SetSystemValue3(value_m, 3, names)` | A distance mate's value in the listed configurations (`3` = `swSetValue_InSpecificConfigurations`, from `swconst.tlb`), **metres**; returned `0` (`swSetValue_Successful`), also for a configuration that was not active; survived a save and reopen ([assemblies/13](entries/assemblies/13-assembly-configurations-from-code.md)) | Verified, SW 2026 (34.1.1) and SW 2024 SP5 (32.5.0), configurations probe 2026-11-14 |
| `IDimension.GetSystemValue3(3, names)` | One value per listed configuration, metres, without showing any. **Read 0 for a configuration with no value of its own yet** (GOTCHAS §110); marked nothing on a reopened file | Verified, SW 2026 (34.1.1) and SW 2024 SP5 (32.5.0), configurations probe 2026-11-14 |
| `IDimension.SystemValue` with several configurations | **Did not follow the configuration shown**: read 30 mm in a configuration whose value was 10 mm. Use `GetSystemValue3` with the name (GOTCHAS §110) | Verified, SW 2026 (34.1.1) and SW 2024 SP5 (32.5.0), configurations probe 2026-11-14 |
| `IDimension.SetSystemValue3(value_m, 1, None)` | The **shown** configuration only (`1` = `swSetValue_InThisConfiguration`); returned 0. Show each configuration, re-fetch the dimension, set, rebuild | Verified, SW 2024 (32.5.0), 2026-11-16 |
| `IDimension.SetSystemValue3(value_m, 2, [name])` | `2` is `swSetValue_InAllConfigurations`; the name list did not narrow it: four calls read back `[0, 40.5, 0, 0]` mm (GOTCHAS §123) | Verified not to set that configuration, SW 2024 (32.5.0), 2026-11-16 |
| `IDimension.GetSystemValue3(2, names)` / `GetSystemValue3(1, None)` | One value per name, metres or radians; the shown configuration's value | Verified, SW 2024 (32.5.0), 2026-11-16 |

## IFeatureManager (from `IModelDoc2.FeatureManager`)

| Member | Purpose | Status |
|---|---|---|
| `InsertFeatureTreeFolder2(type)` | Folder around the current selection. Pass `2`; see the constants below | Verified, SW 2026 |
| `InsertFeatureTreeFolder2(2)` with **mates** selected | `swFeatureTreeFolder_Containing` (2, read from `swconst.tlb`; 1 `EmptyBefore`, 3 `Mold`) made a folder in the `MateGroup`, and again a folder inside it. In the walk: each folder and each `…___EndTag___` an `FtrFolder`, the mates as ordinary siblings (nested: outer, its mate, inner, its mate, `Folder2___EndTag___`, `Folder1___EndTag___`), the same after a save and reopen; `FeatureByName` found the mates inside. `SetSuppression2` on the folder suppressed its mates and unsuppressing it brought them back ([assemblies/06](entries/assemblies/06-read-every-mate.md)) | Verified, SW 2026 (34.1.1) and SW 2024 SP5 (32.5.0), tier 7/8 2026-11-13/14 |
| `MoveToFolder(folder, feature, moveAfter)` | Would add a feature to an existing folder. **Returned `False` and did nothing, every way it was tried** | Verified not to work, SW 2026 |
| `MoveToFolder("PB Curves", curve, False)` | Re-checked: `False`, nothing moved (GOTCHAS §18) | Verified not to work, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `pv1_facts-20261103-034206` |
| `EnableFeatureTree` | Whether the tree is live; read `True` while the above failed. Set `False` (with `EnableFeatureTreeWindow = False`), a curve reload's `ModifyDefinition` took 12.2 s against 9.7 s with it on: no help there ([curves/12](entries/curves/12-roll-the-tree-back-before-reloading.md)) | Verified, SW 2026; set, SW 2026 SP0.0 2026-09-23 |
| `FeatureExtrusion3` (23 arguments) | Blind boss from the selected sketch, depth in metres; returns the feature | Verified, SW 2026 (34.0.0) |
| `FeatureExtrusion3` with the 18th argument (Merge) `False` | Each extrusion its own body; typed `ICE` when another body existed (GOTCHAS §143). From a plane offset to −Z it still grew toward +Z (GOTCHAS §142) | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p6_bodies-20261103-041327`, `-041508` |
| `FeatureCut4` (27 arguments) | Cut from the selected sketch. **Through all in the default direction returned `None`**; both directions (end condition 9) cut | Verified, SW 2026 (34.0.0) |
| `FeatureCircularPattern5` (14 arguments) | Pattern the feature at mark 4 about the axis at mark 1; two `"NULL"` strings. On twisted cuts the fifth argument (geometry pattern) `True` made the same solid and rebuilt in about half the time (helical runs 2026-09-15) | Verified, SW 2026 (34.0.0) |
| `FeatureRevolve2` (20 arguments) | Revolve the selected sketch a full turn (radians) about its centreline, or about the line at mark 16; returns a `Revolution` | Verified, SW 2026 (34.0.0), dev runs 2026-09-15 |
| `InsertRefPlane(2, 0, 4, 0, 0, 0)` | Plane perpendicular to the line at mark 0 and coincident with the point at mark 1. Its sketch frame kept its signs as the line moved; the plane has no dimension | Verified, SW 2026 (34.0.0), dev runs 2026-09-15 |
| `InsertCutBlend` (12 arguments) | Lofted cut through the sketches selected at mark 1, in order; returns a `BlendCut`. Removed the frustum exactly | Verified, SW 2026 (34.0.0), dev runs 2026-09-15 |
| `InsertMoveCopyBody2` (12 arguments) | Turned the body selected at mark 1 by 30° about Y; returns a `MoveCopyBody`. **The feature has no dimension**, so no global can drive it (GOTCHAS §44) | Verified, SW 2026 (34.0.0), run 20260915-015506 |
| `InsertRefPlane(8 \| 256, d, 0, 0, 0, 0)` | Plane at distance `d` (metres) from the selected plane. From the Front plane, unflipped is on the +Z side and `256` OR-ed in puts it on −Z; both sketches face +Z. Its one dimension, `D1`, links to a global | Verified, SW 2026 (34.0.0), helical runs 2026-09-15 |
| `InsertProtrusionSwept4` (20 arguments) | Swept boss: profile at mark 1, path at mark 4; third argument twist control (8, constant along path), sixteenth the twist in **radians**. **The twist's sign is ignored** (GOTCHAS §45). Returns a `Sweep` | Verified, SW 2026 (34.0.0), helical runs 2026-09-15 |
| `InsertCutSwept5` (22 arguments) | Swept cut, same marks; third argument twist control, fifteenth the twist in radians. Started ahead of the face it removed A·w and left one body. Returns a `SweepCut` | Verified, SW 2026 (34.0.0), helical runs 2026-09-15 |
| `InsertCutSwept4` (19 arguments) | Listed by the probe as a fallback, never called | Unverified |
| `InsertProtrusionBlend2` (18 arguments) | Solid loft through the curves at mark 1, in order, along the guides at mark 2: `False, keepTangency, False, 1.0, 0, 0, 1.0, 1.0, False, False, False, 0.0, 0.0, 0, merge, False, True, guideInfluence`. With tangency on and influence `0` (To next guide) it **reproduced a hand-made loft exactly**. Some solids were refused where the same surface loft was made | Verified, SW 2026, Airfoil Converter 2026-09-16 |
| `GetFeatures(False)` | Every feature, sub-features included, in one call; about half the time of a `FirstFeature`/`GetNextFeature` walk. Order and folder end tags not checked | Verified, SW 2026, Airfoil Converter 2026-09-16 |
| `InsertMirrorFeature2(True, False, True, False, 0)` | Mirror the body at mark 256 about the plane at mark 2, merged into one `MirrorSolid` body. **With the body at mark 1 it returned `None`** (GOTCHAS §47) | Verified, SW 2026 (34.0.0), helical runs 2026-09-15 |
| `InsertNetBlend2(2, n1, n2, False, 0.0001, False, True, True, True, False, -1, -1, False, -1, False, False, -1, False, -1, True, False)` | **A Boundary Surface** (type 2, surface) over the curves selected at `8192·(i+1)+d`: imported curves, composites, or an edge as a profile. **Returns `None` even when it builds**; find it by `GetFeatureCount` and `GetLastFeatureAdded`. Feature type `NetBlend`, default name `Boundary-Surface1`. 0.28–0.4 s. Refused (`None`, no feature) with no direction-2 curves, and with a face as a profile ([surfacing/06](entries/surfacing/06-boundary-surface-from-code.md)) | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p10_boundary-20261103-032408`, `p9_creases-20261103-040239`, `-041135`, `p11_nose-20261103-040531`, `-042911` |
| `SetNetBlendCurveData(dir, index, tangency, draft, length, applyToAll)` | Per-curve data before `InsertNetBlend2`, `dir` 0 or 1; returns `None`. Stored: read back inside `AccessSelections`. **Tangency 3 or 4 on an edge profile did not change the shape** (GOTCHAS §135, cause not established) | Verified stored; the tangency's effect not observed, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p11_nose-20261103-042911` |
| `SetNetBlendDirectionData(dir, influence, trim, closed, unused)` | Per-direction data; returns `None`. Influence 32 global, 0 to next curve: direction-2 influence 0 changed the surface | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p11_nose-20261103-042911` |
| `InsertBoundarySurface` | **Does not exist**: `GetIDsOfNames` refused it here and on `IModelDoc2`. The Boundary Surface is `InsertNetBlend2` | Verified absent, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p10_boundary-20261103-032408` |
| `InsertCombineFeature(15903, null, null)` | Combine Add (`swBodyOperationType_e.SWBODYADD` 15903) of the bodies selected as `SOLIDBODY` at mark 2; returns the `CombineBodies` feature, 2 solids → 1. **Its `GetFaces` is empty** (GOTCHAS §146) ([features/14](entries/features/14-combine-solid-bodies.md)) | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p12_junction-20261103-043842` |
| `InsertProtrusionBlend2(…, merge True, …)` (15th argument) | The solid loft merged into the existing solid: one body, the combine's volume to 0.1 mm³ | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p12_junction-20261103-043842` |
| `InsertCutSurface(False, -1, True, False, VARIANT(VT_ARRAY \| VT_DISPATCH, [body]), out err)` | Cut With Surface: the selected plane cuts only the listed body; `SurfCut`, err 0; kept the side the plane's normal points to ([features/15](entries/features/15-cut-a-body-with-a-plane.md)) | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p12_junction-20261103-035715` |
| `PreTrimSurface(mutual, splitSys, linear, remove)` | Starts a trim with the tools (or the mutual pair) already selected, and **clears the selection** (GOTCHAS §145). `(True, True, False, False)` mutual and `(False, False, False, False)` standard built ([surfacing/07](entries/surfacing/07-trim-a-surface-from-code.md)) | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p12_junction-20261103-043842`, `p13_fairing-20261103-043914` |
| `PostTrimSurface(True)` | Ends it, keeping the pieces selected after `PreTrimSurface`; returns the `TrimRefSurface`, **whose `GetFaces` is empty** (GOTCHAS §146). With nothing selected before `PreTrimSurface`, returned `None` and made nothing; with another sheet's edge as the tool, made nothing | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p12_junction-20261103-043842`, `-040255`, `p13_fairing-20261103-043914` |
| `EditRollback(action, featureName)` | Move the rollback bar. `swMoveRollbackBarTo_e` **1 End, 2 PreviousPosition, 3 BeforeFeature, 4 AfterFeature**, read off this machine's `swconst.tlb`. `4` with a name 0.1–0.3 s, `1` with `""` 0.8–25 s. **`2` answers `True` and moves nothing** (GOTCHAS §57); `3` not tried | Verified for 1 and 4, verified not to work for 2, SW 2026 SP0.0, Airfoil Converter 2026-09-22 |
| `GetRollbackBarPosition` | Where the bar is. **Not reachable through pywin32 late binding**: attribute access raised `AttributeError: <unknown>.GetRollbackBarPosition` | Verified not to work from Python, SW 2026 SP0.0, Airfoil Converter 2026-09-22 |
| `InsertSewRefSurface(True, tryToFormSolid, False, 1e-4, 1e-4)` | Knit the selected surface bodies; tolerances in **metres** (1e-4 m = 0.1 mm). 0.2–8.4 s. Feature type `SewRefSurface`. **With `tryToFormSolid` `True` it can sew a sheet and still make a feature** — count the solid bodies (GOTCHAS §61). Deleting it leaves the sheets it knitted in the tree | Verified, SW 2026 SP0.0, Airfoil Converter 2026-09-22 |
| `InsertRevolvedRefSurface(2π, False, 0, 0)` | A surface revolve of the selected sketch (open profile and one centreline; nothing else selected), a full turn in radians. Feature type `RevolvRefSurf`, one face, one circular edge ([features/13](entries/features/13-surface-revolve-from-an-imported-curve.md)). The last three arguments not varied | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p11_nose-20261103-035854`, `-041026` |
| `InsertSewRefSurface(True, False, False, 1e-4, 1e-4)` then `(True, True, False, 1e-4, 1e-4)` | A revolve and a Boundary Surface knitted to one sheet, then with a planar cap to one solid (0 → 1 solid bodies) ([surfacing/04](entries/surfacing/04-cap-a-refused-loft-into-a-solid.md#the-same-knit-on-a-revolve-and-a-boundary-surface)) | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p11_nose-20261103-035854` |
| `InsertFillSurface2(3, 0, boundaries, contacts, null, null)` | A filled surface over edges. Capped the same ends as the planar surface. **Needs typed arrays**: `VARIANT(VT_ARRAY\|VT_DISPATCH, edges)` and `VARIANT(VT_ARRAY\|VT_I4, [0]*n)`. Five other argument forms — a `SelectData`, Python tuples, a typed null, "read the selection", and the obsolete `InsertFillSurface` — returned `None` in 3.9–4.5 s each | Verified in that one form, SW 2026 SP0.0, Airfoil Converter 2026-09-22 |
| `InsertProtrusionBlend2` (18 arguments) | Also: **a refused solid returns `Nothing` with no feature, no error and no dialog**, after 7–9.5 s. On one wing it refused at 1.30–1.40 mm of inward offset and built at 1.25 and 1.45–1.60, from the same code; one guide curve was responsible ([surfacing/03](entries/surfacing/03-how-a-loft-fills-between-profiles.md)) | Verified, SW 2026 SP0.0, Airfoil Converter 2026-09-22 |
| `FeatureCut3` | Listed by the probe, never called | Unverified |
| `FeatureCircularPattern4` | Listed by the probe, never called | Unverified |
| `FeatureCut4(True, False, False, 6, 0, depth, 0, …)` | Mid-plane cut (`swEndCondMidPlane` 6) from a sketch on an offset plane: `depth` is the whole width, centred on the sketch plane (16 mm about Z 13 gave Z 5–21) ([features/02](entries/features/02-cut-extrude.md#a-mid-plane-cut-from-an-offset-plane)) | Verified, SW 2024 (32.5.0), 2026-11-16 |
| `FeatureCut4(False, False, False, 9, 9, …)` skimming an existing hole | An 8 mm circle in a 7.9375 mm bore: returned `None`, nothing cut | Verified not to cut, SW 2024 (32.5.0), 2026-11-15 |
| `InsertReferencePoint(swRefPointAlongCurve, swRefPointAlongCurvePercentage, 50, 1)` on a selected edge | A `RefPoint` at 50 % of the edge's arc length. **The value is percent**: `0.5` made a point at 0.5 % without complaint (GOTCHAS §132) | Verified, SW 2026 SP1.1 (34.1.1), 2026-12-01 |
| `PreSplitBody2()` | Preview a split by the plane selected at mark 0. Returns every visible solid, cut or not; the halves keep the uncut body's name | Verified, SW 2026 SP0 (34.0.0), contribution 2026-12-22 |
| `PostSplitBody2(bodies, false, origins, paths, "")` | Make the `Split` from the pieces passed back, as `DispatchWrapper` arrays, with null origins and empty paths. **Raised 0x80010105 once**, on a hidden document with the pieces reversed ([features/17](entries/features/17-split-a-body-from-code.md)) | Verified, SW 2026 SP0 (34.0.0), contribution 2026-12-22 |

## IFeatureFolder (from `GetSpecificFeature2` on an `FtrFolder`)

| Member | Purpose | Status |
|---|---|---|
| `GetFeatureCount` | How many features the folder holds. **Counts a nested folder's end tag** | Verified, SW 2026 |
| `GetFeatures` | The features it holds, a nested folder's end tag included. **A folder and its own end tag answer with the same list**, which is how the tag is told apart: it comes after the list's first item in the walk ([curves/11](entries/curves/11-feature-tree-folders.md)) | Verified, SW 2026 SP0.0, 14 folder features of a real part, 2026-09-24 |

## IFeature

| Member | Purpose | Status |
|---|---|---|
| `Name` | Read and write. **Read it back after writing** | Verified |
| `GetNextFeature` | Next sibling in the tree | Verified |
| `GetTypeName2` | Type string, e.g. `"CurveInFile"`, `"CompositeCurve"` | Verified |
| `GetDefinition` | Feature data you can modify. **Returns `Nothing` on a surface loft (`BlendRefSurface`)**, an object on a solid loft (`Blend`) — so a surface loft's profiles cannot be edited through it (GOTCHAS §68) | Verified; `Nothing` on `BlendRefSurface`, SW 2026 SP0.0, Airfoil Converter 2026-09-27 |
| `GetDefinition` on a **Boundary Surface** (`NetBlend`) | Returns an object, `IBoundaryBossFeatureData` (below), unlike a surface loft | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p10_boundary-20261103-032408` |
| `ModifyDefinition(data, doc, component)` | Commit modified feature data | Verified, SW 2026 |
| `ModifyDefinition(data, doc, null)` with a **Boundary Surface's** data | Returned `True` and **turned the open surface into a capped solid**, even with nothing changed, with or without `AccessSelections` (GOTCHAS §134). Never commit it | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p10c_modify-20261103-042906`, `-042914`, `-042939` |
| `GetSpecificFeature2` | The concrete feature behind a reference plane; on an `FtrFolder`, the `IFeatureFolder`; on a sketch feature, the `ISketch` | Verified |
| `GetParents` | The features this one is built on. On a composite curve, the curves it joins, in **0.001 s** and without the rollback `AccessSelections` makes (12.9 s); order not promised, so compare as a set ([curves/06](entries/curves/06-composite-curve.md)) | Verified, SW 2026 SP0.0, Airfoil Converter 2026-09-23 |
| `Select2(append, mark)` | Select this feature. Works where `SelectByID2` with `"BODYFEATURE"` returned `False`. Judge by the selection count | Verified, SW 2026 |
| `ListExternalFileReferences2` | External references of one feature | Unverified |
| `SetSuppression2(action, 1, None)` | Suppress (`0`) or unsuppress (`1`) in this configuration, to export one loft at a time. In the code whose STEP files were measured, but whether it accepted the bare `None` and isolated the body was not recorded | Unverified, Airfoil Converter 2026-09-16 |
| `IsRolledBack` | Whether this feature is below the rollback bar. A genuine `bool` through late binding, and the thing to trust where `EditRollback`'s return cannot be | Verified, SW 2026 SP0.0, Airfoil Converter 2026-09-22 |
| `IsSuppressed` | Whether it is suppressed. A property get, answers a `bool` | Verified, SW 2026 SP0.0, Airfoil Converter 2026-09-22 |
| `Name` (put) onto a name another feature holds | Dropped silently: the feature kept its default name (`Curve8`); no error (GOTCHAS §8) | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `pv1_facts-20261103-034206` |
| `SetSuppression2(action, 1, None)` | Suppress (`0`) or unsuppress (`1`) in this configuration. The bare `None` **is** accepted here. **It cascades**: on one part it suppressed 74 features built on the one asked for, and unsuppressing that one restored none of them (GOTCHAS §62) | Verified, SW 2026 SP0.0, Airfoil Converter 2026-09-22 |
| `GetFaces` | The faces a feature made. A property get. The route to a feature's **body**, which a feature does not offer: take a face and ask it | Verified, SW 2026 SP0.0, Airfoil Converter 2026-09-22 |
| `GetErrorCode2(ByRef bool)` | A feature's error code, `0` for clean, with a by-ref warning flag passed as `VARIANT(VT_BYREF \| VT_BOOL, False)`. Read `1` on each of a part's 13 pre-existing failures | Verified, SW 2026 SP0.0, Airfoil Converter 2026-09-22 |
| `GetErrorCode2(ByRef bool)`, the out | Through pywin32 it returned the code as a plain int and wrote the warning flag into the VARIANT's `.value` (GOTCHAS §136) | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p10_boundary-20261103-032408` |
| `SetSuppression2(action, 1, None)` on a **mate** | Suppress (`0`) or unsuppress (`1`) one mate under `MateGroup`; `IsSuppressed` read `True` then `False`. No cascade seen on mates ([assemblies/05](entries/assemblies/05-test-motion-with-the-drag-operator.md)) | Verified, SW 2024 SP5 (32.5.0), 2026-10-06 |
| `GetDefinition` on a **mate** | `IGearMateFeatureData` on `MateGearDim`, `IDistanceMateFeatureData` on distance mates; concentric and coincident data answered `MateAlignment`; a concentric also answers `LockRotation` (GOTCHAS §117); `MateCoordinate` answered none of the members tried | Verified, SW 2024 SP5 (32.5.0), 2026-10-28 |
| `GetErrorCode2(ByRef bool)` on a **mate** | `0` on a solved mate; **51** with the warning flag `True` on mates left unsolved after a `Transform2` put and rebuild (GOTCHAS §73) | Verified, SW 2024 SP5 (32.5.0), 2026-10-06 |
| `SetSuppression2(0, 3, names)` on a **mate** | Suppress it in the **listed** configurations (`3`), leaving it live in the rest: one configuration's position mates ([assemblies/07](entries/assemblies/07-configurations-that-hold-different-positions.md)) | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `IsSuppressed2(3, names)` | One suppression flag per listed configuration, without switching configuration | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `SetSuppression2(0 / 1, 3, VARIANT(VT_ARRAY \| VT_BSTR, names))` on a mate, straight after `AddConfiguration2` | **Misreported both ways** with no rebuild between: the first call raised `0x80010105` yet took effect, the second returned False and did nothing. After a top-only rebuild every call returned True and read back as set (GOTCHAS §109, [assemblies/13](entries/assemblies/13-assembly-configurations-from-code.md)) | Verified, SW 2026 (34.1.1) and SW 2024 SP5 (32.5.0), configurations probe 2026-11-14 |
| `IsSuppressed2(3, names)` on mates, several configurations | Read back as set unshown, after each show, after deleting `Default`, after a save and reopen; marked no document | Verified, SW 2026 (34.1.1) and SW 2024 SP5 (32.5.0), configurations probe 2026-11-14 |
| `GetFirstDisplayDimension` / `GetNextDisplayDimension(prev)` | Walk a feature's dimensions; includes its sketch's | Verified, SW 2026 (34.0.0) |
| `GetFirstSubFeature` / `GetNextSubFeature` | Children, e.g. the mates under `MateGroup`, or the sketch a feature was made from. **Step children with `GetNextSubFeature`**: `GetNextFeature` from a child walked on through the main tree and repeated names | Verified, SW 2026 (34.0.0) |
| `Name` (put) on a **mate** | Renamed a lock, a gear mate, an axis mate, a distance mate and a suppressed lock; each read back, nothing moved, and each was found by its new name after a reopen | Verified, SW 2026 (34.1.1) and SW 2024 SP5 (32.5.0), tier 7/8 2026-11-13/14 |
| `SetSuppression2(0 / 1, 1, None)` on gear mates, locks and angle mates | Suppressed and unsuppressed, judged by `IsSuppressed2(1, null)`, every time. A lock suppressed, its gear put, then unsuppressed **re-took the new relative frame** ([assemblies/11](entries/assemblies/11-change-a-mated-gear-train.md)) | Verified, SW 2026 (34.0.0, 34.1.1) and SW 2024 SP5 (32.5.0), tier 7/8 2026-11-13/14 |
| `GetErrorCode2(ByRef bool)` on an over-defined mate | 2026: **47** on the mate at fault (warning `False`), **46** on the mates it fights (warning `True`), sometimes 1. 2024: **51** for every one of them (GOTCHAS §95) | Verified, SW 2026 (34.0.0, 34.1.1) and SW 2024 SP5 (32.5.0), tier 7/8 2026-11-13/14 |
| `ModifyDefinition(data, doc, None)` on a **gear mate** | Returned `True` and changed the ratio. **On SW 2024 the assembly could then not be closed** (GOTCHAS §97), also with that probe alone in a fresh session; on 2026 it closed. Delete and re-add the mate instead | Verified, SW 2026 (34.1.1) and SW 2024 SP5 (32.5.0), tier 7/8 2026-11-13/14 |
| `GetDefinition` on a gear mate, read only | `GearRatioNumerator` / `GearRatioDenominator` read, the object released, no `ModifyDefinition`: **no document marked modified** | Verified, SW 2026 (34.1.1) and SW 2024 SP5 (32.5.0), tier 7/8 2026-11-13/14 |
| `Name` (put) straight after `AddMate5` | In a new unsaved assembly, each mate read its new name back at once and was found by it after a save and reopen | Verified, SW 2026 (34.1.1) and SW 2024 SP5 (32.5.0), tier 7/8 2026-11-13/14 |
| `SetSuppression2(1, 1, None)` on a mate already on | Returned `True`, left it on, no error, and **marked the assembly modified**: `GetSaveFlag` read straight before and after, nothing between, went `False` → `True` for the assembly alone (GOTCHAS §103) | Verified, SW 2026 (34.1.1) and SW 2024 SP5 (32.5.0), tier 7/8 2026-11-13/14 (runs 20261114-105135, 20261114-111150) |
| `GetErrorCode2(ByRef bool)` on a **suppressed** mate | 0, warning `False`, even for a mate that over-defined the assembly when on (GOTCHAS §103) | Verified, SW 2026 (34.1.1) and SW 2024 SP5 (32.5.0), tier 7/8 2026-11-13/14 |
| `SetSuppression2(0, 2, None)` on a **mate** | `2` is `swAllConfiguration`: returned `True` and suppressed the mate in both configurations of a two-configuration assembly, `IsSuppressed` `True` in each after `ShowConfiguration2` (GOTCHAS §122) | Verified, SW 2024 SP5 (32.5.0), 2026-11-24 |
| `SetSuppression2(0, 1, None)` then `SetSuppression2(2, 1, None)` on a gear mate | Suppress and unsuppress in the **shown** configuration only, around a `Transform2` put that phased teeth per configuration; action `2` is `swUnSuppressDependent`. `IsSuppressed2(2, names)` read `[True, True, False]` after an unsuppress in the third | Verified, SW 2024 (32.5.0), 2026-11-16 |
| `Select2(False, 0)` + `IModelDoc2.EditDelete()` on a part's `MateReference` (`PosGroupFolder`) | Deleted a Toolbox mate reference at error 51; the component's error in the assembly went with it (GOTCHAS §127) | Verified, SW 2024 (32.5.0), 2026-11-16 |
| `SetBody2(body, applyUserIds)` on a `RefSurface` | Replace an imported surface feature's body in place. Returned `true` on a **non-base** `CreateFeatureFromBody3` feature and on a STEP-imported base feature (the help says both that it replaces a ref-surface body from imported geometry and that a non-base feature returns false). With `true`, features on faces follow faces with the same user face ID; with `false` the swap succeeds, features on the swapped faces error and an edge sketch goes stale (warning 51) ([surfacing/05](entries/surfacing/05-replace-an-imported-body-in-place.md)) | Verified, SW 2026 SP1.1 (34.1.1), 2026-12-01 |
| `GetID()` | The feature's number in its part. A body linked by Insert into New Part follows it. Deleted features' numbers are not reused | Verified, SW 2026 SP0 (34.0.0), contribution 2026-12-22 |

## Curve feature data (from `GetDefinition` on a CurveInFile)

| Member | Purpose | Status |
|---|---|---|
| `LoadPointsFromFile(path)` | Replace the points from a file, in place | Verified, SW 2026 |
| `PointArray` | The points it holds, flat, in metres | Verified, SW 2026 |
| `GetPointCount` | **The number of doubles**, not points: 99 for 33 points, inserted or streamed. Count points from `PointArray` | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `pv1_facts-20261103-034206` |

## Composite curve feature data (from `IFeature.GetDefinition` on a `CompositeCurve`)

The interface name was not recorded in the source; see [curves/06](entries/curves/06-composite-curve.md).

| Member | Purpose | Status |
|---|---|---|
| `AccessSelections(doc, null)` | Open the definition's selections for reading. Returned `True` in 0.1 s — and **rolled the model back to just before the feature**, which the help documents and which is easy to read past (GOTCHAS §59) | Verified, SW 2026 SP0.0, Airfoil Converter 2026-09-22 |
| `GetEntitiesToJoin(ByRef types)` | The curves the composite joins, as objects with `Name`, in join order; `types` passed as `VARIANT(VT_BYREF \| VT_VARIANT, None)`. Three curves back off a three-piece composite, whole read 3.2–4.5 s | Verified, SW 2026 SP0.0, Airfoil Converter 2026-09-22 |
| `ReleaseSelectionAccess` | Close them again, in a `finally`; rolls the tree forward again in 0.9 s. **A `Sub`, so late binding hands it over as an uncalled method object** — call it with parentheses (GOTCHAS §55) | Verified, SW 2026 SP0.0, Airfoil Converter 2026-09-22 |

## IBoundaryBossFeatureData (from `IFeature.GetDefinition` on a `NetBlend`)

A Boundary Surface's feature data. **Read it inside `AccessSelections`**: outside,
the tangency, tangent length and influence getters read 0 whatever was set.
**Never commit it** with `ModifyDefinition` (GOTCHAS §134). See
[surfacing/06](entries/surfacing/06-boundary-surface-from-code.md).

| Member | Purpose | Status |
|---|---|---|

| Member | Purpose | Status |
|---|---|---|
| `GetCurvesCount(dir)` | Curves per direction, `dir` 0 or 1: 6 and 4 on a six-section, four-guide surface; also outside `AccessSelections` | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p10_boundary-20261103-032408` |
| `D1Curves` / `D2Curves` (get) | The curves, as `IFeature` objects | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p10c_modify-20261103-042939` |
| `D1Curves` / `D2Curves` (put) | **Ignored from late-bound Python**: arrays of `IFeature`, `IReferenceCurve` or `IEdge`, as `VARIANT(VT_ARRAY \| VT_DISPATCH)` by attribute, as a tuple, or by `Invoke(DISPATCH_PROPERTYPUT)`, 36 puts, none read back changed. Early binding, VBA and selection-manager arrays not tried (GOTCHAS §14) | Verified not to work from Python, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p10c_modify-20261103-042939` |
| `D1CurveInfluence` / `D2CurveInfluence` | The per-direction influence: 32 inside access, as set; 0 outside | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p11_nose-20261103-042911` |
| `GetGuideTangencyType(dir, i)` | The per-curve end condition: 4, 3 or 0 as set, inside access; 0 outside | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p11_nose-20261103-042911` |
| `GetTangentLength(dir, i)` / `GetTangentInfluence(dir, i)` / `GetTangentApplyToAll(dir, i)` | 1.0 / −1.0 (unset) / the `applyToAll` passed, inside access | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p11_nose-20261103-042911` |
| `SetGuideTangencyType(dir, i, t)` / `SetTangentInfluence(dir, i, v)` / `SetTangentLength(dir, i, v)` | Stored inside access (read back 4, 1.0, 1.0); the commit that would apply them caps the surface, and the joint did not change | Verified stored, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p11_nose-20261103-040238`, `-042911` |
| `AccessSelections(doc, null)` | Opens the selections; rolls the tree back (GOTCHAS §59) | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p10c_modify-20261103-042859` |
| `ReleaseSelectionAccess()` | Rolls it forward with the geometry unchanged. Must be **called** (GOTCHAS §55) | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p10c_modify-20261103-042859` |
| `MergeTangentFaces` / `TrimByD1` | Read `True` / `False` on a surface built as in surfacing/06 | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p10_boundary-20261103-032408` |

## ISweepFeatureData (from `IFeature.GetDefinition` on a `Sweep` or `SweepCut`)

| Member | Purpose | Status |
|---|---|---|
| `TwistControlType` | Read `8` on a sweep made with constant twist along path | Verified, SW 2026 (34.0.0), helical runs 2026-09-15 |
| `GetTwistAngle` | The twist in **radians**; read 1.5707963267948966 for a quarter turn | Verified, SW 2026 (34.0.0), helical runs 2026-09-15 |
| `AccessSelections(doc, component)` | Called before changing the definition, component a typed null in a part; returned `True` | Verified, SW 2026 (34.0.0), helical runs 2026-09-15 |
| `D1ReverseTwistDir` | Read `False` by default; set `True` and committed with `IFeature.ModifyDefinition(data, doc, null)`, which returned `True`, it turned the twist the other way. The only way found to get the other hand (GOTCHAS §45). The tool applies it to a `SweepCut` | Verified, SW 2026 (34.0.0), helical runs 2026-09-15 |

## ISplitBodyFeatureData (from `IFeature.GetDefinition` on a `Split`)

| Member | Purpose | Status |
|---|---|---|
| `AccessSelections(doc, null)` | Open the definition. **Without it the piece count reads 0** on a sound split | Verified, SW 2026 SP0 (34.0.0), contribution 2026-12-22 |
| `GetSplitBodies(out bodies, out paths, out flags)`, `GetSplitBodiesCount()` | The pieces the split has stored. A count of 0 inside `AccessSelections` is a split that fails at the next full rebuild (GOTCHAS §151) | Verified, SW 2026 SP0 (34.0.0), contribution 2026-12-22 |
| `SetSplitBodies2(paths, flags, origins)` | Change which pieces are marked | **Did not work**, SW 2026 SP0 (34.0.0), contribution 2026-12-22: no effect on a split with no pieces stored, though `ModifyDefinition` returned `True`; one flag `false` on a two-piece split raised 0x80010105 |

## ISketchManager

| Member | Purpose | Status |
|---|---|---|
| `InsertSketch(rebuild)` | Open a 2D sketch on the current selection; call again to close | Verified, SW 2026 (34.0.0) |
| `InsertSketch(True)` to leave a sketch on a **hidden** part | Did not leave it: `GetActiveSketch2` still returned the sketch. `IModelDoc2.EditRebuild3` did clear it (GOTCHAS §120) | Fails on a hidden part, SW 2024 SP5 (32.5.0), 2026-11-26 |
| `Insert3DSketch(True)` | Open a 3D sketch; call again to close it (a toggle). `ActiveSketch` read a sketch after the first call and `None` after the second; the new feature's type is `3DProfileFeature` ([sketches/02](entries/sketches/02-3d-sketch-as-vba.md)) | Verified, SW 2026 (34.1.1) step by step; SW 2024 SP5 (32.5.0) inside an application build, 2026-11-14 |
| `Insert3DSketch2(rebuild)` | **Not a member of `ISketchManager`**: a late-bound call raised `AttributeError: <unknown>.Insert3DSketch2`. This ledger first listed it here as the way to open a 3D sketch; use `Insert3DSketch` | Verified absent, SW 2026 (34.1.1), 2026-11-14 |
| `ActiveSketch` | The sketch being edited, or `Nothing` after closing. The Airfoil Converter refuses to select anything while it is not `None` (GOTCHAS §51) | Verified, SW 2026 (34.0.0) |
| `AddToDB` / `DisplayWhenAdded` | Set `True` / `False` while drawing, restored after; `AddToDB` read back | Verified, SW 2026 (34.0.0) |
| `AddToDB = True` while drawing | **Stops sketch inference** moving what code draws: without it a line 2.2° off horizontal was made horizontal, an end moving 0.395 mm (GOTCHAS §141) | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p1_sketch_read-20261103-043300`, `-043327` |
| `CreatePoint(x, y, z)` | A sketch point, in metres | Verified, SW 2026 (34.0.0) |
| `CreateLine(x1, y1, z1, x2, y2, z2)` | A line, in metres. In a 3D sketch too, with real z; the line's segment selected as `"Line1@<sketch>"`, `EXTSKETCHSEGMENT`, made a reference axis with `InsertAxis2(True)` ([sketches/02](entries/sketches/02-3d-sketch-as-vba.md)) | Verified, SW 2026 (34.0.0); in a 3D sketch SW 2026 (34.1.1) and SW 2024 SP5 (32.5.0), 2026-11-14 |
| `CreateLine2(x1, y1, z1, x2, y2, z2)` | A line, in metres | Unverified |
| `CreateCenterLine(x1, y1, z1, x2, y2, z2)` | A construction line | Verified, SW 2026 (34.0.0) |
| `CreateArc(cx, cy, cz, sx, sy, sz, ex, ey, ez, dir)` | An arc. `1` counter-clockwise from the start, `-1` clockwise | Verified, SW 2026 (34.0.0) |
| `Create3PointArc(x1, y1, z1, x2, y2, z2, x3, y3, z3)` | An arc through three points | Verified, SW 2026 (34.0.0) |
| `CreateCircleByRadius(cx, cy, cz, r)` | A circle | Verified, SW 2026 (34.0.0) |
| `CreateCircle(cx, cy, cz, px, py, pz)` | A circle through a point | Verified, SW 2026 (34.0.0) |
| `CreateSpline(pointArray)` | A spline through a flat array of triples | Unverified |
| `CreateSpline2(points, simulateNaturalEnds)` | A sketch spline through `VARIANT(VT_ARRAY \| VT_R8, [x, y, z, …])` in sketch metres; returns the segment. With `False` the end kept its curvature (0.003055 against 0.003091 /mm) | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p11_nose-20261103-041026`, `p1_sketch_read-20261103-041058` |
| `SketchUseEdge3(False, False)` | Convert Entities: with an imported `CurveInFile` selected (`REFERENCECURVES`, mark 0) in an open sketch, returned `True` and made one spline that **follows later reloads of the curve**. Its end curvature is 0, as the curve's | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p11_nose-20261103-035854` |
| `CreateEquationSpline2(x, y, "", t1, t2, False, 0, 0, 0, True, True)` | Equation Driven Curve. Document units, **radian trig**; `*180/pi` refused (`None`) | Verified, SW 2026 (34.0.0) |
| `AddConstraint(name)` | Add a relation to the current selection. `IModelDoc2.SketchAddConstraints` is the form that has run | Unverified |
| `SketchUseEdge3(false, false)` in a 3D sketch, one edge selected | Convert the edge into the sketch; returned `true`, the sketch (`3DProfileFeature`) had the edge's length | Verified, SW 2026 SP1.1 (34.1.1), 2026-12-01 |

## ISketch (from `ActiveSketch`, or `GetSpecificFeature2` on a sketch feature)

| Member | Purpose | Status |
|---|---|---|
| `GetConstrainedStatus` | 2 under-defined, 3 fully defined (4 over, from the type library, not observed) | Verified, SW 2026 (34.0.0) |
| `GetSketchSegments` | The segments, still there after closing | Verified, SW 2026 (34.0.0) |
| `GetSketchPoints2` | The sketch points, e.g. a curve's ends, or the origin's on `OriginProfileFeature` | Verified, SW 2026 (34.0.0) |

## ISketchSegment / ISketchPoint

| Member | Purpose | Status |
|---|---|---|
| `GetStartPoint2` / `GetEndPoint2` | A segment's endpoints, as selectable objects | Verified, SW 2026 (34.0.0) |
| `GetCenterPoint2` | An arc or circle centre | Verified, SW 2026 (34.0.0) |
| `ConstructionGeometry` | Toggle construction. Verified on a line; availability on a bare point varies by version | Verified on a line, SW 2026 (34.0.0) |
| `ConstructionGeometry` (read) | True on a `CreateCenterLine` line and on a line set construction; how a reader drops them ([reading/18](entries/reading/18-read-a-sketch-as-one-ordered-loop.md)) | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p1_sketch_read-20261103-041058` |
| `GetCurve` (ISketchSegment) | The segment's `ICurve`, **in sketch space**: a line's is unbounded (`GetEndParams` −10000 … 10000), an arc's the whole circle (0 … 2π, closed, periodic), a spline's 0 … 1 | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p1_sketch_read-20261103-041058` |
| `GetRotationDir` (ISketchArc) | −1 / 1, as drawn by `CreateArc(…, -1 / 1)` | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p1_sketch_read-20261103-041058` |
| `Select4(append, data)` | Add to the selection. From Python, `data` a typed null dispatch. Failed once on a new sketch point, not reproduced in 14 trials (GOTCHAS §36) | Verified, SW 2026 (34.0.0) |
| `X` / `Y` / `Z` | A sketch point's coordinates, in **sketch** space | Verified |
| `GetType` | 0 line, 1 arc (a circle reads 1), 3 spline | Verified, SW 2026 (34.0.0) |
| `GetLength` | Length in metres | Verified, SW 2026 (34.0.0) |
| `GetRadius` (ISketchArc) | Radius in metres, arcs and circles | Verified, SW 2026 (34.0.0) |
| `GetPoints2` (ISketchSpline) | The spline's points as sketch point objects, not doubles | Verified, SW 2026 (34.0.0) |
| `SetCoords(x, y, z)` (ISketchPoint) | Move a spline's fit point (from `GetPoints2`) inside `EditSketch`, sketch metres; 25 of 25 `True`, read back within 1.4e-14 mm, and the spline and everything built on it followed | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p11_nose-20261103-041026` |
| `GetName` (ISketchSegment) | The segment's name, e.g. `'Line2'`, for `SelectByID2` after the sketch closes | Verified, SW 2026 (34.0.0), dev runs 2026-09-15 |

## ISelectionMgr

| Member | Purpose | Status |
|---|---|---|
| `GetSelectedObjectCount2(mark)` | How many things are selected. `-1` = any mark | Verified |
| `GetSelectedObject6(index, mark)` | The selected object, 1-based | Verified |
| `GetSelectedObjectType3(index, mark)` | A `swSelectType_e` number | Verified |
| `GetSelectedObjectsSketch(index)` | The sketch a selected entity belongs to | Verified |
| `CreateSelectData` | A selection data object; set `Mark` on it before `IBody2.Select2` | Verified, SW 2026 (34.0.0), run 20260915-015506 and helical runs 2026-09-15 |
| `CreateSelectData`, with `Mark` 8193 | Mark carried into `IEntity.Select4` for an edge as Boundary Surface profile 0; marks read back by `GetSelectedObjectMark` as `[8193, 16385, …, 8194, …]` | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p9_creases-20261103-041135`, `p11_nose-20261103-042911` |
| `GetSelectedObjectMark(index)` | The mark a selected object carries, 1-based index | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p11_nose-20261103-042911` |
| `AddSelectionListObject(obj, null)` | Select an object handed back by another call (here `D1Curves[0]`); returned `True`, after which `GetSelectedObjectType3` classified it | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p11_nose-20261103-042911` |
| `CreateSelectData` with `Mark = 1`, for `IComponent2.Select4` | Whole components selected at mark 1 for a lock mate; also for `Select4` on the object `GetCorresponding` returned | Verified, SW 2026 (34.0.0, 34.1.1) and SW 2024 SP5 (32.5.0), tier 7/8 2026-11-13/14 |

## Geometry interrogation

| Member | On | Purpose | Status |
|---|---|---|---|
| `GetPoint` | IVertex, IRefPoint | A point's coordinates, in metres | Verified |
| `GetCurve` | IEdge, ISketchSegment | The underlying curve | Verified |
| `IsLine` | ICurve | Whether the curve is a line curve. Recorded before as "whether it is straight": **a straight two-pole edge held as a degree-1 B-spline read `False`** ([reading/17](entries/reading/17-read-exact-b-spline-geometry.md)), so `False` does not mean curved | Read `False` on a straight B-spline edge, SW 2026 (34.1.1), 2026-11-28; the earlier claim had no version recorded |
| `IsCircle` / `CircleParams` | ICurve | Whether it is a circle; centre (0–2), axis (3–5), radius (6), **metres**. A revolve's end edge read radius 30.000000000 mm | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p11_nose-20261103-035854` |
| `GetLength3(t0, t1)` | ICurve | Length between two parameters (from `IEdge.GetCurveParams2`): 157.0793 mm for a 32-point closed curve of radius 25 (2π·25 = 157.0796) | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `pv1_facts-20261103-034206` |
| `GetEndParams(out t0, out t1, out closed, out periodic)` | ICurve | The parameter range; through pywin32 a 5-tuple `(ok, t0, t1, closed, periodic)` | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p1_sketch_read-20261103-041058` |
| `ReverseEvaluate(x, y, z)` | ICurve | The parameter of a point on the curve; a sketch arc's ends gave its two parameters, a line's 0 and its length in metres | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p1_sketch_read-20261103-041058` |
| `Evaluate2(t, 1)` and `GetTessPts(…, start, end)` on a **sketch** curve | ICurve | Tangents for exact corner angles; points between the segment's own ends (sketch space), following an arc the way it was drawn | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p1_sketch_read-20261103-041058` |
| `GetStartVertex` / `GetEndVertex` | IEdge | An edge's ends | Verified |
| `GetSurface` | IFace2 | The underlying surface | Verified |
| `EvaluateAtPoint(x, y, z)` | ISurface | **Returned `None`** at points taken off an edge's own curve, on a face that edge bounds (GOTCHAS §140); after projecting the point onto the face with `IFace2.GetClosestPointOn`, the evaluation worked | Verified to return `None` there, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p11_nose-20261103-034016` |
| `IsPlane` | ISurface | Whether it is planar | Verified |
| `PlaneParams` | ISurface | Normal first, then a root point | Verified |
| `Transform` → `ArrayData` | IRefPlane feature | Sixteen doubles: rotation **by columns**, translation, scale | Verified |
| `ModelToSketchTransform` → `Inverse` → `ArrayData` | ISketch | Sketch space to model space | Verified |
| `Transform2` → `ArrayData` | IComponent2 | Items 9–11 are the component's translation, in metres | Verified, SW 2026 (34.0.0) |
| `GetRefAxisParams` | IRefAxis (from `GetSpecificFeature2` on a `RefAxis`) | Two points on the axis, six doubles; their difference is its direction | Verified, SW 2026 (34.0.0), run 20260915-015506 |
| `GetBody` | IFace2 | The body a face belongs to. A feature does not offer its body; a face of it does | Verified, SW 2026 SP0.0, Airfoil Converter 2026-09-22 |
| `GetArea` | IFace2 | The face's area, in **square metres**. What tells a cap that spans an end from one that spans a sliver | Verified, SW 2026 SP0.0, Airfoil Converter 2026-09-22 |
| `GetEdges` | IBody2 | The body's edges. **Comes back as an uncalled method object** through pywin32 (GOTCHAS §55) | Verified, SW 2026 SP0.0, Airfoil Converter 2026-09-22 |
| `GetCurveParams2` | IEdge | Items 0–2 the start point, 3–5 the end point, **in metres**, 6–7 the parameter range. Both ends in the plane of an end profile is what marks an end-loop edge. `GetCurve` is called first, because SolidWorks does not keep the underlying curve on the edge until asked | Verified, SW 2026 SP0.0, Airfoil Converter 2026-09-22 |
| `Identity` | ICurve | The curve type; **3005 for a spline** | Verified, SW 2026 SP0.0, Airfoil Converter 2026-09-22 |
| `Evaluate2(t, 0)` | ICurve | The point at parameter `t`, in metres, in its first three items. Used to sample two fitted splines either side of a crease | Verified, SW 2026 SP0.0, Airfoil Converter 2026-09-22 |
| `Select4(append, selectData)` | IEntity (an IEdge here) | Add an edge to the selection; `selectData` from `ISelectionMgr.CreateSelectData`, no mark needed. **The only route for an edge**, which has no name for `SelectByID2` | Verified, SW 2026 SP0.0, Airfoil Converter 2026-09-22 |
| `GetTwoAdjacentFaces2` | IEdge | The faces either side; on an open edge (one face) two items, the second `None` | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p10_boundary-20261103-032408` |
| `GetTessTriangles(True)` | IFace2 | The face's tessellation, a flat array of doubles, three per vertex, **in metres** with `True`. **Comes back as an uncalled method object** (GOTCHAS §55) | Verified, SW 2026 SP0.0, Airfoil Converter 2026-09-22 |
| `GetTessTriangles(True)`, how fine | IFace2 | A box face 2 triangles; a Ø30 × 100 mm cylinder 168 over its 3 faces, its polygon up to **0.042 mm inside** the true radius at the default resolution | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p6_bodies-20261103-041508` |
| `GetClosestPointOn(x, y, z)` | IFace2 | The nearest point of that face to a point, **metres in and out**, first three items. Per face, so a distance to a body is the minimum over its faces. Checked by measuring a point back to its own face: 0.000000 mm | Verified, SW 2026 SP0.0, Airfoil Converter 2026-09-22 |
| `GetFirstSegment` / `GetNextSegment` | IReferenceCurve (from `GetSpecificFeature2` on a `CurveInFile` or `CompositeCurve`) | The curve's edges in order: one for an imported curve, one per piece for a composite. `GetCurveParams2` on each gave its ends; a composite's pieces met end to end to 0.0 mm | Verified, SW 2026 SP0.0, Airfoil Converter 2026-09-27 |
| `GetTessPts(chordTol, lengthTol, start, end)` | ICurve | Points along the curve SolidWorks drew, **metres**, three per point; tolerances in metres (1e-7 and 1e-8 used), `start`/`end` from `GetCurveParams2`. How a drawn section was checked flat (5–9e-7 mm off its plane at six decimals) | Verified, SW 2026 SP0.0, Airfoil Converter 2026-09-27 |
| `Evaluate2(t, 2)` | ICurve | Point, first and second derivatives (and a status) in its ten doubles, **metres**; on a `CurveInFile` B-spline. Equal tangents and curvature at t = 0 and 1 are what showed a closed curve periodic | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p9_creases-20261103-040014` |
| `GetBCurveParams5(False, False, False, isClosed)` | ICurve | An `ISplineParamData`: `Periodic` (1 on a closed curve file, 0 on an open one), `Order` 4, `ControlPointsCount`; `GetKnotPoints(VARIANT byref)` leaves its array in the VARIANT | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p9_creases-20261103-040014`, `-043213` |
| `GetClosestPointOn(x, y, z)` | ICurve | Nearest point on the curve, metres, and its parameter in item 3 | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p9_creases-20261103-040014` |
| `GetSegments` / `GetSegmentCount` | IReferenceCurve | Every edge at once, one per composite piece. An array, so through pywin32 it comes back as an uncalled method (GOTCHAS §55) | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p9_creases-20261103-040239` |
| `EnableGraphicsUpdate` | IModelView (from `IModelDoc2.ActiveView`) | Set `False` around a curve reload: it did not make `ModifyDefinition` faster (14.8 s against 9.7 s); put back `True` | Set, SW 2026 SP0.0, Airfoil Converter 2026-09-23 |
| `GetRefPoint()` on the `IRefPoint` from `GetSpecificFeature2` | IRefPoint | The reference point as an `IMathPoint`; `ArrayData` gives x, y, z in **metres** | Verified, SW 2026 SP1.1 (34.1.1), 2026-12-01 |
| `IsCylinder()`, then `CylinderParams` | ISurface | Find a cut's cylindrical face and read it: `CylinderParams` gave 7 values, origin x, y, z, axis x, y, z, radius, in **metres**; for a Ø3 mm cut along Y it read radius 1.5 mm, axis (0, 1, 0), origin on the sketched centre | Verified, SW 2026 SP1.1 (34.1.1), 2026-12-01 |

## IMassProperty (from `IModelDocExtension.CreateMassProperty`)

| Member | Purpose | Status |
|---|---|---|
| `Volume` | The part's volume in **cubic metres**; matched π r² w to 16 significant figures | Verified, SW 2026 (34.0.0) |
| `CenterOfMass` | Centre of mass, three doubles in **metres**, after `ForceRebuild3`; put a revolved ring's on its axis, and told which way a twisted sweep turned | Verified, SW 2026 (34.0.0), dev runs and helical runs 2026-09-15 |
| `AddBodies(bodies)` | Would restrict the measurement to some bodies. **Reached by attribute access it answered a `bool` — it had already run, with no bodies — and then could not be called with them: `'bool' object is not callable`** (GOTCHAS §55). `IBody2.GetMassProperties` is what was used instead | Verified not to work from Python this way, SW 2026 SP0.0, Airfoil Converter 2026-09-22 |

## IMeasure (from `IModelDocExtension.CreateMeasure`)

| Member | Purpose | Status |
|---|---|---|
| `Calculate(null)` | Measure the current selection. **Invoke it with `DISPATCH_METHOD`** and a typed null dispatch; returned `True`. By attribute access it ran as a property get and answered a `bool` (recorded in the probe's source, not in a kept result; GOTCHAS §55) | Verified, SW 2026 (34.1.1) and SW 2024 SP5 (32.5.0), tier 7/8 2026-11-13/14 |
| `Distance` / `NormalDistance` | Metres; an axis to a parallel plane read the distance a global set | Verified, SW 2026 (34.1.1) and SW 2024 SP5 (32.5.0), tier 7/8 2026-11-13/14 |

## IMathUtility (from `ISldWorks.GetMathUtility`)

| Member | Purpose | Status |
|---|---|---|
| `CreateTransform(double[16])` | An `IMathTransform` from sixteen doubles, rotation by columns. **Raised `DISP_E_MEMBERNOTFOUND` through late binding** with a list or a `VT_ARRAY\|VT_R8`; worked through `Invoke(..., DISPATCH_METHOD, True, VARIANT(VT_ARRAY\|VT_R8, data))` | Verified, SW 2026 (34.0.0), dev runs 2026-09-15 |
| `CreatePoint(VARIANT(VT_ARRAY \| VT_R8, [x, y, z]))` | Make a math point to transform. Through pywin32 dynamic dispatch it **raised `com_error` -2147417851** (0x80010105, "The server threw an exception") from `__getattr__`; the `DISPATCH_METHOD` route of GOTCHAS §39 was not tried | Fails through pywin32 dynamic dispatch, SW 2024 SP5 (32.5.0), 2026-11-24 |

## IBody2 (from `IPartDoc.GetBodies2`)

| Member | Purpose | Status |
|---|---|---|
| `IPartDoc.GetBodies2(0, True)` | The part's solid bodies; `len` of it counted one body after a cut | Verified, SW 2026 (34.0.0), dev runs 2026-09-15 |
| `Select2(append, selectData)` | Select the body, at the mark set on `ISelectionMgr.CreateSelectData` | Verified at mark 1, SW 2026 (34.0.0), run 20260915-015506; at mark 256, appended, for a mirror, helical runs 2026-09-15 |
| `Name` | The body's own name, which is how `SelectByID2` picks it as a `"SURFACEBODY"` | Verified, SW 2026 SP0.0, Airfoil Converter 2026-09-22 |
| `GetFeatures` | The features that made the body: one each for three extrusions, both bodies of a two-region extrusion naming it ([reading/19](entries/reading/19-bodies-of-a-feature-and-their-tessellation.md)) | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p6_bodies-20261103-041508` |
| `Name` of a body from a multi-body feature | `<feature>[1]`, `<feature>[2]` | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `p6_bodies-20261103-041508` |
| `GetMassProperties(1.0)` | Twelve doubles; **item 3 is the volume, in cubic metres**. The route to one body's volume, where `IMassProperty.AddBodies` could not be called. Item 4 read once as an area in square metres; the rest were not identified | Verified for item 3, SW 2026 SP0.0, Airfoil Converter 2026-09-22 |
| `Select2(append, 0)` and `Select2(append, null)` | **Both raised on a sheet body**: `TypeError: The Python instance can not be converted to a COM object`. A real `SelectData` (which is what made the row above work on a solid body) was **not** retried here; the route taken instead was `SelectByID2` on the body's `Name` as a `"SURFACEBODY"`. `IBody2` has no `Select4` at all | Verified not to work with those two arguments, SW 2026 SP0.0, Airfoil Converter 2026-09-22 |
| `MaterialPropertyValues2` (read) | The body's own nine appearance values. **`None`** on all nine bodies of a part whose only appearance was on the part as a whole | Verified, SW 2024 (32.5.0), 2026-10-01 |
| `Visible` (read) | `True` on solid bodies, `False` on a hidden sheet body | Verified, SW 2024 (32.5.0), 2026-10-01 |
| `Copy2(true)` | A temporary copy of a sheet body that keeps its user face IDs (`PreserveFaceIDs`), used as the body for `CreateFeatureFromBody3` and `SetBody2` | Verified, SW 2026 SP1.1 (34.1.1), 2026-12-01 |

## IRenderMaterial (from `IModelDocExtension.GetRenderMaterials2`)

| Member | Purpose | Status |
|---|---|---|
| `FileName` | The `.p2m` the appearance came from, a full path under the install's `data\graphics\materials` | Verified, SW 2024 (32.5.0), 2026-10-01 |
| `Specular`, `Reflectivity`, `Transparency` | Read as doubles: 0.5, 0.15000000596046448, 0.75 on a `color.p2m` | Verified, SW 2024 (32.5.0), 2026-10-01 |
| `GetEntitiesCount` | Read 1 for an appearance applied to the whole part | Verified, SW 2024 (32.5.0), 2026-10-01 |
| `GetMaterialIds(out id1, out id2)` | The two IDs `DeleteDisplayStateSpecificRenderMaterial` wants, through two `VT_BYREF \| VT_I4` variants: gave 11 and 0 | Verified, SW 2024 (32.5.0), 2026-10-01 |
| `MaterialID` | Read `1` on the same appearance. What it identifies is not known; it was not used | Read, SW 2024 (32.5.0), 2026-10-01 |

## IModelView (from `IModelDoc2.ActiveView`)

| Member | Purpose | Status |
|---|---|---|
| `DisplayMode` (read) | The view's display style as `swViewDisplayMode_e`. Read `5`, `swViewDisplayMode_ShadedWithEdges` | Verified, SW 2024 (32.5.0), 2026-10-01 |
| `DisplayZebraStripes` (put, get) | Zebra stripes on a part's view, through late binding; read back True | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `pz_capture-20261103-032233` |
| `Orientation3` → `ArrayData` | The view's orientation; after `ShowNamedView2("*Front", 1)` its rotation was the identity | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `pv1_facts-20261103-034206` |
| `IModelDoc2.SaveBMP(path, 0, 0)` | The graphics window as drawn, zebra stripes included; returned `True` (GOTCHAS §144) | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `pz_capture-20261103-032233` |
| `IModelDocExtension.SaveAs(path.png, 0, 3, null, out, out)` on a **part** | Returned `True` and wrote the model shaded, **without** the zebra stripes on screen (GOTCHAS §144) | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `pz_capture-20261103-032233` |
| `IModelDocExtension.SetUserPreferenceToggle(198, 0, True)` | `swViewDisplayHideAllTypes`: hides curves, planes and sketches for a clean picture; set back after | Verified, SW 2026 (34.0.0), Plane-Builder probes 2026-11-03, `pz_capture-20261103-032233` |

## IDimension / IDisplayDimension

| Member | Purpose | Status |
|---|---|---|
| `Dimension` | The `IDimension` behind a display dimension | Unverified |
| `GetDimension2(0)` | The `IDimension` behind a display dimension | Verified, SW 2026 (34.0.0) |
| `Dimension.Name` | Rename it, e.g. `"D1"`. Read back after setting | Verified, SW 2026 (34.0.0), through `GetDimension2` |
| `Dimension.SystemValue` | Set the value in **metres**, or radians for an angle. A circle's measures its diameter, an arc's its radius | Verified, SW 2026 (34.0.0), through `GetDimension2` |
| `FullName` | `Name@Owner@Document`, e.g. `'Width@Blank@Part233.Part'` | Verified, SW 2026 (34.0.0) |

## IAssemblyDoc (an assembly's document, late-bound)

| Member | Purpose | Status |
|---|---|---|
| `AddComponent5(path, 0, "", False, "", x, y, z)` | Insert a saved, open part; position in metres; returns the component | Verified, SW 2026 (34.0.0) |
| `AddMate5(type, 2, flip, d, d, d, 1, 1, a, a, a, False, False, 0, out long)` | Mate the two entities at mark 1; returned the mate, not a tuple. An angle mate's `D1` (radians) linked to a global was accepted. Also an angle between two axes (`MatePlanarAngleDim`), and a point's distance from a plane, **measured along the plane's normal**: `flip` `True` for a point on the negative side (GOTCHAS §42) | Verified, SW 2026 (34.0.0); axes and flip, dev runs 2026-09-15 |
| `FixComponent()` | Fix the selected component; returns `None`. A free component's `IsFixed` went `False` → `True`. **Call it with parentheses**: reached by attribute access it came back as a Python `method` and never ran | Verified, SW 2026 (34.0.0), rerun 20260914-183429 |
| `AddMate5(0, 2, False, 0, …)` / `AddMate5(5, 2, False, d, d, d, …)` on 2024 | Coincident and distance mates. The out code read **1** when the mate solved and **5** when the assembly came out over-defined, with mates then at `GetErrorCode2` 51 (GOTCHAS §83) | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `GetExplodedViewNames2(config)` | The exploded views in a configuration, e.g. `Exploded View1` | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `ShowExploded2(True, name)` | Show that exploded view; returned `True` | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `AddMate5(10, 2, flip, 0, 0, 0, zFirst, zSecond, 0, 0, 0, False, False, 0, out)` | Gear mate between the two selected axes (or faces). The ratio's **numerator argument goes with the first selection**; `IGearMateFeatureData` reads it back reversed. `Flip` False was right for external pairs and a pinion in a plain annulus on both versions; for a toothed ring gear the `Flip` needed was opposite on 2026 and 2024 (GOTCHAS §105; spur, helical and herringbone rings tried): read the mate back. External pairs took `Flip` False in every shaft sense tried. The alignment argument is ignored (GOTCHAS §96) | Verified, SW 2026 (34.0.0, 34.1.1) and SW 2024 SP5 (32.5.0), tier 7/8 2026-11-13/14 |
| `AddMate5(16, 2, False, 0, 0, 0, 1, 1, 0, 0, 0, False, False, 0, out)` | Lock mate between two whole components selected with `IComponent2.Select4(append, data, False)`, `data.Mark = 1`. Held a compound gear's angle through drives | Verified, SW 2026 (34.0.0, 34.1.1) and SW 2024 SP5 (32.5.0), tier 7/8 2026-11-13/14 |
| `AddMate5(1, …)` between two reference axes | **Refused**: returned `None`, status 0 `swAddMateError_ErrorUknown` (GOTCHAS §94). `AddMate5(0, 2, …)` (coincident) between the same axes held | Verified, SW 2026 (34.0.0, 34.1.1) and SW 2024 SP5 (32.5.0), tier 7/8 2026-11-13/14 |
| `AddMate5(1, 2, False, …)` between a gear reference axis and a selected shaft's cylindrical face | Mount a gear on an existing cylindrical face with rotation unlocked. Select the occurrence's axis and the recovered assembly-context face at mark 1. Return status 1 and mate error code 0 on both posts. | Verified in C# on SolidWorks 2026 SP0 (34.0.0) |
| `AddMate5` status on 2026 | 1 solved; 0 refused; **5 over-defined, the mate made anyway** (as on 2024) | Verified, SW 2026 (34.0.0, 34.1.1) and SW 2024 SP5 (32.5.0), tier 7/8 2026-11-13/14 |
| `UnfixComponent()` | Unfix the selected component; `IsFixed` read `False`; the component did not move. **Call it with parentheses** | Verified, SW 2026 (34.0.0, 34.1.1) and SW 2024 SP5 (32.5.0), tier 7/8 2026-11-13/14 |
| `GetComponentByName(name)` after `AddConfiguration2` or `ShowConfiguration2` | The way to a working handle again: `Transform2`, `IsFixed`, `GetModelDoc2` and `Name2` answered correctly, where held handles did not (GOTCHAS §108). On 2026, in two of four runs, a fresh handle once answered `GetModelDoc2` None and once `Name2` `""`; select by names already held ([assemblies/13](entries/assemblies/13-assembly-configurations-from-code.md)) | Verified, SW 2026 (34.1.1) and SW 2024 SP5 (32.5.0), configurations probe 2026-11-14 |
| `GetComponentByName(name)` | A component by its `Name2`, after a reopen | Verified, SW 2026 (34.0.0, 34.1.1) and SW 2024 SP5 (32.5.0), tier 7/8 2026-11-13/14 |
| `AddComponent5(path, …)` of a part that is **not open** | Returned `None`, no error, no component; the same part opened by `OpenDoc6` first went in (GOTCHAS §99) | Verified, SW 2026 (34.0.0, 34.1.1) and SW 2024 SP5 (32.5.0), tier 7/8 2026-11-13/14 |
| `AddMate5(0, 2, False, …)` between `Point1@Origin@<component>@<assembly>` and `Point1@Origin` | A plain coincident (`IMate2.Type` 0), not a coordinate-system mate; held the position and left the rotations ([assemblies/16](entries/assemblies/16-free-a-rotation-without-moving-anything.md)) | Verified, SW 2024 (32.5.0), 2026-11-16 |
| `AddMate5(6, 2, False, 0, 0, 0, 1, 1, a, a, a, …)` at the angle two planes already make | Moved nothing and held the relation; used both as a key and as a temporary drive whose value `SetSystemValue3` then changed ([assemblies/17](entries/assemblies/17-turn-a-mechanism-with-a-temporary-drive.md)). Between parts of two flexible sub-assemblies it moved parts or left errors 51 | Verified, SW 2024 (32.5.0), 2026-11-16 |
| `AddMate5(5, 2, flip, d, d, d, …)` plane to plane | `Flip` `True` put the component at +55.5 mm where `False` put it at −55.5 mm; read `Transform2` back ([assemblies/02](entries/assemblies/02-mates-from-code.md#which-side-a-distance-mate-lands-read-it-back)) | Verified, SW 2024 (32.5.0), 2026-11-16 |

## IComponent2

| Member | Purpose | Status |
|---|---|---|
| `Name2` | Component name, `<file stem>-1` | Verified, SW 2026 (34.0.0) |
| `IsFixed` | `True` for the first component straight after insertion | Verified, SW 2026 (34.0.0) |
| `Select4(False, null, False)` | Select the component | Verified, SW 2026 (34.0.0) |
| `Transform2` | Its placement; see Geometry interrogation | Verified, SW 2026 (34.0.0) |
| `Transform2` / `IsFixed` on a handle held across `AddConfiguration2` or `ShowConfiguration2` | **None** and **False**, a fixed part's included, with no error (GOTCHAS §108) | Verified, SW 2026 (34.1.1) and SW 2024 SP5 (32.5.0), configurations probe 2026-11-14 |
| `Transform2 = transform` (put) with several configurations | Held in the **active configuration only**: a component with no gear mate, turned by a put and a top-only rebuild, kept its own turn in each configuration, through a save and reopen (a second, whose gear mate was on in the other configuration, is consistent with this, not proof). Qualifies GOTCHAS §83; not tried: a drag instead of a put; a full rebuild (`ForceRebuild3(False)`) after a show; a put on a component whose gear mate is on in every configuration; a component free to slide as well as turn ([assemblies/13](entries/assemblies/13-assembly-configurations-from-code.md)) | Verified, SW 2026 (34.1.1) and SW 2024 SP5 (32.5.0), configurations probe 2026-11-14 |
| `FeatureByName(name)` | A feature of the component, to select for a mate. Called; whether its result or the `SelectByID2` fallback made the selection was not recorded | Partly verified, SW 2026 (34.0.0) |
| `Transform2 = transform` (put) | Set the component's whole frame from an `IMathTransform`; returned `None`, read back to 2.22e-16 and 0 mm | Verified, SW 2026 (34.0.0), dev runs 2026-09-15 |
| `GetModelDoc2` | The component's part, to read its origin feature's name | Verified, SW 2026 (34.0.0), dev runs 2026-09-15 |
| `GetConstrainedStatus` | 2 under-defined, 3 fully defined, **4 over-defined (observed)**. Read through a helper that calls it if a method comes back | Verified, SW 2026 (34.0.0, 34.1.1) and SW 2024 SP5 (32.5.0), tier 7/8 2026-11-13/14 |
| `Select4(append, data, False)` with `CreateSelectData`, `Mark = 1` | Select a whole component at mark 1, for a lock mate | Verified, SW 2026 (34.0.0, 34.1.1) and SW 2024 SP5 (32.5.0), tier 7/8 2026-11-13/14 |
| `GetSuppression2` | Read 2 (`swComponentFullyResolved`) on every component of an assembly just reopened | Verified, SW 2026 (34.0.0, 34.1.1) and SW 2024 SP5 (32.5.0), tier 7/8 2026-11-13/14 |
| `GetSuppression2` after a forced lightweight open | 1 (`swComponentLightweight`) on every component after the open and still after `FeatureByName` found an axis; 2 after the train's first drive (transforms read, a global set, a top-only rebuild, transforms read again; which call resolved them not separated). A plain `OpenDoc6` read 2. Only 2 was seen for a resolved component | Verified, SW 2026 (34.1.1) and SW 2024 SP5 (32.5.0), tier 7/8 2026-11-13/14 |
| `Transform2 = transform` (put) on a **fixed** component | Moved it without unfixing it; the frame survived a save and reopen. On a gear of a mated train, turned that gear alone, a lock partner included (GOTCHAS §98) | Verified, SW 2026 (34.0.0, 34.1.1) and SW 2024 SP5 (32.5.0), tier 7/8 2026-11-13/14 |
| `SetTransformAndSolve2(transform)` | First listed by the probe as a fallback and never reached; since reached: returned `True` and turned a gear of a mated train alone, its gear-mate partners not following | Verified, SW 2026 (34.0.0, 34.1.1) and SW 2024 SP5 (32.5.0), tier 7/8 2026-11-13/14 |
| `GetCorresponding(partFeature)` | First listed as a fallback and never reached; since reached: on a part's `Gear Axis` feature it gave the assembly-context object, and `Select4(append, data)` on that (interface not checked; `data.Mark = 1`) selected the axis for a mate | Verified, SW 2026 (34.0.0, 34.1.1) and SW 2024 SP5 (32.5.0), tier 7/8 2026-11-13/14 |
| `ReferencedConfiguration = name` (put) | The part configuration this component uses **in the active assembly configuration**; gives an in-context part its own geometry per assembly configuration ([assemblies/14](entries/assemblies/14-in-context-part-across-configurations.md)) | Verified, SW 2024 SP5 (32.5.0), 2026-11-15 |
| `SetSuppression2(0)` | Suppress in the active configuration only; returned 2 ([assemblies/07](entries/assemblies/07-configurations-that-hold-different-positions.md#components-suppressed-in-one-configuration-only)) | Verified, SW 2024 SP5 (32.5.0), 2026-11-15 |
| `GetBodies2(0)` | The component's solid bodies; empty for an in-context part whose sweep had silently produced nothing | Verified, SW 2024 SP5 (32.5.0), 2026-11-15 |
| `Solving` (read; put by assignment) | `swComponentSolvingOption_e`: 0 rigid, 1 flexible. `sldworks.tlb` (2024) lists only a get, but `c.Solving = 0` then `= 1` read back and changed the solve; the toggle cleared a stuck warning and re-solved the sub-assembly's parts ([assemblies/18](entries/assemblies/18-flexible-sub-assemblies.md)) | Verified, SW 2024 (32.5.0), 2026-11-16 |
| `FirstFeature` on a sub-assembly component | Its `MateGroup` walks like a document's; `GetErrorCode2` there read the mates as the top assembly solves them, which differed from the sub-assembly's own document | Verified, SW 2024 (32.5.0), 2026-11-16 |
| `Transform2` put on a nested component (from `GetRootComponent3(True)` and `GetChildren`) | Put a flexible sub-assembly's parts back where a re-solve had moved them | Verified, SW 2024 (32.5.0), 2026-11-16 |

## IDragOperator (from `IAssemblyDoc.GetDragOperator`)

| Member | Purpose | Status |
|---|---|---|
| `IAssemblyDoc.GetDragOperator` | A drag operator for the assembly; reached by attribute access through `call` | Verified, SW 2024 SP5 (32.5.0), 2026-10-06 |
| `AddComponent(component, False)` | The component to drag | Verified, SW 2024 SP5 (32.5.0), 2026-10-06 |
| `TransformType = 0`, `UseAbsoluteTransform = False` | The one recipe run: each `Drag` takes a **relative** transform. Other values never run | Verified for these values only, SW 2024 SP5 (32.5.0), 2026-10-06 |
| `BeginDrag` / `Drag(xform)` / `EndDrag` | Drag in steps; `Drag` returned `True` each step. A free component turned the full amount, a fixed one 0°, and gear mates carried the motion (GOTCHAS §73). Dragging a driving gear did **not** turn its driven gear; open ([assemblies/05](entries/assemblies/05-test-motion-with-the-drag-operator.md)) | Partly verified, SW 2024 SP5 (32.5.0), 2026-10-06 |
| `DragMode`, `DragAsUI`, `TransformType = 1 / 2` | First listed as never run. Since run on a mated gear train: `DragAsUI` returned `True`; `DragMode` read 3 and was set to 0, 1 and 2, `TransformType` to 1 and 2, each read back as set. **No setting made the gear mates carry the drag** ([assemblies/05](entries/assemblies/05-test-motion-with-the-drag-operator.md#a-third-assembly-a-mated-gear-train-on-2026-and-2024)) | Verified, SW 2026 (34.0.0, 34.1.1) and SW 2024 SP5 (32.5.0), tier 7/8 2026-11-13/14 |
| `BeginDrag` / `Drag(xform)` / `EndDrag`, the recipe above, on a gear train | Repeated call for call on a train held by axis-coincident mates, its driving mates suppressed, 10° per case: only the dragged gear turned, whether the output (1, 10 or 30 steps), the input or a locked compound gear; every `Drag` `True`, no mate error. Not varied against the entry's success: the mate kind (concentric to sketch points there), an internal mesh, a 30° drag (GOTCHAS §101) | Verified not to carry through gear or lock mates on that train, Verified, SW 2026 (34.1.1) and SW 2024 SP5 (32.5.0), tier 7/8 2026-11-13/14 |
| `CollisionDetectionEnabled = False`, `DynamicClearanceEnabled = False`, `TransformType` 0–2, `DragMode` 0–2, two `Drag` calls of 5° | On a bevel differential: carried through its gear mates, but turned 1.12° (0.88° with a lock) where 10° was asked, and left warnings 51. On a planetary: every one of nine combinations turned the dragged part exactly 10° and nothing else ([assemblies/05](entries/assemblies/05-test-motion-with-the-drag-operator.md#a-bevel-differential-and-a-planetary-on-2024)) | Verified, SW 2024 (32.5.0), 2026-11-16 |

## IMate2 (from `IFeature.GetSpecificFeature2` on a mate)

| Member | Purpose | Status |
|---|---|---|
| `Type` | `swMateType_e`: 0 coincident, 1 concentric, 5 distance **and** limit distance, 10 gear, 20 coordinate were seen ([assemblies/06](entries/assemblies/06-read-every-mate.md)) | Verified, SW 2024 SP5 (32.5.0), 2026-10-28 |
| `GetMateEntityCount` / `MateEntity(i)` | The entities the mate joins, as `IMateEntity2`. On a gear mate, `MateEntity(1)` owns the ratio's numerator (GOTCHAS §75) | Verified, SW 2024 SP5 (32.5.0), 2026-10-28 |
| `MaximumVariation` / `MinimumVariation` | On a limit distance mate, metres either side of its `Distance`: one side read 0 and the other the travel. Read as the range by inference from a handful of mates | Verified, SW 2024 SP5 (32.5.0), 2026-10-28 |
| `Alignment`, `Flipped` | Read as integers / `bool`; meanings not checked | Verified, SW 2024 SP5 (32.5.0), 2026-10-28 (read only) |
| `Alignment` (what it read) | Axis-to-axis coincident mates made with closest (2): 0 on a +Z shaft, 1 on a −Z shaft. Gear mates: 2 whatever was passed | Verified, SW 2026 (34.0.0, 34.1.1) and SW 2024 SP5 (32.5.0), tier 7/8 2026-11-13/14 |
| `MateEntity(i)` order for mates made by `AddMate5` | Gear and point-to-plane distance mates: `MateEntity(0)` was the first selection. Axis-to-axis coincident, face-to-axis concentric and point-to-plane coincident: `MateEntity(0)` was the **second** ([assemblies/06](entries/assemblies/06-read-every-mate.md)) | Verified, SW 2026 (34.1.1) and SW 2024 SP5 (32.5.0), tier 7/8 2026-11-13/14 |

## IGearMateFeatureData (from `IFeature.GetDefinition` on a `MateGearDim`)

| Member | Purpose | Status |
|---|---|---|
| `GearRatioNumerator` / `GearRatioDenominator` | The ratio as typed, as diameters in metres. The numerator belongs to `MateEntity(1)`, and neither is the picked geometry's size (GOTCHAS §75) | Verified, SW 2024 SP5 (32.5.0), 2026-10-28 |
| `Reverse` | `bool`, the mate's Reverse box. What it does to direction was not checked | Verified, SW 2024 SP5 (32.5.0), 2026-10-28 |
| `GearRatioNumerator` / `GearRatioDenominator` on a code-made mate | Read the **second** selection's count as numerator. Put through `GetDefinition` + `ModifyDefinition`, they had to be given in `AddMate5`'s order (first selection's count as numerator) for the new ratio to come out right | Verified, SW 2026 (34.1.1) and SW 2024 SP5 (32.5.0), tier 7/8 2026-11-13/14 |
| `AccessSelections` | Not there: raised `AttributeError` (`<unknown>.AccessSelections`); `ModifyDefinition` worked without it | Verified absent, Verified, SW 2026 (34.1.1) and SW 2024 SP5 (32.5.0), tier 7/8 2026-11-13/14 |
| `Reverse` (what it read) | In the 15 meshing pairs mated by their axes, `Flip` inverted once when the shafts pointed opposite ways and once for a ring; the 3 face-mated pairs fitted too. Not the pair mated by one axis and one face, nor a pinion moved clear of its ring along the axis, nor one placed outside its ring | Verified, SW 2026 (34.1.1) and SW 2024 SP5 (32.5.0), tier 7/8 2026-11-13/14 |
| `Reverse` with the two `IMateEntity2.EntityParams` directions (items 3–5) | The made gear mate turns its gears as they mesh exactly when `(Reverse == the directions point the same way) == internal`; agreed with the measured turn in 52 of 52 mates on each version, toothed rings included (GOTCHAS §105). Agreed again, 13 gear mates on 3 trains per version, straight after `AddMate5`, after a top-only rebuild, after a remake, after a save and reopen, and under `CommandInProgress` (wrong-to-right remake under it on 2026 only), on further helical, herringbone and shifted-pinion rings, and on 2024-saved trains opened in 2026 (that direction only). The reads (`GetDefinition`, `GetSpecificFeature2`, `MateEntity`, `EntityParams`) changed no document's `GetSaveFlag`. A whole-application run then remade a ring mate after a pinion move and a tooth change (read back wrong, remade with the other `Flip`) and the ring turned right at the new ratio on both versions, also after a save and reopen; on 2024 the `Flip` that ring needed had changed after the move (cause not separated) | Verified, SW 2026 (34.1.1) and SW 2024 SP5 (32.5.0), runs 20261114-133014 and 20261114-135104; follow-up runs 20261114-151013 (2024), 20261114-162034 and 20261114-162546 (2026); whole-application run 2026-11-14 on both, fresh sessions |
| `Reverse` on a gear mate between **non-parallel** axes | The mate turned its two components the same way about their entity directions exactly when `Reverse` was True, in all 40 turned cases (meeting axes 30°–150°, skew 60°–120°, plain cylinders, each entity along its component's own axis); the `Flip` that was right varied with the geometry. With real teeth, three meshes on both versions ([assemblies/04](entries/assemblies/04-mates-between-non-parallel-axes.md#a-gear-mate-between-axes-that-are-not-parallel), GOTCHAS §106) | Verified, SW 2026 (34.1.1), probe tier 9 run 20261114-195608; real teeth SW 2026 (34.1.1) and SW 2024 SP5 (32.5.0), 2026-11-14 |
| `Reverse` on a 1 : 1 gear mate between **collinear** axes | Read the sense the drive found on both versions; the `Flip` that turned the two together was False on 2026 and True on 2024 ([assemblies/10](entries/assemblies/10-mate-a-gear-train-that-turns.md#a-1--1-gear-mate-between-two-components-on-one-axis)) | Verified, SW 2026 (34.1.1) and SW 2024 SP5 (32.5.0), configurations probe 2026-11-14 |
| Gear mate with one axis on a turning **carrier** | The ratio held relative to the carrier (the line joining the axes), not the fixed frame; one sun–planet mate per planet plus one planet–ring mate drove a planetary with nothing over-defined ([assemblies/10](entries/assemblies/10-mate-a-gear-train-that-turns.md#a-gear-mate-whose-axis-rides-a-carrier-planetary), GOTCHAS §107) | Verified, SW 2026 (34.1.1) only, planetary probe 2026-11-14 |

## IDistanceMateFeatureData (from `IFeature.GetDefinition` on a distance mate)

| Member | Purpose | Status |
|---|---|---|
| `Distance` | Metres, on both `MateDistanceDim` and `MateLimitDistanceDim` | Verified, SW 2024 SP5 (32.5.0), 2026-10-28 |
| `MateAlignment` | Read **7602281** on a plain distance mate whose `IMate2.Alignment` read 2; do not trust it there | Verified, SW 2024 SP5 (32.5.0), 2026-10-28 (value suspect) |
| `MaximumDistance` / `MinimumDistance` | Listed in the interop assembly; never read | Unverified |

## IConcentricMateFeatureData (from `IFeature.GetDefinition` on a `MateConcentric`)

| Member | Purpose | Status |
|---|---|---|
| `LockRotation` (property get) | Whether the concentric's Lock rotation box is set. `True` holds the part's spin about the axis, and nothing else about the mate shows it; a mate that asks for the current position is then refused as over-defined (GOTCHAS §117) | Verified, SW 2024 SP5 (32.5.0), 2026-11-26, pywin32 dynamic dispatch |

## IMateEntity2 (from `IMate2.MateEntity(i)`)

| Member | Purpose | Status |
|---|---|---|
| `ReferenceComponent` | The component the entity is on; `None` for the assembly's own | Verified, SW 2024 SP5 (32.5.0), 2026-10-06 |
| `ReferenceType2` | 1 edge, 2 face, 24 sketch point were seen. Also 11 (`swSelSKETCHPOINTS`, the assembly's own origin) and 25 (`swSelEXTSKETCHPOINTS`, a sub-assembly's) on coordinate mates; values are `swSelectType_e` ([assemblies/06](entries/assemblies/06-read-every-mate.md)) | Verified, SW 2024 SP5 (32.5.0), 2026-10-06 and 2026-10-28 |
| `EntityParams` | In **assembly** coordinates, metres: items 0–2 a point on the axis, 3–5 the direction, 6 the radius (0 for a sketch point). Matched `CylinderParams` of the same face carried through the component's `Transform2` | Verified, SW 2024 SP5 (32.5.0), 2026-10-06 |
| `Reference` | The entity itself; an existing concentric mate's face, then selected with `IFace2.Select4(True, data)` at mark 1 for a gear mate | Verified, SW 2024 (32.5.0), 2026-11-16 |
| `ReferenceComponent.Name2` for a part inside a sub-assembly | The path, `Sub-1/Part-1` | Verified, SW 2024 (32.5.0), 2026-11-16 |

## IInterferenceDetectionMgr (from `IAssemblyDoc.InterferenceDetectionManager`)

| Member | Purpose | Status |
|---|---|---|
| `IAssemblyDoc.InterferenceDetectionManager` | The manager, a property get | Verified, SW 2026 (34.0.0), dev runs 2026-09-15 |
| `TreatCoincidenceAsInterference`, `TreatSubAssembliesAsComponents`, `IncludeMultibodyPartInterferences`, `MakeInterferingPartsTransparent`, `CreateFastenersFolder`, `IgnoreHiddenBodies`, `ShowIgnoredInterferences`, `UseTransform` | Options, each put before counting (False, True, True, False, False, True, False, False); each put returned `None`. Their effects were not varied | Put verified, SW 2026 (34.0.0), dev runs 2026-09-15 |
| `GetInterferenceCount` | How many interferences. **A property get** under late binding, despite the name | Verified, SW 2026 (34.0.0), dev runs 2026-09-15 |
| `GetInterferences` | The interferences, a tuple. **A property get** | Verified, SW 2026 (34.0.0), dev runs 2026-09-15 |
| `Done` | Release the manager. **A method**: call `manager.Done()`; attribute access fetches it without running it | Verified, SW 2026 (34.0.0), dev runs 2026-09-15 |
| `IInterference.Volume` | The interference's volume in **cubic metres**, a property get; matched a lens of two circles to 1e-3 | Verified, SW 2026 (34.0.0), dev runs 2026-09-15 |
| `IInterference.Components` | The two components an interference is between, a tuple of `IComponent2`, by attribute access ([assemblies/03](entries/assemblies/03-interference-detection.md#which-components-an-interference-is-between-in-each-configuration)) | Verified, SW 2024 (32.5.0), 2026-11-16 |

## IDrawingDoc (a drawing, late-bound)

| Member | Purpose | Status |
|---|---|---|
| `ISldWorks.NewDocument(template.drwdot, 0, 0, 0)` | A drawing from a template; the template's sheet and format kept | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `Create3rdAngleViews2(modelPath)` | Front, top and right views of a saved model; `True`, view `Type` 7, 4, 4 | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `CreateDrawViewFromModelView3(path, "*Front", x, y, 0)` | One named model view at a sheet point, metres. **The first one rescales the sheet** (GOTCHAS §77) | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `CreateUnfoldedViewAt3(x, y, 0, False)` | A projected view of the **selected** view toward the point; follows the sheet's projection angle | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `GetFirstView` / `IView.GetNextView` | The sheet first (`Type` 1), then the views | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `GetCurrentSheet` | The `ISheet` | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `EditTemplate` / `EditSheet` | Into and out of the sheet format, to change title-block notes; `EditSheet` before `InsertNote` makes a sheet note (GOTCHAS §79) | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `CreateAutoBalloonOptions` / `AutoBalloon5(options)` | Balloon the selected view; returns the balloon notes. **Skips parts with no visible edge** (GOTCHAS §81) | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `InsertCenterMark3(2, False, False)` | A centre mark on the selected circular edge; the mark, or `None` | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `InsertCenterLine2` | A centre line on the selected cylindrical face's axis | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `IModelDoc2.InsertNote(text)` | A note, `"\n"` for line breaks. **Goes into the active view** (GOTCHAS §79) | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `IModelDoc2.UnblankSketch` | Show the selected sketch; returns nothing, so call it ([drawings/07](entries/drawings/07-explode-lines-in-a-drawing-view.md)) | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `IModelDoc2.EditDelete` | Delete the selection: notes, dimensions, centre marks, an alternate position view | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |

## ISheet (from `IDrawingDoc.GetCurrentSheet`)

| Member | Purpose | Status |
|---|---|---|
| `GetProperties2` | Item 2 and 3 the scale, 4 first-angle (`False` = third angle), 5 and 6 the size in metres | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `SetScale(num, den, False, False)` | Set the sheet scale. Call it again after the first model view | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `GetTemplateName` | The sheet format file | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |

## IView (a drawing view)

| Member | Purpose | Status |
|---|---|---|
| `GetName2`, `Type`, `ScaleDecimal` | Name (`Drawing ViewN`, `Alternate PositionN`), type (1 sheet, 4 projected, 7 standard base, 10 alternate position were seen), scale | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `UseSheetScale = True` | Follow the sheet's scale | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `GetOutline` / `Position` (get and put) | Outline `[xmin, ymin, xmax, ymax]` and position `[x, y]`, sheet metres. `Position` is the outline's centre, not the model's (GOTCHAS §86) | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `ModelToViewTransform` | `ArrayData` items 9 and 10: the sheet position of the model origin, metres. Aligns two views by model | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `SetDisplayMode4(False, 1, False, True, False)` | Hidden lines drawn dashed. Only these values run | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `ReferencedConfiguration` (get and put) | The view's configuration. **The view can draw another configuration's pose** (GOTCHAS §82) | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `InsertAlternateView(config)` | On the selected base view: an `Alternate PositionN` view in phantom lines, `Type` 10 ([drawings/06](entries/drawings/06-alternate-position-views.md)) | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `ShowExploded(True)` / `IsExploded` | Show the assembly's exploded state in the view; `True` / `True` | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `InsertBomTable5(False, x, y, 2, 2, "", template, False, 0, False, False)` | A top-level BOM placed by its top-right corner. **Empty until `SetConfigurations`** (GOTCHAS §78) | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `GetTableAnnotations` | Tables on the sheet (`Type` 2 = BOM); a property get | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `GetVisibleEntities2(null, 1)` / `(null, 3)` | The view's visible edges / faces | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `SelectEntity(entity, False)` | Select an edge or face of the view, for a centre mark or line | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `GetFirstNote` / `INote.GetNext`, `GetNotes` | The view's notes (balloons included) | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `GetFirstDisplayDimension5` / `IDisplayDimension.GetNext5` | The view's dimensions | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `GetFirstCenterMark` / `ICenterMark.GetNext` | The view's centre marks | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `RootDrawingComponent` | Its `Name` is the root component with instance suffix, for selecting through the view | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `Angle` (get and put) | View rotation, radians; takes effect after `EditRebuild3`. The outline becomes the rotated bounding box ([drawings/01](entries/drawings/01-new-drawing-and-place-views.md)) | Verified, SW 2024 SP5 (32.5.0), 2026-11-09 |
| `UseSheetScale = False` then `ScaleDecimal = 5` | One view at its own scale; its sections inherit it | Verified, SW 2024 SP5 (32.5.0), 2026-11-09 |
| `GetXform` | `[x, y, scale]` in sheet metres (three items seen); with `Angle`, converts sheet points to the view's sketch coordinates (GOTCHAS §87) | Verified, SW 2024 SP5 (32.5.0), 2026-11-09 |
| `GetVisibleComponents` | Components with something visible in the view; names prefixed `Root-N/` | Verified, SW 2024 SP5 (32.5.0), 2026-11-09 |
| `GetVisibleEntities2(component, 1)` | That component's visible edges | Verified, SW 2024 SP5 (32.5.0), 2026-11-09 |
| `GetVisibleEntities2(null, 4)` | Silhouette edges: returned, but **no member usable through late binding** (GOTCHAS §89) | Verified not to work, SW 2024 SP5 (32.5.0), 2026-11-09 |
| `GetSection` | The section view's `IDrSection`; a property get | Verified, SW 2024 SP5 (32.5.0), 2026-11-15 |
| `IDrSection.SetExcludedComponents(components)` through `Invoke` (`DISPATCH_METHOD`) | Draw those components whole and unhatched; returned `True`. Late binding presents it as a property (GOTCHAS §111) | Verified, SW 2024 SP5 (32.5.0), 2026-11-15 |
| `IDrSection.GetExcludedComponents` | The excluded components, read back | Verified, SW 2024 SP5 (32.5.0), 2026-11-15 |

## INote, IAnnotation and ICenterMark (drawing annotations)

| Member | Purpose | Status |
|---|---|---|
| `INote.GetText` / `SetText(text)` | Read (line breaks as `"\r\n"`) and replace a note's text, title-block notes included | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `INote.GetName` | `DetailItemNN`, for `SelectByID2` | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `INote.GetExtent` / `GetTextPoint2` | Its box `[xmin, ymin, z, xmax, ymax, z]` / text point, sheet metres | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `INote.IsBomBalloon` | `True` for a BOM balloon; its text is the item number | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `IAnnotation.SetPosition2(x, y, 0)` / `GetPosition` | Move a note or balloon, sheet metres (top-left for a note) | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `IAnnotation.GetLeaderCount` | 1 for a note with a leader, 0 without | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `IAnnotation.Select3(True, null)` | **Selected nothing that `EditDelete` removed**, on nine balloons (GOTCHAS §80) | Verified not to work, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `ICenterMark.GetPosition(0)` | Its centre in **model** metres, not sheet | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `ICenterMark.Select(True, null)` | Select it; `EditDelete` then removed it | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |

## IDisplayDimension and IDimensionTolerance (on a drawing)

| Member | Purpose | Status |
|---|---|---|
| `GetDimension2(0)` → `IDimension.SystemValue` | The value, metres | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `IDimension.Tolerance.Type` | 2 bilateral, 4 symmetric, 8 fit with tolerance were seen, each matching what the sheet showed | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `IDimensionTolerance.GetHoleFitValue` / `GetShaftFitValue` | `'H9'`, `'h6'`, `''` for the side not set | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `IDimensionTolerance.GetMaxValue` / `GetMinValue` | ± and +/− tolerance limits, metres | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `ShowParenthesis` | `True` on a reference dimension | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `GetText(1)` / `GetText(2)` | Prefix / suffix (`'2X <MOD-DIAM>'`, `' THRU'`) | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `SetText(1, text)` | Replace the prefix; read back | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `SetPrecision3(primary, dual, tol, dualTol)` | Decimal places, `-1` to leave a field; returned 0 and the display changed | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `Type2` | 6 on a diameter dimension SolidWorks put on an arc | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `IDimensionTolerance.Type = 4` then `SetValues(min, max)` | Symmetric tolerance, metres; displayed `32.54 ±0.05` ([drawings/09](entries/drawings/09-add-dimensions-and-tolerances.md)) | Verified, SW 2024 SP5 (32.5.0), 2026-11-09 |
| `IDimensionTolerance.Type = 8` then `SetFitValues(hole, shaft)` | ISO fit with limits filled in by SolidWorks (H7, g6, p6 read back) | Verified, SW 2024 SP5 (32.5.0), 2026-11-09 |
| `IDimensionTolerance.SetType`; `IDisplayDimension.Diametric` | Written, never reached ([drawings/05](entries/drawings/05-read-and-tidy-dimensions.md)) | Unverified |

## IBomFeature and the table (from `IBomTableAnnotation.BomFeature`)

| Member | Purpose | Status |
|---|---|---|
| `GetConfigurationCount(visibleOnly)` | 0 visible, 1 available straight after `InsertBomTable5` | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `GetConfigurations(False, out visible)` | Names and visible flags | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `SetConfigurations(True, bool[], names[])` | Show those configurations; the table filled (GOTCHAS §78) | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `FollowAssemblyOrder2 = True` | Item numbers in tree order; balloons renumber with it | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `TableType` | 2 | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `ITableAnnotation.RowCount` / `ColumnCount` / `Text(r, c)` | Read the table | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `ITableAnnotation.Text(r, c)` put through `Invoke` (`DISPATCH_PROPERTYPUT`, r, c, value) | Write a cell. **On a BOM's linked column it writes to the part's property** (GOTCHAS §91) | Verified, SW 2024 SP5 (32.5.0), 2026-11-09 |
| `ITableAnnotation.InsertColumn2(3, index, title, 0)` | A user column after `index`; its cells are not linked | Verified, SW 2024 SP5 (32.5.0), 2026-11-09 |
| `ITableAnnotation.GetTextFormat` / `SetTextFormat(False, tf)` | Table text height via `tf.CharHeight` (metres) | Verified, SW 2024 SP5 (32.5.0), 2026-11-09 |
| `ITableAnnotation.SetColumnWidth(i, w, 0)` / `SetRowHeight(i, h, 0)` / `GetRowHeight(i)` | Metres; a row does not shrink below its text | Verified, SW 2024 SP5 (32.5.0), 2026-11-09 |
| `IConfiguration.AlternateName`, `UseAlternateNameInBOM`, `BOMPartNoSource = 8` | The BOM's PART NUMBER for that configuration | Verified, SW 2024 SP5 (32.5.0), 2026-11-09 |
| `SetConfigurations(False, bool[], allNames[])` | Show only the flagged configurations: one QTY column, and components suppressed there drop out ([drawings/02](entries/drawings/02-bom-table-and-balloons.md#a-bom-for-one-configuration-of-a-multi-configuration-assembly)) | Verified, SW 2024 SP5 (32.5.0), 2026-11-15 |

## General tables and dimensions added from code

| Member | Purpose | Status |
|---|---|---|
| `IDrawingDoc.InsertTableAnnotation2(False, x, y, 1, "", rows, cols)` | A general table, top-left at (x, y) metres ([drawings/10](entries/drawings/10-general-table.md)) | Verified, SW 2024 SP5 (32.5.0), 2026-11-09 |
| `IModelDoc2.AddDimension2(x, y, 0)` on a drawing | Dimension the selected edges, text at (x, y) sheet metres: two circles → centre distance, one circle → diameter, two parallel lines → distance ([drawings/09](entries/drawings/09-add-dimensions-and-tolerances.md)) | Verified, SW 2024 SP5 (32.5.0), 2026-11-09 |
| `IDrawingDoc.CreateSectionViewAt5(x, y, 0, label, options, excludedComponents, 0)` | A section from the selected sketch line; option 4 reverses the direction, 1 unaligned; excluded components drawn unhatched ([drawings/08](entries/drawings/08-section-views-from-code.md)). **On a four-configuration assembly on 2026-11-15 the exclusion array was ignored** (GOTCHAS §111) | Verified, SW 2024 SP5 (32.5.0), 2026-11-09; exclusion not reproduced 2026-11-15 |
| `IDrawingDoc.ActivateView(name)` + `ISketchManager.CreateLine` | The cutting line, in the view's sketch coordinates (GOTCHAS §87) | Verified, SW 2024 SP5 (32.5.0), 2026-11-09 |
| `IModelDocExtension.CreateBalloonOptions` (property-style) + `InsertBOMBalloon2(options)` | One balloon on the selected edge's component; `ShowQuantity = False` hides the quantity. `None` with a component selected instead of an edge | Verified, SW 2024 SP5 (32.5.0), 2026-11-09 |
| `IAnnotation.GetLeaderPointsAtIndex(0)` | Leader points, sheet metres; the last three are the attachment | Verified, SW 2024 SP5 (32.5.0), 2026-11-09 |

## Toolbox status and replacing a component

| Member | Purpose | Status |
|---|---|---|
| `IModelDocExtension.ToolboxPartType` (get; put through `Invoke` `DISPATCH_PROPERTYPUT`) | 0 not Toolbox, 1 standard, 2 copied; put 0 and `Save3` cleared the flag ([assemblies/09](entries/assemblies/09-keep-an-edited-toolbox-copy.md)) | Verified, SW 2024 SP5 (32.5.0), 2026-11-09 |
| `IAssemblyDoc.ReplaceComponents2(path, config, False, 1, True)` | Replace the selected component only, with the named configuration, mates re-attached | Verified, SW 2024 SP5 (32.5.0), 2026-11-09 |
| `IModelDocExtension.ToolboxPartType = 0` (plain assignment) | Also cleared the flag (1 → 0), as the `Invoke` put does | Verified, SW 2024 (32.5.0), 2026-11-16 |
| `IAssemblyDoc.ReplaceComponents2(path, config, False, 0, True)` | `0` = `swReplaceComponentsConfiguration_MatchName`: replaced a Toolbox part with a plain copy, and a stock part with an edited copy; returned `True`, mates re-attached and clean | Verified, SW 2024 (32.5.0), 2026-11-16 |

## ICustomPropertyManager (from `IModelDocExtension.CustomPropertyManager`)

| Member | Purpose | Status |
|---|---|---|
| `Add3("Description", 30, text, 2)` | Add or replace a text property; returned 0. A BOM's DESCRIPTION column showed it after the part was saved and the drawing rebuilt | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |

## Explode lines (assembly)

| Member | Purpose | Status |
|---|---|---|
| `ISketchManager.InsertExplodeLineSketch` | Open (and close) the explode-line sketch for editing. **Segments deleted inside it came back on rebuild** (GOTCHAS §84) | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `ISldWorks.RunCommand(3307, "")` | Tried to dissolve smart explode lines; returned `False`, nothing changed. The ID's meaning not established | Verified not to work, SW 2024 SP5 (32.5.0), 2026-10-30 |

## Body faces (from `IPartDoc.GetBodies2` and `IBody2.GetFaces`)

| Member | Purpose | Status |
|---|---|---|
| `IFace2.GetBox` | The face's box, metres; **a property get** (`f.GetBox()` raised `'tuple' object is not callable`) | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `ISurface.PlaneParams` | Normal (0–2), a point (3–5), metres; an axis-aligned face's offset is item `3 + axis` ([reading/15](entries/reading/15-measure-a-part-that-has-no-dimensions.md)) | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `ISurface.Identity` | 4004 and 4005 on fillet corner blends | Verified, SW 2024 SP5 (32.5.0), 2026-10-30 |
| `IBody2.GetFaces` | The body's faces: 4 on a one-solid loft (two planar ends, two lofted skin faces), through `call` ([connect/02](entries/connect/02-attach-from-python.md)) | Verified, SW 2026 (34.1.1), 2026-11-28 |
| `IFace2.GetEdges` | The face's edges: 2 on a planar loft end bounded by a section curve and a trailing-edge line, through `call` | Verified, SW 2026 (34.1.1), 2026-11-28 |
| `IFace2.GetUVBounds` | Four numbers: `[0, 1, 0, 1]` on two lofted skin faces whose knots also ran 0 to 1, so which number is which was not settled | Verified, SW 2026 (34.1.1), 2026-11-28 |
| `IFace2.FaceInSurfaceSense` | `True` on a planar loft end, `False` on both lofted skin faces | Verified, SW 2026 (34.1.1), 2026-11-28 |
| `IFace2.IsSame(other)` | Whether two face objects are the same face: picked the planar end out of each `IEdge.GetTwoAdjacentFaces2` pair, and matched each skin face to one of the body's `GetFaces` | Verified, SW 2026 (34.1.1), 2026-11-28 |
| `IFace2.SetFaceId(id)` / `IFace2.GetFaceId()` | Stamp and read a user face ID: read back at once, kept through `CreateFeatureFromBody3` and `ForceRebuild3`, copied onto the knit solid and offset surfaces made from the face, **all read 0 after a `SaveAs3` copy was reopened** (GOTCHAS §128, §129; [surfacing/05](entries/surfacing/05-replace-an-imported-body-in-place.md)) | Verified, SW 2026 SP1.1 (34.1.1), 2026-12-01 |

## Solid body tessellation for binary STL

| Member | Purpose | Status |
|---|---|---|
| `GetTessellation(null)` | Creates a tessellation object for a solid body on a loaded part, including an invisible assembly reference. | Verified, SolidWorks 2024 SP5 (32.5.0), seven loaded solid parts |
| `MatchType` and tolerance properties, `NeedVertexNormal = true`, then `Tessellate()` | Requests topology-matched facets and vertex normals. The run set chord and plane tolerance to 0.00002 m and both angle tolerances to π/36 rad. | Verified, SolidWorks 2024 SP5 (32.5.0), seven loaded solid parts |
| `GetFacetFins(i)` / `GetFinVertices(j)` / `GetVertexPoint(k)` / `GetVertexNormal(k)` with facet and vertex counts | Reads facet connectivity, metre coordinates and vertex normals for winding and binary STL encoding. | Verified, SolidWorks 2024 SP5 (32.5.0), seven loaded solid parts |

## Edges, curves and B-spline surfaces (from `IFace2.GetEdges` and `IFace2.GetSurface`)

| Member | Purpose | Status |
|---|---|---|
| `IEdge.GetTwoAdjacentFaces2` | The edge's two faces: on each edge of a planar loft end, that end and one skin face | Verified, SW 2026 (34.1.1), 2026-11-28 |
| `IEdge.EdgeInFaceSense(face)` | `False` against the planar end and `True` against the skin face, on both edges read | Verified, SW 2026 (34.1.1), 2026-11-28 |
| `IEdge.GetCurveParams3` | The edge on its curve, as an `ICurveParamData`; zero-argument, reached through `call` ([reading/17](entries/reading/17-read-exact-b-spline-geometry.md)) | Verified, SW 2026 (34.1.1), 2026-11-28 |
| `ICurveParamData.UMinValue` / `UMaxValue` | The edge's range on its curve's parameter: 0 to 1 on two spline edges, as `ICurve.GetEndParams` read | Verified, SW 2026 (34.1.1), 2026-11-28 |
| `ICurveParamData.StartPoint` / `EndPoint` | The edge's ends, three numbers each, **metres**; `StartPoint` was the curve's `Evaluate2` point at `UMinValue` | Verified, SW 2026 (34.1.1), 2026-11-28 |
| `ICurveParamData.Sense` | `True` on both edges read, each of whose `StartPoint` was its curve at `UMinValue` | Verified, SW 2026 (34.1.1), 2026-11-28 |
| `ICurveParamData.CurveType` / `CurveTag` | `CurveType` 3005 on two spline edges, as `ICurve.Identity`; `CurveTag` an integer, not interpreted | Verified, SW 2026 (34.1.1), 2026-11-28 |
| `ICurve.IsBcurve` / `IsTrimmedCurve` | `IsBcurve` `True` on both edges read, a straight two-pole (degree-1) one and a cubic; `IsTrimmedCurve` `True` on both. The straight one read `IsLine` `False` (see `IsLine` under Geometry interrogation) | Verified, SW 2026 (34.1.1), 2026-11-28 |
| `ICurve.GetEndParams(out start, out end, out isClosed, out isPeriodic)` | Returned `True`, start 0, end 1, `isClosed` and `isPeriodic` `False`, on two open spline edges; the outs as by-reference `VARIANT`s | Verified, SW 2026 (34.1.1), 2026-11-28 |
| `ICurve.GetBCurveParams5(False, False, False, isClosed)` | The curve's B-spline as SolidWorks holds it, as an `ISplineParamData`, `isClosed` from `GetEndParams`: a degree-1 curve of 2 poles and a cubic of 505, both identical to SolidWorks' own STEP of the part (knots, poles 0.0 mm) ([reading/17](entries/reading/17-read-exact-b-spline-geometry.md)) | Verified, SW 2026 (34.1.1), 2026-11-28 |
| `ISplineParamData.Dimension` / `Order` / `Periodic` / `ControlPointsCount` / `KnotPointsCount` | `Dimension` 3 (non-rational); `Order` degree + 1 (2 and 4); `Periodic` an integer, 0; `ControlPointsCount` 2 and 505; `KnotPointsCount` 4 and 509, count + order | Verified, SW 2026 (34.1.1), 2026-11-28 |
| `ISplineParamData.GetControlPoints(out points)` / `GetKnotPoints(out knots)` | Returned `True` and filled the out: the control points flat, `Dimension` numbers a point, **metres**; the full knot vector, end knots repeated | Verified, SW 2026 (34.1.1), 2026-11-28 |
| `ISurface.Parameterization2` | An `ISurfaceParameterizationData` for `GetBSurfParams3`'s `VP0`, which the help says must come from here (GOTCHAS §118); zero-argument, reached through `call`, returned an object on both lofted faces | Verified, SW 2026 (34.1.1), 2026-11-28 |
| `ISurface.GetBSurfParams3(False, False, vp0, 0.01, out sense)` | The surface's B-spline as SolidWorks holds it, as an `IBSurfParamData`; `vp0` from `Parameterization2`, `Tolerance` in metres. Two bicubic non-rational faces came back identical to SolidWorks' own STEP of the part (knots, poles 0.0 mm), about 0.012 s each; `sense` read `True`, not interpreted ([reading/17](entries/reading/17-read-exact-b-spline-geometry.md)) | Verified, SW 2026 (34.1.1), 2026-11-28 |
| `ISurface.GetBSurfParams3(False, False, Nothing, 1e-10, out sense)` | **SolidWorks ended inside the call** after 19.2 s: `0x800706BE`, "The remote procedure call failed". Confounded: `Tolerance` was also 1e-10, the part was a copy already open with unsaved changes, and the machine was reported short of memory. Take `VP0` from `Parameterization2` (GOTCHAS §118) | Observed once, SW 2026 (34.1.1), 2026-11-28 |
| `IBSurfParamData.UOrder` / `VOrder` | Orders, degree + 1: 4 and 4 on two bicubic faces | Verified, SW 2026 (34.1.1), 2026-11-28 |
| `IBSurfParamData.UKnots` / `VKnots` | The full knot vectors, end knots repeated (8 and 102, 183 and 102 values on two faces). The pole counts are `len(UKnots) - UOrder` and `len(VKnots) - VOrder` | Verified, SW 2026 (34.1.1), 2026-11-28 |
| `IBSurfParamData.ControlPointRowCount` / `ControlPointColumnCount` | **`ControlPointColumnCount` held the u pole count and `ControlPointRowCount` the v count** (4 and 98; 179 and 98), the reverse of how the help bounds `GetControlPoints` (GOTCHAS §119) | Verified, SW 2026 (34.1.1), 2026-11-28 |
| `IBSurfParamData.ControlPointDimension` | 3 on two non-rational faces; the help gives 4, with a weight, when rational (not seen) | Verified, SW 2026 (34.1.1), 2026-11-28 |
| `IBSurfParamData.UPeriodicity` / `VPeriodicity` | `False` on two open faces; a periodic surface was not tried | Verified, SW 2026 (34.1.1), 2026-11-28 |
| `IBSurfParamData.GetControlPoints(row, column)` | **One control point a call, 1-based**, three numbers, **metres**: `row` the u pole 1..n_u, `column` the v pole 1..n_v, counted from the knots. **Out of range, `(0, 0)` included, an empty array and no error** (GOTCHAS §119). 17,542 calls took 28 s | Verified, SW 2026 (34.1.1), 2026-11-28 |
| `ISurface.Evaluate(u, v, 0, 0)` | Six numbers; the first three the point at `(u, v)`, **metres**: a surface rebuilt from `GetBSurfParams3` matched it to 2.4e-13 mm. The other three were not identified | Verified, SW 2026 (34.1.1), 2026-11-28 |

## Constants used

Relations, passed to `AddConstraint` as strings:
`sgCOINCIDENT`, `sgMIDPOINT`, `sgHORIZONTAL2D`, `sgVERTICAL2D`, `sgPARALLEL`,
`sgPERPENDICULAR`, `sgTANGENT`, `sgEQUAL`, `sgCONCENTRIC`, `sgCOLINEAR`,
`sgSYMMETRIC`, `sgFIXED`. Verified by geometry on SW 2026 (34.0.0) through
`IModelDoc2.SketchAddConstraints`: `sgCOINCIDENT`, `sgHORIZONTAL2D`,
`sgTANGENT`, `sgSYMMETRIC`, `sgFIXED`, `sgVERTICAL2D`, and `sgSAMELENGTH`, which made two
circles' radii equal where **`sgEQUAL` did nothing**. See
[sketches/03](entries/sketches/03-relation-constants.md).

Dimension types (`swDimensionType_e`):
`swDistanceDim`, `swRadiusDim`, `swDiameterDim`, `swAngularDim`.

Selection type strings for `SelectByID2`: `REFERENCECURVES` for a reference
curve; `PLANE` for a reference plane by its tree name; `AXIS` for a reference
axis; `EXTSKETCHSEGMENT` for a closed sketch's line as `LineN@Sketch`;
`EXTSKETCHPOINT` for a sketch point by location, or a component's origin as
`Point1@Origin@<component>@<assembly>`; `SURFACEBODY` for a body by its own `IBody2.Name`,
which is how a knit's inputs are picked (Airfoil Converter 2026-09-22).

Selection marks that decided a feature, SW 2026: loft profiles 1 and loft
guides 2 (Airfoil Converter 2026-09-16); and on 34.0.0: revolve axis line
16; `InsertRefPlane` references 0 and 1 in order; loft sections all 1;
mates 1; circular pattern axis 1 and seed 4; sweep profile 1 and path 4;
mirror body 256 and plane 2 (body at mark 1 mirrored nothing).

Feature type names from `GetTypeName2`: `CurveInFile`, `CompositeCurve`,
`FtrFolder`, `RefPlane`. From the 2026-09-22 work: `SewRefSurface` (a knit),
`PlanarSurface` (a planar cap), `FillRefSurface` (a filled surface), and, on
the real part walked there, `Split`, `CombineBodies`, `NetBlend` and `ICE`.
Also seen on SW 2026 (34.0.0): `RefAxis`,
`ProfileFeature` (a sketch), `OriginProfileFeature`, `Extrusion`, `ICE` (a cut, **and** an
extrusion made with Merge off while another body exists, GOTCHAS §143),
`CirPattern`, `EqnFolder`, `MaterialFolder`, `MateGroup`, `MateCoincident`,
`MateDistanceDim`, `MatePlanarAngleDim`, and from the dev runs of 2026-09-15
`Revolution`, `BlendCut`, `MoveCopyBody`, from the Plane-Builder probes of
2026-11-03 `NetBlend` (a Boundary Surface) and `RevolvRefSurf` (a surface
revolve), and from the helical runs `Sweep`,
`SweepCut`, `MirrorSolid`. Mates on SW 2024 SP5 (32.5.0): `MateConcentric`,
`MateCoincident`, **`MateGearDim`** (a gear mate), `MateCoordinate`,
`MateLimitDistanceDim`, and `FtrFolder` for folder markers under `MateGroup`.
From the Plane-Builder probes of 2026-11-03 also `CombineBodies` (Combine Add),
`TrimRefSurface` (Trim Surface) and `SurfCut` (Cut With Surface).

Mates from tier 7/8 2026-11-13/14: `MateLock` (a lock mate) and `MateGearDim` on SW 2026 too.
`swMateType_e` from `swconst.tlb`: `16` lock, `1` concentric, `10` gear;
`swMateAlign_e` `0` aligned, `1` anti-aligned, `2` closest; `swAddMateError_e`
`0` `swAddMateError_ErrorUknown`, `1` no error, `5` over-defined assembly (also
`2` incorrect mate type, `3` incorrect alignment, `4` incorrect selections, `6`
incorrect gear ratios, never seen); `swFeatureError_e` `46`
`swFeatureErrorMateOverdefined`, `47` `swFeatureErrorMateIlldefined`;
`swFeatureSuppressionAction_e` `0` suppress, `1` unsuppress;
`swInConfigurationOpts_e` `1` this configuration; `swOpenDocOptions_e` `1`
silent; `swComponentFullyResolved` `2`, what `IComponent2.GetSuppression2`
read on every component after a reopen. File warnings and errors seen: `128`
`swFileLoadWarning_AlreadyOpen`, `65536` `swFileWithSameTitleAlreadyOpen`.
`IMateEntity2.ReferenceType2` also read `4` (a plane), `5` (an axis) and `0`
(a whole component, on a lock).

`swMateType_e` (read from `swconst.dll`): `0` coincident, `1` concentric,
`5` distance, `10` gear, `20` coordinate. `swSelectType_e`: `1` edges, `2`
faces, `11` sketch points, `25` external sketch points.

`swGuideCurveInfluence_e`: `0` to next guide (run, and the hand-made loft's
value), `1` to next sharp, `2` to next edge, `3` global (read only).
`swFeatureSuppressionAction_e`: `0` suppress, `1` unsuppress.
`swMoveRollbackBarTo_e`, read off this machine's `swconst.tlb` on 2026-09-22:
`1` End, `2` PreviousPosition (answers `True` and moves nothing on SW 2026),
`3` BeforeFeature, `4` AfterFeature. `swBodyType_e`: `0` solid, `1` sheet.
`swInConfigurationOpts_e`: `1` this configuration. `swSaveAsOptions_e`: `1`
silent, `2` copy. All read from `swconst.tlb` on SW 2026 by the Airfoil
Converter; only the influence `0` and the save-as options are behind a
recorded run.

Loft type names the Airfoil Converter uses to find its lofts: `Blend` (solid)
and `BlendRefSurface` (surface). They are the tool's constants; no recorded run
printed them.

`swTwistControlType_e`: `8` constant twist along path. `swRefPlaneReferenceConstraints_e`:
`8` distance, `256` its flip option, `2` perpendicular, `4` coincident. All read from
`swconst.tlb` and used in calls that ran on SW 2026 (34.0.0).

`swFeatureTreeFolderType_e` for `InsertFeatureTreeFolder2`, by observed
behaviour rather than by header: `2` wraps the selection in a new folder, `1`
makes a folder that does not contain it, `3` hands back the existing
`Surface Bodies` folder, `0` does nothing. See
[curves/11](entries/curves/11-feature-tree-folders.md).

A folder in the feature walk is two features: the folder, and a closing
sentinel after everything it holds. The sentinel is usually named
`FolderN___EndTag___` after the folder's first automatic name, but after a part
is reopened it can be `FolderN___EndTag___0`; do not match it by name
([curves/11](entries/curves/11-feature-tree-folders.md)).

Selection type numbers seen from `GetSelectedObjectType3`: 1 edge, 2 face,
3 vertex, 4 plane, 5 axis, 6 reference point, 9 sketch, 24 sketch segment,
25 sketch point; and on 2026-11-03 (Plane-Builder probes, `p11_nose-20261103-042911`,
`-043530`): 26 a reference curve picked as `REFERENCECURVES`, 51
`swSelREFEDGES` for a **sheet** body's edge, 1 for a solid body's edge.

Boundary Surface constants, from the 2026 API help and used in calls that ran
(Plane-Builder probes 2026-11-03): `swBoundaryBossTangencyType_e` 0 none,
3 tangency to face, 4 curvature to face (1 normal to profile and 6 default
listed, not used); `swBoundaryBossCurveInfluenceType_e` 32 global, 0 to next
curve. Feature type `NetBlend` is a Boundary Surface; default name
`Boundary-Surface1`.

Neutral-format errors seen on a `.step`: `2097152` `swFileRequiresRepairError`
from `OpenDoc6`, `1024` `swInvalidFileTypeError` from `GetOpenDocSpec`. See
[files/01](entries/files/01-batch-convert-step.md).

`swDocumentTypes_e` from `IModelDoc2.GetType`: `1` part and `2` assembly, both
observed. The enum also defines a drawing value; it was not seen here.

File versions, from `VersionHistory` and `GetLatestSupportedFileVersion`:
`11000` is 2018, `14000` is 2021, `19000` is 2026. These are **not** the
`RevisionNumber` majors above, where 34 is 2026. Two schemes for one release;
do not compare across them.

Numbers read from `swconst.tlb` on SW 2026 with makepy and used in calls that
ran (the behaviour is verified, the member names are the type library's):
`swDocumentTypes_e` 1 part, 2 assembly; `swUserPreferenceIntegerValue_e`
47 `swUnitsLinear`, 263 `swUnitSystem`; `swLengthUnit_e` 0 mm, 3 inches;
`swUnitSystem_e` 5 MMGS; `swUserPreferenceToggle_e` 10 `swInputDimValOnCreate`;
`swEndConditions_e` 0 blind, 1 through all, 9 through all both;
`swSaveAsVersion_e` 0 current; `swSaveAsOptions_e` 1 silent;
`swMateType_e` 0 coincident, 5 distance, 6 angle; `swMateAlign_e` 2 closest;
`swConstrainedStatus_e` 2 under, 3 fully, 4 over (4 not observed);
`swRefPlaneReferenceConstraints_e` 2 perpendicular, 4 coincident.

Read from `swconst.chm` installed with SW 2024 ([connect/12](entries/connect/12-read-the-api-help-offline.md))
and used in calls that ran: `swDisplayStateOpts_e` 1 `swThisDisplayState`
(2 all, 3 specified, not used); `swViewDisplayMode_e` 5
`swViewDisplayMode_ShadedWithEdges`, observed (the enum runs 2 to 13).
