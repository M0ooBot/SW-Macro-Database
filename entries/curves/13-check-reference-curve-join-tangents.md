---
schema: 2
id: curves-13-check-reference-curve-join-tangents
title: Check where two native reference curves meet and compare their tangents
answers: "How can I verify the join position and tangent direction after importing an XYZ points curve that should meet another SolidWorks curve?"
keywords: [reference curve, curve through XYZ points, tangent, join gap, imported spline, GetClosestPointOn, Evaluate2, derivative, G1]
api: [IFeature.GetSpecificFeature2, IReferenceCurve.GetSegments, IEdge.GetCurve, ICurve.GetClosestPointOn, ICurve.Evaluate2]
language: [csharp-standalone]
status: verified
verified_on: SolidWorks 2026 SP0 (34.0.0), C# via SW-Agent
majors: [34]
evidence: [2026-12-20-curves-13-check-reference-curve-join-tangents-csharp-34]
recipe_status: null
recipe_evidence: []
superseded_by: null
---

# Check where two native reference curves meet and compare their tangents

## Read the CAD curves

For a native Curve Through XYZ Points feature with a single edge, get its reference-curve interface from `IFeature.GetSpecificFeature2`, then its edge from `IReferenceCurve.GetSegments` and its curve from `IEdge.GetCurve`.

Project the intended join point independently onto each curve with `ICurve.GetClosestPointOn`. Coordinates are in metres. The result contains the projected XYZ and a parameter at index 3. Check that both projections are close to the intended point and to one another.

Call `ICurve.Evaluate2` at the projected parameter with one derivative requested. The first three values are the point and the next three are the first derivative. Normalize the two derivatives and take the arccosine of their absolute dot product to compare tangent **lines** regardless of edge direction. For tangent **vectors** with a required direction, orient the derivatives before comparing. A spatial gap and an angular error are different checks.

This approach verifies the imported geometry in the document. An unconstrained XYZ spline can drift from the designed endpoint slope. The check supplies a measured tolerance. For a strict associative tangent relation, use a feature or relation that constrains the join.

## Evidence

On SolidWorks 2026 SP0, two single-edge XYZ splines each joined an existing XYZ curve at two locations. The four join gaps were below 0.001 mm and the largest measured tangent error was below 0.020 degrees. A live edit preserved the saved files, and the containing part rebuilt without reported feature errors.

## See also

- [Closest point on a curve](https://help.solidworks.com/2025/english/api/sldworksapi/SOLIDWORKS.Interop.sldworks~SolidWorks.Interop.sldworks.ICurve~GetClosestPointOn.html)
- [Inserting a native XYZ curve from a file](02-insert-curve-from-file.md)
