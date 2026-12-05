---
id: G132
title: `InsertReferencePoint` along a curve by percentage takes 0 to 100, and 0.5 puts the point at 0.5 %
always: false
members: [IFeatureManager.InsertReferencePoint]
languages: [all]
---

`IFeatureManager.InsertReferencePoint(swRefPointAlongCurve, swRefPointAlongCurvePercentage, value, 1)`
on a selected edge, SolidWorks 2026 SP1.1 (34.1.1), compiled C#: with `value`
**0.5** it made a reference point without complaint, 0.0050 of the way along the
edge by arc length (22.5 mm from the midpoint); with **50** it made one at
0.50000000 of the way, 1e-7 mm from the edge's midpoint. The value is a
percentage, not a fraction, and a fraction is accepted silently. Read the point
back (`IRefPoint.GetRefPoint` from `GetSpecificFeature2`, metres) and check it
against the edge. See
[entries/surfacing/05](../entries/surfacing/05-replace-an-imported-body-in-place.md).
