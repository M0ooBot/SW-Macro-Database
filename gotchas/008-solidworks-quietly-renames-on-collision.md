---
id: G8
title: SolidWorks quietly renames on collision
always: true
members: [Name]
languages: [all]
---

Set `feature.Name = "S9"` when an `S9` already exists and you get `S91` or
similar, with no error. A record holding a name that does not exist is a
silent failure. On SolidWorks 2026 (34.0.0) the rename was simply dropped: a
curve renamed to a name another curve held kept its **default** name,
`Curve8`, again with no error, and `FeatureByName` still found the other one
(Plane-Builder probe run `pv1_facts-20261103-034206`). **Always read the name
back:**

```python
feature.Name = new
return str(call(feature, "Name"))
```
