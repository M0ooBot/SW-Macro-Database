---
schema: 2
id: files-07-export-a-part-to-stl-natively
title: Export a part to STL with SolidWorks' own translator
answers: "How do I save a part as STL through SolidWorks' native Save As from code, and why did I get one STL per assembly component instead?"
keywords: [STL, native STL export, SaveAs3, save as STL, binary STL, 3D printing, active document, ActivateDoc, ActiveDoc, one STL per assembly component, in-context reference, hidden assembly, DispatchEx, separate instance, STEP export, millimetres, positive space]
api: [IModelDoc2.SaveAs3, ISldWorks.OpenDoc, ISldWorks.ActivateDoc, ISldWorks.ActiveDoc, ISldWorks.GetDocuments, ISldWorks.CloseDoc, ISldWorks.CloseAllDocuments, ISldWorks.GetProcessID, ISldWorks.ExitApp]
language: [python]
status: verified
verified_on: SolidWorks 2026 (34.0.0), Python (pywin32 dynamic dispatch), in a separate instance started with DispatchEx
majors: [34]
evidence: [2026-12-04-files-07-export-a-part-to-stl-natively-python-34]
recipe_status: null
recipe_evidence: []
superseded_by: null
---

# Export a part to STL with SolidWorks' own translator

## What this is for

You want STL files from parts through SolidWorks' own STL translator, the one
File > Save As > STL uses, so the mesh follows the session's STL settings
(unit, binary or ASCII, resolution) exactly as a manual export would. The call
is the same `SaveAs3` that writes STEP. The catch: the STL translator writes
the **active** document, which is not always the document you called
`SaveAs3` on. When a part is loaded through an assembly, you get one STL per
assembly component and no file at the path you asked for.

## The call

The code that ran: Python, pywin32 dynamic dispatch, against a separate
SolidWorks it starts and always closes. Paths are placeholders.

```python
import os, sys, time, subprocess
import pythoncom, win32com.client

def val(x):
    # Dynamic dispatch exposes zero-argument members as properties (GOTCHAS §5).
    return x() if callable(x) else x

def sw_pids():
    r = subprocess.run(['tasklist', '/FI', 'IMAGENAME eq SLDWORKS.exe', '/FO', 'CSV', '/NH'],
                       capture_output=True, text=True).stdout
    return {int(l.split('","')[1]) for l in r.strip().splitlines() if l.startswith('"')}

PARTS = [r'C:\path\to\part_a.SLDPRT', r'C:\path\to\part_b.SLDPRT']
OUT = r'C:\path\to\export'

before = sw_pids()
pythoncom.CoInitialize()
sw = None; pid = None
try:
    sw = win32com.client.DispatchEx('SldWorks.Application')
    pid = val(sw.GetProcessID)
    if pid in before:
        pid = None
        raise SystemExit('ABORT: attached to an existing session; doing nothing')
    sw.Visible = False
    for path in PARTS:
        nm = os.path.splitext(os.path.basename(path))[0]
        doc = sw.OpenDoc(path, 1)                      # 1 = part
        if doc is None:
            print('FAIL open', nm); continue
        title = val(doc.GetTitle)
        e1 = doc.SaveAs3(os.path.join(OUT, nm + '.STEP'), 0, 3)   # 0 current version, 3 = silent + copy
        sw.ActivateDoc(title)                          # the STL translator writes the ACTIVE document
        active = val(sw.ActiveDoc.GetTitle)
        if active != title:
            print('FAIL', nm, 'active doc is', active)
        else:
            e2 = doc.SaveAs3(os.path.join(OUT, nm + '.STL'), 0, 3)
            print(nm, 'STEP err', e1, 'STL err', e2)
        sw.CloseAllDocuments(True)                     # this instance holds nothing of the user's
finally:
    if pid is not None:
        try: sw.ExitApp()
        except Exception as e: print('ExitApp:', e)
    time.sleep(4)
    for p in sw_pids() - before:
        subprocess.run(['taskkill', '/PID', str(p), '/F'], capture_output=True)
```

- **IModelDoc2.SaveAs3**(NewName, SaveAsVersion, Options) picks the format from
  the extension. `0` is the current version; `3` is silent (1) plus copy (2), so the
  open part keeps its own name and nothing is saved over it. It returned `0` for
  every STEP and STL written. It overwrites an existing file without a word
  ([GOTCHAS §34](../../gotchas/034-saveas3-overwrites-an-existing-file-without-a.md)).
- **ISldWorks.ActivateDoc**(title) makes the part active. Check **ISldWorks.ActiveDoc**
  afterwards: compare titles before writing the STL.
- STL has no units field. Under the session's STL settings the files came out
  binary (length exactly 84 + 50 × triangle count) in **millimetres**, and every
  axis whose minimum was negative was shifted to start at 0. An axis already
  positive was left alone. Those settings were not read from code, so check
  yours before trusting the unit or the placement.
- `CloseAllDocuments` is safe here only because the instance was started for
  this job. Never call it on someone's session.

## Why it is not obvious

**The STL went to the active document; the STEP did not.** In one run of eight
parts, the third part carried an in-context reference to an assembly.
`OpenDoc` on it loaded that assembly and all its components, invisibly. After
`CloseDoc` on the third part (which stayed open, because the loaded assembly
referenced it), `ActiveDoc` was the assembly. `OpenDoc` on each later part,
already loaded through the assembly, returned the part but did not activate it.
For each of those five, `doc.SaveAs3(…\\x.STL, 0, 3)` returned `0` but wrote
**no file at the requested path**. It wrote twelve files named
`x - <component>-<n>.STL` instead, one per assembly component, which is the
assembly's STL export. The `.STEP` call on the same `doc`, a moment earlier,
wrote a single solid of the right part. With `ActivateDoc` and the title check
in front, each wrote one STL of its own part. See
[GOTCHAS §128](../../gotchas/128-native-stl-export-writes-the-active-document.md).

How to notice: list the output folder after each export. A `" - "` in an STL
name, or a missing file at the exact path you passed, means the wrong document
was exported. Ignore the return code: it was `0` either way.

**The unversioned ProgID may not start the SolidWorks you are running.**
`DispatchEx('SldWorks.Application')` started a hidden SolidWorks 2026
(34.0.0) on a machine whose open session was 2024 (32.5.0). The export was fine,
but the files were opened by 2026. The sources were not saved (`copy` flag,
then a discarding close), and their modification times did not change.
`GetActiveObject('SldWorks.Application')` from PowerShell could not see the
running 2024 session (`0x800401E3`, MK_E_UNAVAILABLE), and PowerShell's
`New-Object -ComObject` started a new instance too. Read
`RevisionNumber` first if the version matters; see
[connect/05](../connect/05-choosing-among-versions.md) and
[GOTCHAS §1](../../GOTCHAS.md).

**A started instance outlives a script that throws.** Two early attempts died
before `ExitApp`: one on `GetProcessID()` called as a method under dynamic
dispatch, the other in PowerShell with `TYPE_E_ELEMENTNOTFOUND`. Each left a
hidden, windowless SLDWORKS.exe running. Start the instance inside `try`, and
in `finally` end every SLDWORKS process that was not running before the script
began.

## What it does not do

- Session-only STL settings (unit, binary or ASCII, resolution, translation to
  positive space) were not set or read from code. They are user preferences.
  Which toggles control them, and their constants, is not recorded here: look
  them up before writing to them, and restore them afterwards.
- Run on 2026 only. Whether 2024's translator behaves the same with an assembly
  active is open. Settling it needs the same replay on a 2024 instance.
- The run used `IModelDoc2.SaveAs3`. Whether the active-document rule also
  holds for `IModelDocExtension.SaveAs3` was not tested.
- For a part loaded through an assembly where activating it is not an option
  (someone's live session), mesh the bodies yourself:
  [files/06](06-export-loaded-solid-part-to-stl.md).

## Evidence

SolidWorks 2026 (34.0.0), Python 3.13 with pywin32, a separate instance started
with `DispatchEx`. Two runs:

- **Export run:** eight parts, one after another, each saved to STEP and STL with
  `SaveAs3(path, 0, 3)`, all returning `0`. Every STEP held exactly one
  `MANIFOLD_SOLID_BREP` of its own part. Five STL calls each produced twelve
  `<stem> - <component>-<n>.STL` files and nothing at the requested path. Re-run
  with `ActivateDoc` and the `ActiveDoc` title check, each produced one binary
  STL: 1,404 to 6,264 triangles, file length 84 + 50 × count, extents matching the
  part's own bounding box in millimetres.
- **Replay probe**, same sequence, logging `GetDocuments` and `ActiveDoc` around
  each call. After the in-context part opened, ten documents were loaded,
  including the assembly. From the next part on, `ActiveDoc` was the assembly
  before both the STEP and the STL calls. The STL folder held twelve files for
  each of the five later parts, and one file for each part exported while it was
  itself active.
- **The code above, run as written** with two real paths, the in-context part
  first: one STEP and one STL per part, each STL at its exact path, no
  per-component files, and no SLDWORKS process left afterwards.

## See also

- [files/06 — Export a loaded solid part as binary STL](06-export-loaded-solid-part-to-stl.md)
- [files/04 — Write one body of a part to STEP](04-export-a-body-to-step.md)
- [connect/02 — Attach from Python](../connect/02-attach-from-python.md)
- [connect/05 — Choosing among several installed versions](../connect/05-choosing-among-versions.md)
- [connect/09 — Launch versus attach](../connect/09-launch-versus-attach.md)
- [GOTCHAS §128](../../gotchas/128-native-stl-export-writes-the-active-document.md), [§34](../../gotchas/034-saveas3-overwrites-an-existing-file-without-a.md), [§5](../../gotchas/005-in-late-bound-com-a-zero-argument-method-is-a.md)
