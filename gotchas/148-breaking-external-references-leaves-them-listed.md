---
id: G148
title: Breaking external references leaves them listed; the status changes, not the count
always: false
members: [IModelDoc2.BreakAllExternalReferences, IModelDocExtension.ListExternalFileReferencesCount, IModelDocExtension.ListExternalFileReferences, IModelDocExtension.BreakAllExternalFileReferences2, IModelDoc2.LockAllExternalReferences]
languages: [all]
---

Three parts in an open assembly each had one in-context reference to another
assembly. `IModelDocExtension.ListExternalFileReferences` listed each as a
sketch feature with data type `Point` or `Derived Profile`, and its status
out-array read **4, 4 and 3**. `IModelDoc2.BreakAllExternalReferences()` on each
part, reached through `IComponent2.GetModelDoc2`, returned without error, and
`ListExternalFileReferencesCount()` **still read 1** on each, which looks as if
nothing happened. The status out-array then read **0** for all three.

Running it again with each part active in its own window (`ActivateDoc3`), then
`IModelDocExtension.BreakAllExternalFileReferences2(true)` and
`IModelDoc2.LockAllExternalReferences()`, changed nothing further: count 1,
status 0. The parts rebuilt with no rebuild issues. A copy of the assembly,
opened with every other document closed, loaded none of the referenced
assemblies (none had loaded in that session before the break either).

Judge a break by the status out-array, not by the count: a broken reference
stays listed. **Open:** what each status value means; the values were only
observed, not looked up. SolidWorks 2024 SP5 (32.5.0), 2026-12-08.
