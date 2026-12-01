---
id: G130
title: `LoadFile4` from Python never returned on SolidWorks 2026 SP1.1, and the next import after an abandoned call crashed SolidWorks
always: false
members: [ISldWorks.LoadFile4]
languages: [pywin32]
---

On SolidWorks 2026 SP1.1 (34.1.1), from Python 3 over pywin32,
`ISldWorks.LoadFile4(path, "r", Nothing, err)` on a STEP file of one sheet body
(late-bound: `Nothing` passed as `VARIANT(VT_DISPATCH, None)` and `err` as
`VARIANT(VT_BYREF | VT_I4, 0)`; early-bound: `None` and `0`) **imported the file and never returned**:
SolidWorks showed the new part, stayed idle and answered other clients, and the
call was still blocked when a watchdog ended the script (after 300 s, 300 s
and 180 s). This
happened three times, late-bound (dynamic dispatch) and early-bound (a makepy
wrapper), with 3D Interconnect on and off.

Worse, after a caller had abandoned a hung `LoadFile4`, the **next**
`LoadFile4` in that SolidWorks session answered error 1 within 0.1 s and
SolidWorks crashed within a second (Application Error 1000, `c0000005` in
`mfc140u.dll`). Twice. A system option changed with `SetUserPreferenceToggle`
just before was back at its old value after the restart.

From compiled C# (early-bound .NET, one STA thread) on the same machine and
revision, `LoadFile4(path, "r", importStepData, ref err)`, with the
`ImportStepData` from `ISldWorks.GetImportFileData(path)`, returned in 2.2-5.6 s on
all 28 calls, over two runs. **Three things differ** between the routes: the
binding, the import data (`Nothing` against `ImportStepData`), and the host
(the C# ran in a worker with a COM message filter and a heartbeat that pumps
its thread during outgoing calls). These runs do not separate them. Until someone does: import STEP from compiled C# with
`GetImportFileData`'s data, and after any hung import restart SolidWorks before
the next one. See
[entries/files/01](../entries/files/01-batch-convert-step.md) and
[entries/surfacing/05](../entries/surfacing/05-replace-an-imported-body-in-place.md).
