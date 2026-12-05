---
id: G123
title: `SetSystemValue3(v, 2, [name])` does not set that configuration
always: false
members: [IDimension.SetSystemValue3, IDimension.GetSystemValue3]
languages: [all]
---

`IDimension.SetSystemValue3`'s second argument `2` is
`swSetValue_InAllConfigurations`; the name list does not narrow it. A distance
mate's dimension given four values in turn, each as `SetSystemValue3(v, 2,
[its configuration])`, read back by `GetSystemValue3(2, names)` as
`[0, 40.5, 0, 0]` mm: the last value, in the active configuration, and 0 for
the rest (§110). Use `3` with the names, or show each configuration and use `1`
with `None`, which put 55.5, 55.5, 48.0 and 40.5 mm where they belonged.
SolidWorks 2024 SP5 (32.5.0). See
[assemblies/13](../entries/assemblies/13-assembly-configurations-from-code.md#a-dimensions-value-in-this-configuration-or-in-all).
