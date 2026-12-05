---
id: G131
title: With 3D Interconnect on, a STEP opens as a linked `MBimport` feature, not as a plain imported surface
always: false
members: [ISldWorks.LoadFile4, ISldWorks.SetUserPreferenceToggle]
languages: [all]
---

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
[entries/surfacing/05](../entries/surfacing/05-replace-an-imported-body-in-place.md).
