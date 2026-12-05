---
id: G137
title: A closed curve file is periodic, and a corner at its seam is rounded away
always: false
members: [IModelDoc2.InsertCurveFile]
languages: [all]
---

Repeat the first row as the last and SolidWorks 2026 fits one **periodic**
cubic through the loop, not an open spline that happens to close. The seam is
always G2. So a corner placed at the seam row — a V keel, say — is not kept at
any angle: corners of 16–102° all came out with a 0.000° turn, the curve
swinging up to 0.88 mm outside the V, and a Boundary Surface over those sections
had no keel at all. A guide lying exactly on the corner did not help. Cut the
section at the corner into open pieces and join them, or end the file 0.0001 mm
short of closing (that gave a natural, clamped spline and kept the corner). Do
not assume a closed file's seam behaves like the end of an open one, in either
direction. SolidWorks 2026 (34.0.0), Plane-Builder probe runs
`p9_creases-20261103-040014` and `-043213`. See
[curves/01](../entries/curves/01-sldcrv-file-format.md#closed-curves).
