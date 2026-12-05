---
id: G138
title: On the Right Plane, sketch x is model −Z
always: false
members: [ISketch.ModelToSketchTransform]
languages: [all]
---

A sketch on the Right Plane reads, through `ModelToSketchTransform` by columns
(§10), sketch x = model **−Z**, sketch y = +Y, normal +X. A point drawn at
sketch x = +60 mm is at model Z = −60. [surfacing/02](../entries/surfacing/02-axis-conventions.md)
said "Z right" until 2026-11-03; code written from that table puts a profile on
the Right Plane mirrored front to back. Put model points through the sketch's
own transform rather than mapping axes by hand. SolidWorks 2026 (34.0.0),
Plane-Builder probe run `p11_nose-20261103-035854`.
