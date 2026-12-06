---
id: G14
title: Inserting a curve does not add it to your surface
always: false
members: [InsertCurveFile]
languages: [all]
---

`InsertCurveFile` creates the curve and stops. Adding it to a boundary surface
or loft is still a human job. (Making a *new* loft over curves from code is
not: [features/12](../entries/features/12-guided-loft.md), since 2026-09-16.
Adding a curve to a surface or loft that already exists still is.) An automatic insert therefore leaves a curve that
looks connected and is not, which is a quieter failure than a missing curve.
This is why insertion should be opt-in.

A Boundary Surface made from code is no exception. Its feature data
(`IBoundaryBossFeatureData`) lists the curves as `D1Curves` / `D2Curves`, but
36 puts of a longer or shorter array from late-bound Python were ignored, and
committing the data capped the surface (§134). Early binding, VBA and arrays from
the selection manager were not tried. Deleting the surface and inserting it
again from code with the new lists works (0.4 s), and takes anything built on
it along. SolidWorks 2026 (34.0.0), run `p10c_modify-20261103-042939`. See
[surfacing/06](../entries/surfacing/06-boundary-surface-from-code.md).
