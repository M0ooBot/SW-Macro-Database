---
id: G129
title: SolidWorks copies a stamped face ID onto the knit solid and onto offset surfaces of that face, so it is no longer unique
always: false
members: [IFace2.SetFaceId, IFace2.GetFaceId]
languages: [all]
---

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
[entries/surfacing/05](../entries/surfacing/05-replace-an-imported-body-in-place.md).
