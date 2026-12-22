---
schema: 2
id: features-17-split-a-body-from-code
title: Split a body into pieces with a plane, and read which pieces a split keeps
answers: "How do I make a Split feature from code that divides one body at a plane and keeps both halves?"
keywords: [Split, PreSplitBody2, PostSplitBody2, SetSplitBodies2, GetSplitBodiesCount, split body, cut part, multibody, consume, 0x80010105, RPC_E_SERVERFAULT]
api: [IFeatureManager.PreSplitBody2, IFeatureManager.PostSplitBody2, ISplitBodyFeatureData.AccessSelections, ISplitBodyFeatureData.GetSplitBodies, ISplitBodyFeatureData.GetSplitBodiesCount, ISplitBodyFeatureData.SetSplitBodies2]
language: []
status: verified
verified_on: SolidWorks 2026 SP0 (revision 34.0.0)
majors: [34]
evidence: []
recipe_status: null
recipe_evidence: []
superseded_by: null
---

# Split a body into pieces with a plane

A split takes two calls: one previews the pieces, one makes the feature from the
pieces you pass back. Use it when you need both halves. To throw one half away,
a cut stores less that can go missing: see
[features/15](15-cut-a-body-with-a-plane.md) and
[features/02](02-cut-extrude.md), and
[G151](../../gotchas/151-a-split-can-lose-its-pieces-and-still-read-error-0.md)
for what goes missing.

## The calls

These are the calls of the C# run, in order, in a visible and active part. `d` is
the part's `ModelDoc2` and `fm` its `FeatureManager`.

    d.ClearSelection2(true);
    d.Extension.SelectByID2(planeName, "PLANE", 0, 0, 0, false, 0, null, 0)
    var pieces = fm.PreSplitBody2() as object[];
    d.ClearSelection2(true);
    // keep = the pieces to mark, in the order PreSplitBody2 returned them
    var mark = keep.Select(b => new DispatchWrapper(b)).ToArray();
    var origins = keep.Select(b => new DispatchWrapper(null)).ToArray();
    var split = fm.PostSplitBody2(mark, false, origins, new string[] { "", "" }, "") as Feature;

- **`PreSplitBody2` returns more than the halves.** It returned every visible
  solid of the part, cut or not. Both halves still carried the uncut body's name.
  Pick them out by name and bounds (`IBody2.GetBodyBox`, metres), and check the
  count before going on.
- The second argument, `ConsumeCut`, is `false` to keep the pieces in the part.
- An empty save path leaves a piece in the part instead of writing it to a file.
  `PostSplitBody2` needs the body, origin and path arrays to be the same length.
- The bodies come out as `<feature>[1]`, `<feature>[2]`. Read the bounds to learn
  which is which. A part linked to one of them can depend on it
  ([files/09](../files/09-insert-a-body-into-a-new-linked-part.md)).

## Reading a split back

`IFeature.GetDefinition` gives an `ISplitBodyFeatureData`. **Its counts are 0 until
`AccessSelections(doc, null)` has returned true**, on sound splits too. Inside it,
`GetSplitBodiesCount` and `GetSplitBodies(out bodies, out paths, out flags)` give the
stored pieces and `TrimTools` the cutter. Always call `ReleaseSelectionAccess`
afterwards: [G59](../../gotchas/059-accessselections-rolls-the-tree-back-and-the.md).

## What did not work

- **Adding pieces to a split that has none stored.** `SetSplitBodies2` followed by
  `ModifyDefinition` returned `True` and changed nothing. The property page (Edit
  Feature, Cut Part, tick the pieces) did store them. From code, the remaining
  route is a new split, which gets a new feature id.
- **Leaving out one piece of a sound split** with `SetSplitBodies2`: error
  0x80010105 (`RPC_E_SERVERFAULT`), twice.
- **One `PostSplitBody2` run faulted** the same way. The document was hidden and the
  two pieces were passed in reverse order. Which of the two mattered was not
  tested; the runs that worked had neither.

After an `RPC_E_SERVERFAULT`, save the user's work and restart SolidWorks before
going on. Try a split on a copy of the part first.

## Evidence

SolidWorks 2026 SP0 (34.0.0), 2026-12-22, C# through SW-Agent, on parts of up to 16
solid bodies. The split read error 0, the solid count went from 15 to 16, and
every other body kept its bounds.

[Split made](../../evidence/2026-12-22-features-17-split-a-body-from-code-csharp-34.json) · [Server fault](../../evidence/2026-12-22-features-17-split-a-body-from-code-csharp-34-server-fault.json) · [Editing the pieces](../../evidence/2026-12-22-features-17-split-a-body-from-code-csharp-34-edit-pieces.json) · [Empty splits](../../evidence/2026-12-22-features-17-split-a-body-from-code-csharp-34-empty-split.json)

## See also

- [features/15 — Cut a body with a plane](15-cut-a-body-with-a-plane.md) — when only one half is wanted
- [features/08 — Offset reference plane](08-offset-reference-plane.md) — the plane
- [features/14 — Join two solid bodies into one](14-combine-solid-bodies.md)
- [files/09 — Insert a body into a new linked part](../files/09-insert-a-body-into-a-new-linked-part.md)
- [GOTCHAS §59, §151](../../GOTCHAS.md)
