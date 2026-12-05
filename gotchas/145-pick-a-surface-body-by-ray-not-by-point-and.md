---
id: G145
title: Pick a surface body by ray, not by point; and `PreTrimSurface` clears the selection
always: false
members: [IModelDocExtension.SelectByID2, IFeatureManager.PreTrimSurface]
languages: [all]
---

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
`-040255`. See [surfacing/07](../entries/surfacing/07-trim-a-surface-from-code.md).
