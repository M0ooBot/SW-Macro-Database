---
id: G149
title: Pack and Go from the API mirrors the whole source path when a document lies outside the assembly's folder
always: false
members: [IPackAndGo.FlattenToSingleFolder, IPackAndGo.SetSaveToName, IPackAndGo.SetDocumentSaveToNames, IModelDocExtension.SavePackAndGo]
languages: [all]
---

`IModelDocExtension.GetPackAndGo` on an open assembly with 90 document names,
`FlattenToSingleFolder = false` and `SetSaveToName(true, folder)`:
`SavePackAndGo` returned 89 zeros and wrote every file under
`folder\<source path below the drive letter>\…`, for example
`folder\Users\…\<project>\Modules\…` instead of `folder\Modules\…`. Two of the
90 names from `GetDocumentNames` lay outside the assembly's folder: the STEP file
a part had been imported from, in another folder, and a virtual component's
temporary path. Every other document was under the assembly's folder.

`SetDocumentSaveToNames` with an array of 90 full paths, built from
`GetDocumentSaveToNames` with that prefix removed, returned **false**, both with
the destination folders absent and with them created first; `SavePackAndGo`
then wrote the drive-rooted layout again. With `SetDocumentSaveToNames` failed
and no `SetSaveToName` call, `SavePackAndGo` returned a single element, 2, and
wrote nothing.

What worked: let it write the deep tree, move the subtree below the project
folder up to the destination root, and delete the copied STEP file. The relative
layout is kept, so the references still resolve: the moved copy, opened with all
other documents closed, loaded its 87 SolidWorks documents from inside the
destination, 248 components and none unresolved. **Open:** whether the outside
STEP name, the virtual component, or both make the root the drive and make
`SetDocumentSaveToNames` refuse. SolidWorks 2024 SP5 (32.5.0), 2026-12-08.
