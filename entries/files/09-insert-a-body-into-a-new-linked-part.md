---
schema: 2
id: files-09-insert-a-body-into-a-new-linked-part
title: Insert one body of a part into a new part that stays linked to it
answers: "How do I do Insert into New Part from code, and why does the linked part later show the wrong body?"
keywords: [Insert into New Part, SaveToFile2, SavedExtBody, linked body, derived part, external reference, wrong body, feature id, GetID, relink]
api: [IPartDoc.SaveToFile2, IFeature.ListExternalFileReferences, IFeature.GetID, ISldWorks.ReplaceReferencedDocument]
language: []
status: verified
verified_on: SolidWorks 2026 SP0 (revision 34.0.0)
majors: [34]
evidence: []
recipe_status: null
recipe_evidence: []
superseded_by: null
---

# Insert one body of a part into a new linked part

`IPartDoc.SaveToFile2` is Insert into New Part. The new part holds one
`SavedExtBody` feature that follows the body in the source part.

## The calls

From the C# run. `source` is the open source part and `body` one of the bodies from
its `GetBodies2`.

    source.ClearSelection2(true);
    body.Select2(false, null);
    bool ok = ((PartDoc)source).SaveToFile2(newPath, 1, out int errors, out int warnings);

`1` is silent. It returned `True` with both outs 0, and **made the new part the
active document**. The runs wrote only to paths that did not exist; what it does to
an existing file was not tested.

**Save the source part first.** The link points at a feature in the source. If that
feature exists only in memory and the source is closed without saving, the link is
broken from then on.

## What the link follows

It follows the source feature's internal id, `IFeature.GetID`, not its name or its
shape. One linked part was rebuilt against four versions of its source:

| The feature that made the body | Result |
|---|---|
| The original, id 1522 | Relinked, no errors on any feature of the linked part |
| Missing | A different body of the source, no error on the link |
| Recreated: same name, plane and shape, id 1526 | Not relinked |
| Recreated, and given id 1522 again | Relinked, no errors |

So edit the feature a linked body comes from; do not delete it and draw it again. A
recreated feature gets its old id back only if the source has not used that number
since. Deleted features' ids are not reused: with 1519 the highest id left in a part,
the next feature got 1525.

Where the body is one piece of a split, the id is not the whole story. After other
features of the source were edited and rebuilt, the split kept its id but the link
took the split's other half. A fresh insert of the right half fixed it.

## Check the body, not the error code

A link showing the wrong body reads error 0, and so does a part that has not been
rebuilt since the link broke
([G152](../../gotchas/152-a-broken-body-link-shows-another-body-and-error-0.md)). After
a change to the source:

1. Call `ForceRebuild3(false)` on a **copy** of the linked part. A failed rebuild can
   clear picks that later features need
   ([G151](../../gotchas/151-a-split-can-lose-its-pieces-and-still-read-error-0.md)).
2. Compare the linked body's bounds and volume with the source body's.

To test a linked part against another version of its source, copy both, call
`ISldWorks.ReplaceReferencedDocument(linkedCopy, oldSource, sourceCopy)` with the
linked copy closed, then open it. It returned `True` on every copy.

## Evidence

SolidWorks 2026 SP0 (34.0.0), 2026-12-22, C# through SW-Agent. Two bodies were
inserted into new parts, and the link tests ran on copies of a source part with over
200 features.

[Insert and link](../../evidence/2026-12-22-files-09-insert-a-body-into-a-new-linked-part-csharp-34.json) · [Relinking by id](../../evidence/2026-12-22-files-09-insert-a-body-into-a-new-linked-part-csharp-34-relink-by-id.json) · [Wrong body, error 0](../../evidence/2026-12-22-files-09-insert-a-body-into-a-new-linked-part-csharp-34-wrong-body.json)

## See also

- [features/17 — Split a body from code](../features/17-split-a-body-from-code.md) — making the bodies
- [reading/03 — Repair references after a move](../reading/03-repair-references-after-a-move.md) — when the file moved, not the feature
- [files/04 — Export a body to STEP](04-export-a-body-to-step.md) — a copy with no link
- [reading/09 — Bounding box](../reading/09-bounding-box.md)
- [GOTCHAS §16, §148, §151, §152](../../GOTCHAS.md)
