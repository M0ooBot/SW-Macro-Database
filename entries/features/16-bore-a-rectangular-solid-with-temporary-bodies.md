---
schema: 2
id: features-16-bore-a-rectangular-solid-with-temporary-bodies
title: Bore a rectangular solid with temporary bodies
answers: "How do I subtract a cylinder from a temporary rectangular solid and insert the bored result into a SolidWorks part?"
keywords: [temporary solid, CreateBodyFromBox3, CreateBodyFromCyl, Operations2, SWBODYCUT, CreateFeatureFromBody3, rectangular tube, cylindrical bore]
api: [ISldWorks.GetModeler, IModeler.CreateBodyFromBox3, IModeler.CreateBodyFromCyl, IBody2.Check3, IBody2.Operations2, IPartDoc.CreateFeatureFromBody3]
language: []
status: verified
verified_on: SolidWorks 2026 SP0 (34.0.0)
majors: [34]
evidence: []
recipe_status: verified
recipe_evidence: [2026-12-20-features-16-bore-a-rectangular-solid-with-temporary-bodies-csharp-34]
superseded_by: null
---

# Bore a rectangular solid with temporary bodies

Use this when the destination can be an imported solid feature and you already
have the blank and bore dimensions. The [C# recipe](16-bore-a-rectangular-solid-with-temporary-bodies.csx) runs in a new
isolated part with an in-memory batch.

## Make and cut the temporary bodies

- `IModeler.CreateBodyFromBox3` takes a face center, extrusion axis, width,
  height and length. With the extrusion along local +Z, width and height are
  measured along local X and Y. The modeler uses metres.
- `IModeler.CreateBodyFromCyl` takes a face center, axis, **radius** and length.
  The cutter starts below the blank and extends past both ends. The recipe
  checks the two primitives with `IBody2.Check3`.
- `IBody2.Operations2(SWBODYCUT, tool, out error)` must return one body and error
  zero for this case. The API consumes both input handles. Use the returned
  body for the next call.
- `IPartDoc.CreateFeatureFromBody3(result, false, swCreateFeatureBodyCheck)`
  creates the imported solid feature. The recipe rebuilds and verifies one
  solid with zero reported faults.

This recipe creates one solid along the part's +Z axis. The dimensions are
recipe inputs, so changes require running the construction again.

## Evidence

The SW-Agent recipe ran on SolidWorks 2026 SP0 (34.0.0) with a 12 × 8 mm blank
40 mm long and a 4 mm bore. It returned one solid, seven faces and zero faults.
The worker verified the edit in an isolated new part.

A separate run on the same revision transformed two checked temporary bored
solids with `IBody2.ApplyTransform` before insertion. It returned two disjoint
solids and zero faults. Independent STEP readback checked both closed solids,
their bore diameters, lengths, section dimensions, axis directions and volume.
See the [placement and export evidence](../../evidence/2026-12-20-features-16-bore-a-rectangular-solid-with-temporary-bodies-position-and-export-csharp-34.json).

SW-Agent's native first-save check for that untitled two-solid part stopped
before saving. The worker's native geometry proof required exactly one visible
solid body. The separate STEP export from the active part wrote both solids and
left the source part untitled. See the [first-save evidence](../../evidence/2026-12-20-features-16-bore-a-rectangular-solid-with-temporary-bodies-native-first-save-csharp-34.json)
and [STEP export](../files/04-export-a-body-to-step.md).

## See also

- [features/14 — Join two solid bodies into one](14-combine-solid-bodies.md)
- [files/04 — Write a part to STEP](../files/04-export-a-body-to-step.md)
