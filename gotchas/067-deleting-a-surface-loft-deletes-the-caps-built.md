---
id: G67
title: Deleting a surface loft deletes the caps built on its edges
always: false
members: [IModelDocExtension.DeleteSelection2]
languages: [all]
---

Planar surfaces made across a surface loft's end edges go when the loft goes.
Code that deleted the loft and then asked for each cap by name failed on the
first (`No feature called ...`) after it had already deleted the knit, leaving
no loft at all. Delete in the reverse of building — knit, caps, surface —
checking each is still there. SolidWorks 2026 SP0.0. See
[surfacing/04](../entries/surfacing/04-cap-a-refused-loft-into-a-solid.md).

The same on SolidWorks 2026 SP1.1 (34.1.1), from C#: `DeleteSelection2(0)`
(neither `swDelete_Children` nor `swDelete_Absorbed`) on a knit, then on the
imported cap surface in it, took out the distance-0 offset surfaces made from
the cap's faces and a reference point on its edge; a 3D sketch with a cap edge
converted stayed, stale with warning 51. To change such a body without losing
what is built on it, swap the body inside the feature instead:
[surfacing/05](../entries/surfacing/05-replace-an-imported-body-in-place.md).
