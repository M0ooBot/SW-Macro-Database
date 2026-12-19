---
schema: 2
id: features-16-place-a-solid-with-move-copy-body
title: Place a solid with Move/Copy Body and verify the rotation axes
answers: "How do I rotate and translate an imported solid about the part origin and check which axes InsertMoveCopyBody2 actually used?"
keywords: [InsertMoveCopyBody2, MoveCopyBody, Move Copy Body, RotAngleX, RotAngleY, TransformZ, mark 1, rotation axis, translate, part origin]
api: [IFeatureManager.InsertMoveCopyBody2, IBody2.Select2, ISelectionMgr.CreateSelectData, IMoveCopyBodyFeatureData.TransformType, IMoveCopyBodyFeatureData.TransformZ, IBody2.GetExtremePoint]
language: []
status: verified
verified_on: SolidWorks 2026 SP0 (revision 34.0.0)
majors: [34]
evidence: []
recipe_status: null
recipe_evidence: []
superseded_by: null
---

# Place a solid with Move/Copy Body and verify the rotation axes

Use one Move/Copy Body feature per rotation and a separate feature for the
translation. Clear the selection before each feature. Fetch the current
solid through IPartDoc.GetBodies2 and select it with IBody2.Select2 using
mark 1 from ISelectionMgr.CreateSelectData. Use metres for the displacement
and radians for the angles. The last two arguments were false and 1, so the
features moved the existing solid.

The documented first rotation-angle slot is RotAngleX. In the C# interop run
on 34.0.0, setting just that slot to -π/2 with a zero pivot created a feature
whose IMoveCopyBodyFeatureData readback had TransformX and TransformY at
zero and TransformZ at -π/2. The second angle slot read back as TransformY.
The third angle slot was left at zero throughout. The result applies to this
build and numeric origin-based call.

The successful placement called InsertMoveCopyBody2 in this order after
reselecting the solid each time. The arguments below are the exact values
of the three calls.

    (0, 0, 0, 0, 0, 0, 0, 0, -Math.PI / 2, 0, false, 1)
    (0, 0, 0, 0, 0, 0, 0, -Math.PI / 2, 0, 0, false, 1)
    (0, 0.016, -0.3237, 0, 0, 0, 0, 0, 0, 0, false, 1)

For your own transform, read back the stored rotation and check a known
axis and an asymmetric landmark in the result. A clean rebuild alone
missed the wrong orientation on the first attempt. The [API help for
InsertMoveCopyBody2](https://help.solidworks.com/2025/English/api/sldworksapi/SolidWorks.Interop.sldworks~SolidWorks.Interop.sldworks.IFeatureManager~InsertMoveCopyBody2.html)
lists the selection marks and requires separate calls for translation and
rotation. See [G44](../../gotchas/044-a-move-copy-body-turn-records-no-dimension-so-no.md)
for the separate limitation on driving the rotation with an equation.

## Evidence

On SolidWorks 2026 SP0, the first attempt rotated the shaft into the Y
direction when the desired direction was Z. The checked bounds prevented a
save. With a Y rotation followed by a Z rotation and then translation,
the same 363-face solid rebuilt without feature errors or warnings. The
shaft lay on the expected Z-parallel line and the mounting plane and all
six extreme coordinates matched the target within 0.0001 mm. The saved
part still reported the three expected feature transforms.

[Passing placement](../../evidence/2026-12-19-features-16-place-a-solid-with-move-copy-body-csharp-34.json) · [Axis mismatch](../../evidence/2026-12-19-features-16-place-a-solid-with-move-copy-body-csharp-34-axis-mismatch.json)
