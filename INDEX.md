# Index by task

What you are trying to do, and where the answer is. An agent should search with
`lookup.py` (`python3 skills/sw-macro-database/lookup.py "question"` in the repository; beside
this file in a release), or read [manifest.json](manifest.json) for the whole set in one file.

## Get a connection

| I want to… | Entry |
|---|---|
| Attach to an open SolidWorks from a `.vbs` file | [connect/01 — Attach from VBScript](entries/connect/01-attach-from-vbscript.md) |
| Attach from Python | [connect/02 — Attach from Python](entries/connect/02-attach-from-python.md) |
| Attach from C# on modern .NET | [connect/03 — Attach from C#](entries/connect/03-attach-from-csharp.md) |
| Attach from a VBA macro inside SolidWorks | [connect/04 — Attach from VBA](entries/connect/04-attach-from-vba.md) |
| Pick between several installed versions | [connect/05 — Choosing among versions](entries/connect/05-choosing-among-versions.md) |
| Stop COM blowing up under threads | [connect/06 — One apartment thread](entries/connect/06-one-apartment-thread.md) |
| Find the part I want among the open documents | [connect/07 — Find the open document](entries/connect/07-find-the-open-document.md) |
| Find a feature by its name | [connect/08 — Find a feature by name](entries/connect/08-find-a-feature-by-name.md) |
| Walk every feature, sketches under features included | [connect/08 — Find a feature by name](entries/connect/08-find-a-feature-by-name.md) |
| Start SolidWorks if it isn't running | [connect/09 — Launch versus attach](entries/connect/09-launch-versus-attach.md) |
| Drive Windows SolidWorks from WSL or a Mac | [connect/10 — Driving from outside Windows](entries/connect/10-driving-from-outside-windows.md) |
| Launch a hidden helper or SolidWorks itself from WSL without a dialog, and get its process id | [connect/10 — Driving from outside Windows](entries/connect/10-driving-from-outside-windows.md#launching-a-hidden-helper-from-wsl-not-cmdexe-start-title) |
| Keep one Windows-side worker attached and send it jobs from WSL (and whether it is faster) | [connect/10 — Driving from outside Windows](entries/connect/10-driving-from-outside-windows.md#a-persistent-worker-on-the-windows-side-and-why-it-is-a-file-queue) |
| Find out whether an API call really works before depending on it | [connect/11 — Probe an API member on a live session](entries/connect/11-probe-an-api-member-on-a-live-session.md) |
| Read a member's signature or an enum's values when the online help comes back empty | [connect/12 — Read the API help offline](entries/connect/12-read-the-api-help-offline.md) |
| Attach when `GetActiveObject` says `MK_E_UNAVAILABLE` with SolidWorks open | [connect/02 — Attach from Python](entries/connect/02-attach-from-python.md), and [GOTCHAS §1](GOTCHAS.md) |
| Call a member that pywin32 already ran with no arguments (`'bool' object is not callable`) | [connect/02 — Attach from Python](entries/connect/02-attach-from-python.md) |

## Make, save and close documents

| I want to… | Entry |
|---|---|
| Make a new part or assembly, in millimetres | [documents/01 — New part from a template](entries/documents/01-new-part-from-template.md) |
| Save to a new path, and close without a prompt | [documents/02 — Save as, and close](entries/documents/02-save-as-and-close.md) |
| Close an assembly without a save dialog hanging the script (`QuitDoc`, and the dialogs `CloseDoc` raised) | [documents/02 — Save as, and close](entries/documents/02-save-as-and-close.md#closing-an-assembly-closedoc-quitdoc-and-the-dialogs-they-raised) |

## Make a part parametric

| I want to… | Entry |
|---|---|
| Add, read and change global variables | [equations/01 — Global variables from code](entries/equations/01-global-variables-from-code.md) |
| Make a dimension follow a global | [equations/02 — Link a dimension to a global](entries/equations/02-link-a-dimension-to-a-global.md) |
| Use inverse trig in a global (`atn`, not `arctan`) | [equations/01 — Global variables from code](entries/equations/01-global-variables-from-code.md) |

## Get geometry in

| I want to… | Entry |
|---|---|
| Write a point file SolidWorks will read | [curves/01 — The .sldcrv format](entries/curves/01-sldcrv-file-format.md) |
| Import a curve file as a feature | [curves/02 — Insert a curve from a file](entries/curves/02-insert-curve-from-file.md) |
| Tell which feature an insert just made, without walking the tree | [curves/02 — Insert a curve from a file](entries/curves/02-insert-curve-from-file.md) |
| Create a curve without a file at all | [curves/03 — Stream curve points](entries/curves/03-stream-curve-points.md) |
| Update an existing curve without breaking what uses it | [curves/04 — Reload a curve in place](entries/curves/04-reload-curve-in-place.md) |
| Read a curve's points back out | [curves/05 — Read curve points back](entries/curves/05-read-curve-points-back.md) |
| Join several curves into one selectable curve | [curves/06 — Composite curves](entries/curves/06-composite-curve.md) |
| Rename a feature I just made | [curves/07 — Rename a feature](entries/curves/07-rename-a-feature.md) |
| Avoid spurious errors while updating many curves | [curves/08 — Rebuild once, at the end](entries/curves/08-rebuild-once-at-the-end.md) |
| Stop each curve reload costing 25 seconds on a big part | [curves/12 — Roll the tree back before reloading](entries/curves/12-roll-the-tree-back-before-reloading.md) |
| Put the rollback bar back, and know it went | [curves/12 — Roll the tree back before reloading](entries/curves/12-roll-the-tree-back-before-reloading.md) |
| Rebuild only what changed, on a part too big to force | [curves/08 — Rebuild once, at the end](entries/curves/08-rebuild-once-at-the-end.md) |
| Read back which curves a composite joins, without leaving the part rolled back | [curves/06 — Composite curves](entries/curves/06-composite-curve.md) |
| Track a feature that might get renamed | [curves/10 — Persistent references](entries/curves/10-persistent-references.md) |
| Know whether I must wrap curves in sketches before lofting | [curves/09 — Curves as loft profiles](entries/curves/09-curves-as-loft-profiles.md) |
| Group features into a folder in the tree | [curves/11 — Feature-tree folders](entries/curves/11-feature-tree-folders.md) |
| Use a composite curve as a loft profile, or change what one joins without losing the loft | [curves/06 — Composite curves](entries/curves/06-composite-curve.md) |
| Know what curve SolidWorks draws through my points, and why it refused my file | [curves/01 — The .sldcrv format](entries/curves/01-sldcrv-file-format.md) |

## Draw a sketch from code

| I want to… | Entry |
|---|---|
| Generate a 2D sketch as a VBA macro | [sketches/01 — A 2D sketch as VBA](entries/sketches/01-2d-sketch-as-vba.md) |
| Generate a 3D sketch as a VBA macro; open one with `ISketchManager.Insert3DSketch` | [sketches/02 — A 3D sketch as VBA](entries/sketches/02-3d-sketch-as-vba.md) |
| Look up the constant for a sketch relation | [sketches/03 — Relation constants](entries/sketches/03-relation-constants.md) |
| Add and set a dimension, or read a sketch line's length | [sketches/04 — Dimensions](entries/sketches/04-dimensions.md) |
| Get the units and number formatting right | [sketches/05 — Units and number format](entries/sketches/05-units-and-number-format.md) |
| Know what I will have to do by hand | [sketches/06 — What the sketch API cannot do](entries/sketches/06-what-the-sketch-api-cannot-do.md) |
| Draw a curve from x(t) and y(t), driven by globals | [sketches/07 — Equation driven curve](entries/sketches/07-equation-driven-curve.md) |
| Check that a sketch is fully defined | [sketches/10 — Is the sketch fully defined](entries/sketches/10-is-the-sketch-fully-defined.md) |

## Convert and batch-process files

| I want to… | Entry |
|---|---|
| Turn a folder of STEP files into SolidWorks parts | [files/01 — Batch-convert STEP](entries/files/01-batch-convert-step.md) |
| Import a STEP when `LoadFile4` never returns from Python, or comes in as a 3D Interconnect link | [files/01 — Batch-convert STEP](entries/files/01-batch-convert-step.md), and [GOTCHAS §130, §131](GOTCHAS.md) |
| Write one file per configuration out of a configurable part | [files/02 — Explode configurations](entries/files/02-explode-configurations.md) |
| Re-save a whole library in the current file format | [files/03 — Upgrade a file version](entries/files/03-upgrade-file-version.md) |
| Write a part, or one loft of it, to a STEP file without renaming the document | [files/04 — Export a body to STEP](entries/files/04-export-a-body-to-step.md) |
| Import one supported AP214 STEP solid as a new native part | [files/06 — Import standalone STEP](entries/files/06-import-standalone-step-part.md) |

## Build solid features

| I want to… | Entry |
|---|---|
| Extrude a closed sketch into a boss | [features/01 — Boss extrude](entries/features/01-boss-extrude.md) |
| Cut a sketch through the part | [features/02 — Cut extrude](entries/features/02-cut-extrude.md) |
| Cut a groove centred on a plane (mid-plane), from an offset plane | [features/02 — Cut extrude](entries/features/02-cut-extrude.md#a-mid-plane-cut-from-an-offset-plane) |
| Repeat a feature around an axis | [features/03 — Circular pattern](entries/features/03-circular-pattern.md) |
| Find an extrusion's depth or a pattern's count to name or link | [features/04 — Read a feature's dimensions](entries/features/04-read-a-features-dimensions.md) |
| Revolve a profile about a centreline, choosing the axis line | [features/05 — Revolve](entries/features/05-revolve.md) |
| Revolve an imported curve into a surface, and keep it following the curve | [features/13 — A surface revolve from an imported curve](entries/features/13-surface-revolve-from-an-imported-curve.md) |
| Make a plane square to a sketch line at its end, and know which way its sketch faces | [features/06 — Reference plane normal to a line](entries/features/06-reference-plane-normal-to-a-line.md) |
| Cut a loft between two sketched sections | [features/07 — Loft cut](entries/features/07-loft-cut.md) |
| Make a plane at a distance from another, on the side I choose, driven by a global | [features/08 — Offset reference plane](entries/features/08-offset-reference-plane.md) |
| Sweep a profile along a line with a twist, and choose its hand | [features/09 — Twisted sweep](entries/features/09-twisted-sweep.md) |
| Cut along a path with a twist (a helical tooth space), and pattern it | [features/10 — Swept cut](entries/features/10-swept-cut.md) |
| Mirror a body about a plane into one body (a herringbone) | [features/11 — Mirror a body](entries/features/11-mirror-body.md) |
| Join two solid bodies into one (Combine Add), or loft one merged into another | [features/14 — Join two solid bodies into one](entries/features/14-combine-solid-bodies.md) |
| Cut only one body of a multibody part at a plane | [features/15 — Cut a body with a plane](entries/features/15-cut-a-body-with-a-plane.md) |
| Split a body at a plane and keep both halves | [features/17 — Split a body from code](entries/features/17-split-a-body-from-code.md) |
| Find out why splits keep forgetting what they cut | [GOTCHAS §151](GOTCHAS.md), and [features/17 — Split a body from code](entries/features/17-split-a-body-from-code.md) |
| Loft through curves along guide curves, with a hand-made loft's settings | [features/12 — Insert a guided loft](entries/features/12-guided-loft.md) |
| Make a reference axis along a sketch line | [features/03 — Circular pattern](entries/features/03-circular-pattern.md) |

## Put parts together

| I want to… | Entry |
|---|---|
| Make an assembly and insert saved parts | [assemblies/01 — New assembly and insert components](entries/assemblies/01-new-assembly-and-insert-components.md) |
| Mate components, and drive a mate from a global | [assemblies/02 — Mates from code](entries/assemblies/02-mates-from-code.md) |
| Check an assembly for interference, and get the volumes | [assemblies/03 — Interference detection](entries/assemblies/03-interference-detection.md) |
| Set a component's rotation, and mate parts on axes at an angle (bevel, crossed) | [assemblies/04 — Mates between non-parallel axes](entries/assemblies/04-mates-between-non-parallel-axes.md) |
| Find out whether a mechanism can move, and which mate is stopping it | [assemblies/05 — Test motion with the drag operator](entries/assemblies/05-test-motion-with-the-drag-operator.md) |
| Read every existing mate: type, components, axes, gear ratio, folder, suppression | [assemblies/06 — Read every mate](entries/assemblies/06-read-every-mate.md) |
| Make configurations that each hold a mechanism in a different position | [assemblies/07 — Configurations that hold different positions](entries/assemblies/07-configurations-that-hold-different-positions.md) |
| Build an exploded view step by step, and check each step moved the right way | [assemblies/08 — Exploded view from code](entries/assemblies/08-exploded-view-from-code.md) |
| Use an edited copy of a Toolbox part without it reverting to the library part on reopen | [assemblies/09 — Keep an edited Toolbox copy](entries/assemblies/09-keep-an-edited-toolbox-copy.md) |
| Mate gears on their shafts into a train that turns: gear mates, lock mates, one degree of freedom | [assemblies/10 — Mate a gear train that turns](entries/assemblies/10-mate-a-gear-train-that-turns.md) |
| Change a mated gear train: re-phase a gear, move a shaft, re-take a lock, change a gear mate's ratio | [assemblies/11 — Change a mated gear train](entries/assemblies/11-change-a-mated-gear-train.md) |
| Rebuild an assembly without SolidWorks asking to save parts nothing changed; what sets `GetSaveFlag` | [assemblies/12 — Rebuild scope and the save flag](entries/assemblies/12-rebuild-scope-and-the-save-flag.md) |
| Find out why `AddMate5` refused a mate, or whether a mate over-defined the assembly | [assemblies/02 — Mates from code](entries/assemblies/02-mates-from-code.md#when-a-mate-is-refused-or-over-defines) |
| Delete, rename or find a mate from code | [assemblies/02 — Mates from code](entries/assemblies/02-mates-from-code.md#deleting-a-mate) |
| Insert a part that is not open (`AddComponent5` returned `None`) | [assemblies/01 — New assembly and insert components](entries/assemblies/01-new-assembly-and-insert-components.md#inserting-a-part-that-is-not-open-and-two-parts-of-one-file-name) |
| Change a gear train's tooth counts in place, and prove the interference check can see the mesh | [assemblies/11 — Change a mated gear train](entries/assemblies/11-change-a-mated-gear-train.md#a-whole-tooth-count-change-in-place) |
| Open an assembly with its components lightweight (and the add-in box that blocks it) | [assemblies/11 — Change a mated gear train](entries/assemblies/11-change-a-mated-gear-train.md#with-the-components-lightweight) |
| Put mates in a folder from code, and still find them | [assemblies/06 — Read every mate](entries/assemblies/06-read-every-mate.md#folders-are-markers-not-parents) |
| Add, show and delete assembly configurations from code; a mate's suppression or a distance per configuration; stale component handles | [assemblies/13 — Assembly configurations from code](entries/assemblies/13-assembly-configurations-from-code.md) |
| Tell which way a gear mate between non-parallel axes (bevel, crossed) turns | [assemblies/04 — Mates between non-parallel axes](entries/assemblies/04-mates-between-non-parallel-axes.md#a-gear-mate-between-axes-that-are-not-parallel) |
| Change a part the user's open assembly uses without locking the assembly ("component … in rollback state", or a crash after `AddDimension2` on a hidden part) | [assemblies/15 — Editing a part the open assembly uses](entries/assemblies/15-edit-a-part-the-open-assembly-uses.md) |
| Gear-mate a planetary: planets on a carrier, sun and ring | [assemblies/10 — Mate a gear train that turns](entries/assemblies/10-mate-a-gear-train-that-turns.md#a-gear-mate-whose-axis-rides-a-carrier-planetary) |
| Couple two components on one axis with a 1 : 1 gear mate that still lets one slide | [assemblies/10 — Mate a gear train that turns](entries/assemblies/10-mate-a-gear-train-that-turns.md#a-1--1-gear-mate-between-two-components-on-one-axis) |
| Make an in-context part (a spring between moving parts) draw at its own size in each configuration | [assemblies/14 — An in-context part in several configurations](entries/assemblies/14-in-context-part-across-configurations.md) |
| Free a component held by a coordinate-system mate to turn about one axis, with nothing moving | [assemblies/16 — Free a rotation without moving anything](entries/assemblies/16-free-a-rotation-without-moving-anything.md) |
| Key one part to another at the angle they already stand at | [assemblies/16 — Free a rotation without moving anything](entries/assemblies/16-free-a-rotation-without-moving-anything.md#keying-a-second-part-to-the-freed-one-at-its-current-angle) |
| Turn one part of an existing assembly from code and see which parts follow (a temporary drive mate) | [assemblies/17 — Turn a mechanism with a temporary drive](entries/assemblies/17-turn-a-mechanism-with-a-temporary-drive.md) |
| Put every configuration's component positions back after a drive or a drag | [assemblies/17 — Turn a mechanism with a temporary drive](entries/assemblies/17-turn-a-mechanism-with-a-temporary-drive.md#putting-every-configuration-back) |
| Make a sub-assembly flexible or rigid from code, and read its mates as the top assembly solves them | [assemblies/18 — Flexible sub-assemblies](entries/assemblies/18-flexible-sub-assemblies.md) |
| Clear a warning 51 that sticks to a flexible sub-assembly in What's Wrong | [assemblies/18 — Flexible sub-assemblies](entries/assemblies/18-flexible-sub-assemblies.md#a-warning-that-stuck-and-what-clearing-it-did) |
| Set a mate's distance in one configuration only (and why `SetSystemValue3(v, 2, [name])` does not) | [assemblies/13 — Assembly configurations from code](entries/assemblies/13-assembly-configurations-from-code.md#a-dimensions-value-in-this-configuration-or-in-all) |
| Put meshing or clutch teeth in phase in every configuration | [assemblies/13 — Assembly configurations from code](entries/assemblies/13-assembly-configurations-from-code.md#teeth-in-phase-in-every-configuration) |
| Replace a component with an edited copy of its part and keep its mates | [assemblies/01 — New assembly and insert components](entries/assemblies/01-new-assembly-and-insert-components.md#replacing-a-component-with-an-edited-copy) |
| Turn a Toolbox part into a plain part from code, and clear its mate reference at error 51 | [assemblies/09 — Keep an edited Toolbox copy](entries/assemblies/09-keep-an-edited-toolbox-copy.md#turning-a-toolbox-part-into-a-plain-part-from-code) |
| See which components an interference is between, in each configuration | [assemblies/03 — Interference detection](entries/assemblies/03-interference-detection.md#which-components-an-interference-is-between-in-each-configuration) |
| Throw away the modified marks a rebuild left, without saving (reload from disk) | [assemblies/12 — Rebuild scope and the save flag](entries/assemblies/12-rebuild-scope-and-the-save-flag.md#undoing-a-rebuilds-marks-without-saving-reload-from-disk) |
| Put a distance mate on the side I meant | [assemblies/02 — Mates from code](entries/assemblies/02-mates-from-code.md#which-side-a-distance-mate-lands-read-it-back) |

## Make drawings

| I want to… | Entry |
|---|---|
| Make a drawing from a template, place views at the right scale, line them up, export a PNG | [drawings/01 — New drawing and place views](entries/drawings/01-new-drawing-and-place-views.md) |
| Add a BOM that actually lists the parts, fill DESCRIPTION, balloon every part | [drawings/02 — BOM table and balloons](entries/drawings/02-bom-table-and-balloons.md) |
| Add sheet notes, fill the title block, change or delete notes and balloons | [drawings/03 — Notes, the title block, and deleting annotations](entries/drawings/03-notes-title-block-and-deleting-annotations.md) |
| Put centre marks on chosen holes, axis lines on shafts, and remove unwanted marks | [drawings/04 — Centre marks and centre lines](entries/drawings/04-centre-marks-and-centre-lines.md) |
| Review a drawing's dimensions and tolerances, fix trailing zeros and prefixes | [drawings/05 — Read and tidy dimensions](entries/drawings/05-read-and-tidy-dimensions.md) |
| Show a mechanism's other positions as phantom lines | [drawings/06 — Alternate position views](entries/drawings/06-alternate-position-views.md) |
| Show explode lines in an exploded drawing view | [drawings/07 — Explode lines in a drawing view](entries/drawings/07-explode-lines-in-a-drawing-view.md) |
| Cut a section view where you mean, facing the right way, with shafts unhatched | [drawings/08 — Section views from code](entries/drawings/08-section-views-from-code.md) |
| Add centre distances, diameters and lengths, with ± or ISO fit tolerances | [drawings/09 — Add dimensions and tolerances](entries/drawings/09-add-dimensions-and-tolerances.md) |
| Put a general (non-BOM) table on a sheet and fill its cells | [drawings/10 — A general table](entries/drawings/10-general-table.md) |

## Read an existing model

| I want to… | Entry |
|---|---|
| List what a closed file references | [reading/01 — Dependencies of a closed file](entries/reading/01-dependencies-of-a-closed-file.md) |
| Build a full reference tree | [reading/02 — Walk a reference tree](entries/reading/02-walk-a-reference-tree.md) |
| Rename or move a file and fix references | [reading/03 — Repair references after a move](entries/reading/03-repair-references-after-a-move.md) |
| Insert one body into a new part that stays linked, or find out why a linked part shows the wrong body | [files/09 — Insert a body into a new linked part](entries/files/09-insert-a-body-into-a-new-linked-part.md) |
| Rename an assembly's part files without breaking it | [files/05 — Rename a component's file](entries/files/05-rename-a-component-file.md) |
| Export an already loaded part as binary STL | [files/06 — Export a loaded solid part as binary STL](entries/files/06-export-loaded-solid-part-to-stl.md) |
| Save a part as STL with the native translator | [files/07 — Export a part to STL with SolidWorks' own translator](entries/files/07-export-a-part-to-stl-natively.md) |
| Find out what the user just clicked | [reading/04 — Read the selection](entries/reading/04-read-the-selection.md) |
| Convert sketch coordinates to model coordinates | [reading/05 — Sketch to model transform](entries/reading/05-sketch-to-model-transform.md) |
| Read a drawn sketch back as an ordered outline in model space, with its corners | [reading/18 — Read a sketch as one ordered loop](entries/reading/18-read-a-sketch-as-one-ordered-loop.md) |
| Stop sketch inference moving lines I draw from code | [reading/18 — Read a sketch as one ordered loop](entries/reading/18-read-a-sketch-as-one-ordered-loop.md), and [GOTCHAS §141](GOTCHAS.md) |
| Watch the active sketch while the user works | [reading/06 — Live sketch monitor](entries/reading/06-live-sketch-monitor.md) |
| Make a failing call tell me why | [reading/07 — Report the feature type on failure](entries/reading/07-report-feature-type-on-failure.md) |
| Read the dimensions and equations of an existing part | [reading/08 — Dimensions and equations](entries/reading/08-dimensions-and-equations.md) |
| Check that a generated file is the size it should be | [reading/09 — Bounding box as a check](entries/reading/09-bounding-box.md) |
| Check that a feature changed the solid the way I meant | [reading/10 — Mass properties as an oracle](entries/reading/10-mass-properties-as-an-oracle.md) |
| Poll for changes every second without making SolidWorks stutter | [reading/11 — Cheap change detection](entries/reading/11-cheap-change-detection.md) |
| Know which operations move `GetUpdateStamp` (a rename does not) | [reading/11 — Cheap change detection](entries/reading/11-cheap-change-detection.md#what-moves-the-stamp) |
| Suppress one body feature without losing everything built on it | [reading/12 — Snapshot suppression before you suppress](entries/reading/12-snapshot-suppression-before-you-suppress.md) |
| Find which bodies a feature made, or which feature made a body, and get their triangles | [reading/19 — The bodies a feature made](entries/reading/19-bodies-of-a-feature-and-their-tessellation.md) |
| Measure the wall between two surfaces without exporting anything | [reading/13 — Measure a wall between two bodies](entries/reading/13-measure-a-wall-between-two-bodies.md) |
| Get one body's volume, where `IMassProperty` will not take bodies | [reading/13 — Measure a wall between two bodies](entries/reading/13-measure-a-wall-between-two-bodies.md) |
| Find out afterwards what a program did to a part, when it kept no log | [reading/14 — The journal records API calls](entries/reading/14-the-journal-records-api-calls.md) |
| Get the real sizes of a derived or imported part that has no dimensions | [reading/15 — Measure a part that has no dimensions](entries/reading/15-measure-a-part-that-has-no-dimensions.md) |
| Measure the distance between two selected entities, as the Measure tool does | [reading/16 — Measure between two selections](entries/reading/16-measure-between-two-selections.md) |
| Read a face's exact B-spline surface or an edge's B-spline curve (knots, control points) back from SolidWorks | [reading/17 — Read exact B-spline geometry](entries/reading/17-read-exact-b-spline-geometry.md) |
| Read a pick without crashing SolidWorks | [reading/04 — Read the selection](entries/reading/04-read-the-selection.md) |

## Change how a part looks

| I want to… | Entry |
|---|---|
| Find out why every body in a part draws transparent or glossy | [appearance/01 — Read and remove a part's appearance](entries/appearance/01-read-and-remove-a-part-appearance.md) |
| Read a part's colour, transparency and applied appearances | [appearance/01 — Read and remove a part's appearance](entries/appearance/01-read-and-remove-a-part-appearance.md) |
| Remove an appearance from code | [appearance/01 — Read and remove a part's appearance](entries/appearance/01-read-and-remove-a-part-appearance.md) |

## Build a surface or loft, and get the orientation right

| I want to… | Entry |
|---|---|
| Turn imported curves into a surface | [surfacing/06 — Build a Boundary Surface from code](entries/surfacing/06-boundary-surface-from-code.md); by hand, [surfacing/01 — The boundary surface recipe](entries/surfacing/01-boundary-surface-recipe.md) |
| Build a Boundary Surface over curves, composites or an edge from code (`InsertNetBlend2`) | [surfacing/06 — Build a Boundary Surface from code](entries/surfacing/06-boundary-surface-from-code.md) |
| Add or remove a profile or guide on an existing Boundary Surface | [surfacing/06 — Build a Boundary Surface from code](entries/surfacing/06-boundary-surface-from-code.md#adding-or-removing-a-curve-delete-and-insert-again) |
| Know why Curvature to Face did nothing on a Boundary Surface made from code | [surfacing/06 — Build a Boundary Surface from code](entries/surfacing/06-boundary-surface-from-code.md#what-it-does-not-do), and [GOTCHAS §135](GOTCHAS.md) |
| Land geometry the right way up | [surfacing/02 — Axis conventions](entries/surfacing/02-axis-conventions.md) |
| See how a loft's accuracy scaled with the number of guides, in one measured case | [surfacing/03 — How a loft fills between two profiles](entries/surfacing/03-how-a-loft-fills-between-profiles.md) |
| Get a solid out of a loft SolidWorks refuses as a solid | [surfacing/04 — Cap a refused loft into a solid](entries/surfacing/04-cap-a-refused-loft-into-a-solid.md) |
| Put a flat face across the end of a surface, and knit sheets into a solid | [surfacing/04 — Cap a refused loft into a solid](entries/surfacing/04-cap-a-refused-loft-into-a-solid.md) |
| Swap an imported surface's body for new geometry so the features built on its faces follow (`SetBody2`, face IDs) | [surfacing/05 — Replace an imported body in place](entries/surfacing/05-replace-an-imported-body-in-place.md) |
| Knit a revolve to a Boundary Surface, cap it and make a solid | [surfacing/04 — Cap a refused loft into a solid](entries/surfacing/04-cap-a-refused-loft-into-a-solid.md#the-same-knit-on-a-revolve-and-a-boundary-surface) |
| Trim a surface by a curve, a plane or another surface, or two surfaces against each other | [surfacing/07 — Trim a surface from code](entries/surfacing/07-trim-a-surface-from-code.md) |
| Pick which piece of a surface to keep, when `SelectByID2` at a point selects nothing | [surfacing/07 — Trim a surface from code](entries/surfacing/07-trim-a-surface-from-code.md), and [GOTCHAS §145](GOTCHAS.md) |
| Know why a loft did not come back after reloading its curves | [GOTCHAS §147](GOTCHAS.md), and [features/12 — Insert a guided loft](entries/features/12-guided-loft.md) |
| Find out why a solid loft is refused while its surface builds — check the curve files' decimals first | [curves/01 — The .sldcrv format](entries/curves/01-sldcrv-file-format.md), then [surfacing/03 — How a loft fills between two profiles](entries/surfacing/03-how-a-loft-fills-between-profiles.md) |
| Loft through many sections with guides that SolidWorks accepts, and how accurate that was | [surfacing/03 — How a loft fills between two profiles](entries/surfacing/03-how-a-loft-fills-between-profiles.md) |

## Index by language

- **VBScript** — connect/01, connect/07, connect/08, connect/09, curves/02, curves/04, curves/07, curves/08, reading/07
- **Python (pywin32)** — connect/02, connect/05, connect/06, connect/10, connect/11, appearance/01, curves/02, curves/04, curves/05, curves/06, curves/10, curves/11, curves/12, documents/01, documents/02, equations/01, equations/02, sketches/02, sketches/03, sketches/04, sketches/07, sketches/10, features/01 through 15, assemblies/01 through 17, drawings/01 through 10, reading/04, reading/05, reading/10, reading/11, reading/12, reading/13, reading/15, reading/16, reading/18, reading/19, surfacing/04, surfacing/06, surfacing/07, files/04, files/05
- **VBA** — connect/04, sketches/01 through 06, curves/03, files/01, files/02
- **C# (.NET 8)** — connect/03, connect/06, connect/09, reading/01, reading/02, reading/03, reading/06, reading/08, reading/09, files/01, files/02, files/03, surfacing/05

## The thing you probably came here for

If you are about to write a macro that drives a feature this collection does
not cover — a fillet, a shell, a sweep — you still want
[connect/01](entries/connect/01-attach-from-vbscript.md) for the attach,
[connect/07](entries/connect/07-find-the-open-document.md) for finding the
part, [connect/08](entries/connect/08-find-a-feature-by-name.md) for finding
what to build on, [sketches/05](entries/sketches/05-units-and-number-format.md)
for the units, [curves/07](entries/curves/07-rename-a-feature.md) for naming
the result, and [reading/07](entries/reading/07-report-feature-type-on-failure.md)
for the error handling. That is the whole scaffold. Only the one call in the
middle is new — and [connect/11](entries/connect/11-probe-an-api-member-on-a-live-session.md)
is how to find out whether that call works before you depend on it, with
[reading/10](entries/reading/10-mass-properties-as-an-oracle.md) as the check.
Extrude, cut, revolve, loft cut, guided loft, reference planes and circular pattern are in
[features/](entries/features/), and what to do when SolidWorks refuses one of
them without saying so is
[surfacing/04](entries/surfacing/04-cap-a-refused-loft-into-a-solid.md).
