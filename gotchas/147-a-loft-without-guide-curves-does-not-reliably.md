---
id: G147
title: A loft without guide curves does not reliably follow reloaded profiles
always: false
members: [IFeatureManager.InsertProtrusionBlend2, LoadPointsFromFile]
languages: [all]
---

**Observed, cause not established.** A loft through two closed profiles and
nothing else, solid or surface, was reloaded in place from shape A to shape B
and back to A. Every curve's stored `PointArray` equalled its file, every
feature read `GetErrorCode2` 0 and `EditRebuild3` returned True — and the loft
was not back on A: up to **10.33 mm** off, the body 16,500 mm³ light.
`ForceRebuild3(False)`, and reopening the part and forcing a rebuild, changed
nothing. On a second pair of shapes it did not even follow A → B (0.83 mm off).
**The same loft with two guide curves through the profiles' own leading- and
trailing-edge rows came back exactly**: volume equal to 8e-11, in five
route-runs on both pairs. A Boundary Surface over the fuselage curves in the same
parts came back exactly every time; one with leading- and trailing-edge guides
over the fin came back to its own 0.03 mm.

Nothing reports this; only measuring the surface after the push does. Give a
loft that will be reloaded guide curves, and measure it after each push.
[curves/04](../entries/curves/04-reload-curve-in-place.md)'s "the loft followed"
was a loft with guides.

A related caution from the same runs: **fresh builds of the same files are not
bit-identical.** One combined part measured 5,479,315.146 and 5,479,316.598 mm³
built twice from the same curves (guided), and 5,479,200.165 and 5,479,276.9
unguided. Compare a reloaded part with a fresh build to about 2e-6, not 1e-9.
SolidWorks 2026 (34.0.0), Plane-Builder probe runs
`p12_junction-20261103-040514`, `-040701`, `-041027` (the failures),
`-044202` (the second pair, unguided), `-043842`, `-043955`, `-044130`,
`-041351` (guided). See [features/12](../entries/features/12-guided-loft.md).
