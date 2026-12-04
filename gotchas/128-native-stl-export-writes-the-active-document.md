---
id: G128
title: Native STL export writes the active document, not the one you call SaveAs3 on
always: false
members: [IModelDoc2.SaveAs3, ISldWorks.OpenDoc]
languages: [all]
---

On SolidWorks 2026 (34.0.0), `doc.SaveAs3("…\\x.STL", 0, 3)` on a part returned
`0` but exported whatever document was **active**. An assembly had been loaded
invisibly by opening a part with an in-context reference to it. After that part
was closed, the assembly was active, and `ISldWorks.OpenDoc` on a part already
loaded through it returned the part without activating it. Each STL call then
wrote one file per assembly component, named `x - <component>-<n>.STL`, and
nothing at `x.STL`. The `.STEP` call on the same `doc` wrote that part
correctly, so the two formats disagree.

Before an STL export, call `ISldWorks.ActivateDoc(title)` and check that
`ISldWorks.ActiveDoc` has the part's title. Afterwards, confirm a file exists at
the exact path you passed. A `" - "` in the output names is the symptom. Seen
from pywin32, but the trap is in the translator, not the binding. Details:
[entries/files/07](../entries/files/07-export-a-part-to-stl-natively.md).
