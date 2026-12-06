---
id: G146
title: Combine and Trim features report no faces
always: false
members: [IFeature.GetFaces]
languages: [all]
---

`IFeature.GetFaces` on a `CombineBodies` feature and on a `TrimRefSurface`
feature returned **nothing** (0 faces) while each had done its job: the combine
had made one solid of two, the trim had removed 5,058.8 mm² of sheet. A check
that a feature "made faces" — the usual cheap test — deleted good trims in one
run. Judge these by the bodies: count them, and sum the sheets' areas before
and after. SolidWorks 2026 (34.0.0), Plane-Builder probe runs
`p12_junction-20261103-043842` and `-040027`. See
[features/14](../entries/features/14-combine-solid-bodies.md),
[surfacing/07](../entries/surfacing/07-trim-a-surface-from-code.md).
