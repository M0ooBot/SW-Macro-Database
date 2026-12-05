---
id: G128
title: A face ID set with `SetFaceId` was gone after the part was saved as a copy and reopened, though it survived a rebuild
always: false
members: [IFace2.SetFaceId, IFace2.GetFaceId, IFeature.SetBody2]
languages: [all]
---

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
[entries/surfacing/05](../entries/surfacing/05-replace-an-imported-body-in-place.md).
