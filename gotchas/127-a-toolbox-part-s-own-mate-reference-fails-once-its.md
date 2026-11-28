---
id: G127
title: A Toolbox part's own mate reference fails once its face changes, and the component shows error 51
always: false
members: [IFeature.GetErrorCode2, IModelDoc2.EditDelete]
languages: [all]
---

A Toolbox part carries a `MateReference` feature (`GetTypeName2`
`PosGroupFolder`, in a `MateReferences` folder). After a copy's bore was
changed, the part's feature walk read it at error 51, and the **assembly's**
walk read the component itself as a `Reference` feature at error 51, while every
mate read clean. Deleting the part's `MateReference` (`FeatureByName`,
`Select2`, `EditDelete()`) cleared both. SolidWorks 2024 SP5 (32.5.0). See
[assemblies/09](../entries/assemblies/09-keep-an-edited-toolbox-copy.md#the-toolbox-mate-reference-that-failed-afterwards).
