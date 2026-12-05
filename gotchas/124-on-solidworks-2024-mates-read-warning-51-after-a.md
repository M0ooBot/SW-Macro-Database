---
id: G124
title: On SolidWorks 2024, mates read warning 51 after a drag, and a flexible sub-assembly can keep one
always: false
members: [IDragOperator.Drag, IFeature.GetErrorCode2, IComponent2.Solving]
languages: [all]
---

A drag with the drag operator that did carry through a differential's gear
mates left every mate of the parts it moved at `GetErrorCode2` 51 with the
warning flag `True` (eleven mates, and twenty with a lock engaged); putting
the recorded frames back and `EditRebuild3` cleared them all. In a top
assembly, a flexible sub-assembly's component stayed in What's Wrong with 51
(warning) after failed mates near it were deleted; `ForceRebuild3(True)` did
not clear it, and putting its `IComponent2.Solving` to rigid and back to
flexible did, **but re-solved its parts to other angles** (175.9°) until their
frames were put back. As in §95, 51 is the number 2024 gives for many mate
states; read the warning flag, and record frames before anything that solves.
SolidWorks 2024 SP5 (32.5.0). See
[assemblies/05](../entries/assemblies/05-test-motion-with-the-drag-operator.md#a-bevel-differential-and-a-planetary-on-2024)
and [assemblies/18](../entries/assemblies/18-flexible-sub-assemblies.md).
