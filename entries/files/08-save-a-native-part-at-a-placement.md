---
schema: 2
id: files-08-save-a-native-part-at-a-placement
title: Save a native part with geometry placed relative to its origin
answers: "How do I copy every solid from a loaded part, apply an installation transform, and save the result as a standalone native part?"
keywords: [native part, part origin, assembly origin, rigid placement, temporary body, multibody, transform, installed hardware, independent copy]
api: [IPartDoc.GetBodies2, IBody2.Copy, IMathUtility.CreateTransform, IBody2.ApplyTransform, IPartDoc.CreateFeatureFromBody3, IBody2.GetExtremePoint, IBody2.GetFaceCount, IModelDoc2.EditRebuild3, IModelDocExtension.SaveAs3, IAssemblyDoc.GetComponents, IComponent2.GetModelDoc2, IComponent2.Transform2, IFeature.SetSuppression2, IModelDoc2.Save3]
language: [csharp-standalone]
status: verified
verified_on: SolidWorks 2026 SP0 (34.0.0), C# through an unrestricted SW-Agent snippet
majors: [34]
evidence: [2026-12-20-files-08-save-a-native-part-at-a-placement-csharp-34, 2026-12-20-files-08-save-a-native-part-at-a-placement-csharp-34-assembly, 2026-12-20-files-08-save-a-native-part-at-a-placement-csharp-34-update, 2026-12-20-files-08-save-a-native-part-at-a-placement-csharp-34-move-copy-check]
recipe_status: null
recipe_evidence: []
superseded_by: null
---

# Save a native part with geometry placed relative to its origin

## What this is for

Create a standalone installation part whose native origin can be aligned with the assembly origin. Its geometry carries the placement. The source can be a part already loaded by an assembly, including a visibly unsaved import.

## The call sequence

1. Read the loaded source with `ISldWorks.GetOpenDocumentByName`. Read its solid bodies with `IPartDoc.GetBodies2(0, false)`.
2. For each source solid, call `IBody2.Copy` and apply the rigid transform to the temporary copy using `IBody2.ApplyTransform`. Supply a `MathTransform` from `IMathUtility.CreateTransform`. Its offsets are in metres.
3. In the new part created from a native part template, call `IPartDoc.CreateFeatureFromBody3` once per temporary solid. Pass `false` for `MakeRefSurface` and `swCreateFeatureBodyOpts_e.swCreateFeatureBodyCheck` for the options. Treat a null feature as a failure.
4. Read back the complete solid count and match each solid to the expected face count and six directional extrema. Rebuild the new part. Save it to a new `.SLDPRT` path through `IModelDocExtension.SaveAs3`, checking its return value, error code and final path.

The destination uses the template's origin. The files contain newly created imported-solid features. Original feature history, assembly mates and live links are outside the scope of this operation. The test covered solid bodies in one configuration and proper rotations.

## Evidence

SolidWorks 2026 SP0 produced three native parts containing four, four and seven solids. Each output solid matched the face count and six extrema of its transformed temporary copy within 0.1 μm. The source documents had no reported dirty-state change. All three output files saved with zero errors or warnings. A subsequent file-reference read reported zero external references for each output. A document health read reported no rebuild problems.

The isolated-part preflight stopped before dispatching the snippet in a session with unsaved imported documents. The passing run used the unrestricted SW-Agent route. The test demonstrates the SolidWorks calls under that route.

A separate run used an open assembly as the source. It read each direct part with `IComponent2.GetModelDoc2` and placed the temporary copies using `IComponent2.Transform2` plus the requested assembly-frame translation. Four occurrences with identity rotations and unit scale produced a reference-free native part with 26 solids. The assembled size was preserved and the bounding-box center landed at the requested location. This test covered direct part occurrences and translations.

## Updating a part that is already mated at its origin

For a single-configuration part containing four independent imported-solid features, the same technique also updated the existing file. Create the new imported-solid features first and confirm that both sets are present. Suppress the four prior features using `IFeature.SetSuppression2` for the current configuration. Rebuild and check that only the four intended solids are active, then save the part to its existing path with `IModelDoc2.Save3`. Check the assembly occurrences and their mates after rebuilding the assembly.

The run preserved the old imported features in a suppressed state. The two assembly occurrences were already located by coincident origin mates. Both mates and occurrence transforms read back at their baseline values. This test used origin mates. It supplies no evidence of face-mate remapping.

Two Move/Copy Body attempts on the same multibody input were rejected by geometry checks before saving. One attempt failed the stored-axis check. The other failed the final six-extrema comparison after separate rotations and a translation. Each attempt removed its trial features.

## See also

- [Body transform API](https://help.solidworks.com/2026/english/api/sldworksapi/SOLIDWORKS.Interop.sldworks~SOLIDWORKS.Interop.sldworks.IBody2~ApplyTransform.html)
- [Create imported feature from body API](https://help.solidworks.com/2026/English/api/sldworksapi/SOLIDWORKS.Interop.sldworks~SOLIDWORKS.Interop.sldworks.IPartDoc~CreateFeatureFromBody3.html)
