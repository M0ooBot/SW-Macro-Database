---
id: G134
title: `ModifyDefinition` on a Boundary Surface turns it into a capped solid
always: false
members: [IFeature.ModifyDefinition, IBoundaryBossFeatureData.AccessSelections]
languages: [all]
---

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
[surfacing/06](../entries/surfacing/06-boundary-surface-from-code.md). The same
family as §61: a call that answers success and changes the body type.
