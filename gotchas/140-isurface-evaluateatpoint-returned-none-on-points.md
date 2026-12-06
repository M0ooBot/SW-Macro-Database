---
id: G140
title: `ISurface.EvaluateAtPoint` returned `None` on points off the face's own edge
always: false
members: [ISurface.EvaluateAtPoint]
languages: [all]
---

Points read off an edge's curve (`IEdge.GetCurve`, `GetCurveParams2`,
`ICurve.Evaluate2`) and handed to `ISurface.EvaluateAtPoint` of a face that edge
bounds came back `None`, and the code that indexed the result
raised `TypeError: 'NoneType' object is not subscriptable`. Projecting each
point onto the face first with `IFace2.GetClosestPointOn`, and evaluating
there, worked. Check for `None` before indexing anything `EvaluateAtPoint`
returns. Why those points were refused (a tolerance, or the edge lying on the
face's boundary) was not established. SolidWorks 2026 (34.0.0), Plane-Builder
probe run `p11_nose-20261103-034016`.
