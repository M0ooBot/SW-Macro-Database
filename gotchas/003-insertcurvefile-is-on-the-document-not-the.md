---
id: G3
title: `InsertCurveFile` is on the document, not the feature manager
always: false
members: [InsertCurveFile]
languages: [all]
---

Calling it on `IFeatureManager` raises **error 438, object doesn't support
this property or method**, which reads like the method does not exist. It
does. It is on `IModelDoc2`.

From pywin32 the same mistake is `AttributeError: <unknown>.InsertCurveFile`,
and `GetIDsOfNames` on `IFeatureManager` refuses the name; on `IModelDoc2` it
returned True and made one `CurveInFile`. SolidWorks 2026 (34.0.0),
Plane-Builder probe run `pv1_facts-20261103-034206`.
