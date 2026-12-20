---
schema: 2
id: appearance-02-diagnose-the-viewport-background
title: Diagnose a mismatch between viewport background and the saved scene
answers: "Which SolidWorks background is actually being drawn when the saved document scene and the viewport look different?"
keywords: [SolidWorks viewport, document scene, background image, system colors, COLORREF, plain background, gradient, redraw, bitmap]
api: [ISldWorks.GetUserPreferenceIntegerValue, ISldWorks.GetUserPreferenceStringValue, ISldWorks.SetUserPreferenceIntegerValue, ISldWorks.SetUserPreferenceStringValue, IConfiguration.GetScene, ISwScene.GetP2SFileName, ISwScene.BackgroundType, ISwScene.BackgroundImage, IModelDoc2.SaveBMP, IModelDoc2.GraphicsRedraw2]
language: [csharp-standalone]
status: verified
verified_on: SolidWorks 2026 SP0 (34.0.0), C# through SW-Agent
majors: [34]
evidence: [2026-12-20-appearance-02-diagnose-the-viewport-background-csharp-34]
recipe_status: null
recipe_evidence: []
superseded_by: null
---

# Diagnose a mismatch between viewport background and the saved scene

## Read both levels

- Read the application mode with `ISldWorks.GetUserPreferenceIntegerValue` and `swUserPreferenceIntegerValue_e.swColorsBackgroundAppearance`. Mode 3 is document scene. Mode 2 is image file. Read `swSystemColorsViewportBackground` for the plain color. Its COLORREF packs red in the low byte, then green and blue.
- Read the scene from `IConfiguration.GetScene` for the active configuration of each open document being compared. Use `ISwScene.GetP2SFileName`, `BackgroundType` and `BackgroundImage` to find the scene and its configured image. Verify the image exists.
- Use `IModelDoc2.SaveBMP` on the active document to sample the pixels the viewport displays. A width and height of zero use the current window size. A second capture after `IModelDoc2.GraphicsRedraw2` tests whether a redraw changes the result.

## Isolate the image from the scene

When a temporary global preference test is acceptable, save the previous mode and image path. Set `swColorsBackgroundImageFile` using `ISldWorks.SetUserPreferenceStringValue`, then set `swColorsBackgroundAppearance` to image-file mode. Draw and capture the result. Restore both preferences in a finally block and read them back. Compare the restored scene with the direct-image capture. This test changes global display preferences for its duration.

## Evidence

On SolidWorks 2026 SP0, the saved scene in three open documents referenced the same installed image. With document-scene mode selected, bitmap samples before and after redraw all matched the exact RGB value of the global plain viewport color. Direct image-file mode displayed a gradient when pointed at that same existing asset. Upon restoring the old preferences, the active view again displayed the flat color. SW-Agent reported no edited or saved CAD documents. The test isolates a difference between the scene and direct-image display paths in this session. The trigger for the mismatch was not established.

## See also

- [System Colors API options](https://help.solidworks.com/2026/English/api/swconst/SO_Colors.htm)
- [Scene API members](https://help.solidworks.com/2026/English/api/sldworksapi/SolidWorks.Interop.sldworks~SolidWorks.Interop.sldworks.ISwScene_members.html)
