---
id: G144
title: Saving a part view as PNG drops the zebra stripes; `SaveBMP` keeps them
always: false
members: [IModelDocExtension.SaveAs, IModelView.DisplayZebraStripes]
languages: [all]
---

With `IModelView.DisplayZebraStripes = True` (it reads back True) on a part,
`IModelDocExtension.SaveAs(path.png, 0, 3, null, out, out)` returned `True` and
wrote a shaded picture **without** the stripes; so did a `.jpg` three seconds
later. `IModelDoc2.SaveBMP(path, 0, 0)` wrote the graphics window as drawn,
stripes included (a 3440 × 1241 BMP); convert it yourself. To hide curves,
planes and sketches for the shot, `IModelDocExtension.SetUserPreferenceToggle(198,
0, True)` (`swViewDisplayHideAllTypes`, read from `swconst.tlb`), and put it back
after. SolidWorks 2026 (34.0.0), Plane-Builder probe run
`pz_capture-20261103-032233`; the stripes' presence and absence were judged by
looking at the files. Turning on zebra stripes and saving the window changes the
user's view: do it only on a document your program owns.
