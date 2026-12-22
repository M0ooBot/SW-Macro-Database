---
id: G152
title: A broken Insert into New Part link shows another body, with error 0
always: false
members: [IPartDoc.SaveToFile2, IFeature.GetErrorCode2]
languages: [all]
---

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
[files/09](../entries/files/09-insert-a-body-into-a-new-linked-part.md).
