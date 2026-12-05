---
id: G142
title: An extrusion from a plane offset to −Z still grows toward +Z
always: false
members: [IFeatureManager.FeatureExtrusion3, IFeatureManager.InsertRefPlane]
languages: [all]
---

`InsertRefPlane(8 | 256, d, …)` from the Front plane puts the plane at Z = −d,
but its sketch still faces +Z, and `FeatureExtrusion3` with the arguments of
[features/01](../entries/features/01-boss-extrude.md) extrudes along the sketch
normal. A box sketched at Z = −150 to be 200 mm deep came out from −150 to
**+50**, out through the front of the part, with no error. The flip moves the
plane; it does not turn its sketch over. Sketch on the face the body grows away
from in +Z, or check a body's extent after making it. SolidWorks 2026
(34.0.0), Plane-Builder probe runs `p6_bodies-20261103-041327` and `-041508`.
