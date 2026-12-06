---
id: G65
title: A round nose cut into two curves comes out a wedge
always: false
members: []
languages: [all]
---

Each half of a Curve Through XYZ Points is a natural spline with zero
curvature at its ends, so a smooth nose split into upper and lower curves
flattens where they meet: a loft through such sections was 0.36 mm off at the
nose and 0.5 % light. Draw a smooth nose as one curve; cut only where there is
a real corner. SolidWorks 2026 SP0.0. See
[surfacing/03](../entries/surfacing/03-how-a-loft-fills-between-profiles.md).

**This applies to open curve files only.** A closed file, first row repeated as
the last, is drawn as a periodic spline with no ends, so its seam is smooth
(§137). Every piece of a composite is open, though, so every cut pays it, and it
is more than a flat spot: the two natural ends lean in and the joint is a
**kink**. Cutting a smooth 15–22 mm radius at a sample point turned 23.0° at
about 9 mm point spacing, 10.3° at 4.4 mm, 1.21° at 0.54 mm and 0.30° at
0.135 mm, roughly linear in the spacing, with the curvature at the joint exactly
0 every time. At a real corner with curved sides it makes the corner wrong: a
23.9° chine came out 30.2°. Pack points toward every cut on both sides.
SolidWorks 2026 (34.0.0), Plane-Builder probe runs `p9_creases-20261103-040649`
and `-040239`. See [curves/06](../entries/curves/06-composite-curve.md#a-composites-corner-is-set-by-its-pieces-ends).
A profile converted into a sketch from an open curve file keeps the zero end
curvature: [features/13](../entries/features/13-surface-revolve-from-an-imported-curve.md).
