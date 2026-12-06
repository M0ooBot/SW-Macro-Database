---
id: G143
title: An extrusion kept as its own body is typed `ICE`, like a cut
always: false
members: [IFeature.GetTypeName2, IFeatureManager.FeatureExtrusion3]
languages: [all]
---

`FeatureExtrusion3` with Merge (the eighteenth argument) `False`, made while
another solid body existed, reported `GetTypeName2` **`ICE`** — the type name
a cut extrude has — and still added a solid body. The first such extrusion in
the part, made with no body there yet, was `Extrusion`. Code that tells bosses
from cuts by type name, or finds "the extrusions", gets these wrong. Ask the
feature for its faces and bodies instead
([reading/19](../entries/reading/19-bodies-of-a-feature-and-their-tessellation.md)).
SolidWorks 2026 (34.0.0), Plane-Builder probe run `p6_bodies-20261103-041508`.
