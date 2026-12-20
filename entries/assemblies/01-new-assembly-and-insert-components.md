---
schema: 2
id: assemblies-01-new-assembly-and-insert-components
title: Make an assembly and insert saved parts as components
answers: "How do I make a new assembly and insert saved parts into it as components from code?"
keywords: [AddComponents3, explicit transforms, assembly, AddComponent5, insert component, component name -1, Name2, Transform2, ArrayData, IsFixed, FixComponent, fixed on insert, first component fixed, asmdot, assembly template, component position, AddComponent5 returns None, insert a closed part, swFileWithSameTitleAlreadyOpen, 65536, same file name, GetComponentByName, move a fixed component, replace component, ReplaceComponents2, keep mates, re-attach mates, swap a part for an edited copy, SaveAs3 copy, swSaveAsOptions_Copy]
api: [IAssemblyDoc.AddComponents3, ISldWorks.NewDocument, IAssemblyDoc.AddComponent5, IComponent2.Name2, IComponent2.Transform2, IComponent2.IsFixed, IComponent2.Select4, IAssemblyDoc.FixComponent, IAssemblyDoc.GetComponentByName, ISldWorks.OpenDoc6, IAssemblyDoc.ReplaceComponents2, IModelDocExtension.SaveAs3, ISldWorks.OpenDoc7]
language: [python]
status: verified
verified_on: SolidWorks 2026 (revision 34.0.0); inserting a closed part, a fixed component's put, and the template's effect on fixing also on 34.1.1 and SolidWorks 2024 SP5 (32.5.0); replacing a component with an edited copy on SolidWorks 2024 SP5 only
majors: [32, 34]
evidence: []
recipe_status: null
recipe_evidence: []
superseded_by: null
---

# Make an assembly and insert saved parts as components

## What this is for

Putting parts together: a gear pair, a fixture, anything with more than one
body that moves. From code that is a new assembly document, a saved file for
each part, and one `AddComponent5` per instance. This entry covers those, how
to read where a component landed, and what state the first one is in.

## The call

The assembly probe, which ran on SolidWorks 2026. `sc.*` helpers are in
[`scaffold.py`](../../code/python/gear_generator/probe/scaffold.py): `new_document`
is `ISldWorks.NewDocument(template, 0, 0, 0)`, `null()` a typed null dispatch
and `out_long()` a by-reference integer
([connect/02](../connect/02-attach-from-python.md)).

**Save each part first.** `AddComponent5` takes a path.

```python
def _part_with_axis(px: Px, folder: str, stem: str) -> Tuple[Any, str]:
    """A saved r 20 x 10 mm cylinder with a Gear Axis, left open."""
    path = os.path.join(folder, f"{stem}.SLDPRT")
    if os.path.exists(path):
        raise Require(f"{path} already exists.")
    doc = sc.new_document(px)
    _blank(px, doc)
    if not (sc.select_plane(doc, 2) and sc.select_plane(doc, 3, append=True)):
        raise Require("Planes 2 and 3 could not be selected for the axis.")
    before = sc.feature_names(doc)
    call(doc, "InsertAxis2", True)
    call(doc, "ClearSelection2", True)
    sc.feature_by_name(doc, sc.new_features(doc, before)[0][0]).Name = "Gear Axis"
    result = call(sc.extension(doc), "SaveAs3", path, 0, SAVE_AS_SILENT, sc.null(), sc.null(), sc.out_long(),
                  sc.out_long())
    px.shared.setdefault("created", []).append(str(call(doc, "GetTitle")))
    if not os.path.isfile(path):
        raise Require(f"{stem} did not save: {result!r}")
    return doc, path
```

**Then the assembly, its units, and the components:**

```python
asm = sc.new_document(px, sc.SW_DOC_ASSEMBLY)
try:
    ext = sc.extension(asm)
    linear = int(call(ext, "GetUserPreferenceInteger", sc.SW_UNITS_LINEAR, 0))
    if linear != sc.SW_MM:
        call(ext, "SetUserPreferenceInteger", sc.SW_UNIT_SYSTEM, 0, sc.SW_UNIT_SYSTEM_MMGS)
    px.fact("assembly_units_before_setting", linear)
    px.check(int(call(asm, "GetType")) == sc.SW_DOC_ASSEMBLY, "NewDocument from the assembly template is an assembly")

    got, first = px.attempt("AddComponent5(part A at the origin)",
                            lambda: call(asm, "AddComponent5", path_a, 0, "", False, "", 0.0, 0.0, 0.0))
    got2, second = px.attempt("AddComponent5(part B at 60 mm)",
                              lambda: call(asm, "AddComponent5", path_b, 0, "", False, "", CENTRE / sc.MM, 0.0, 0.0))
    px.require(got and got2 and first is not None and second is not None, "both components are inserted")
    names = (str(call(first, "Name2")), str(call(second, "Name2")))
    px.fact("component_names", names)
    px.fact("component_b_translation_mm_as_inserted", _translation_mm(second))

    got, fixed = px.attempt("IsFixed of the first component", lambda: call(first, "IsFixed"))
    px.fact("first_component_fixed_on_insert", fixed if got else "raised")
    call(asm, "ClearSelection2", True)
    px.require(bool(call(first, "Select4", False, sc.null(), False)), "the first component selects")
    # FixComponent takes no arguments, so call() would only fetch it: an earlier
    # version of this probe got back a bound method and never ran it.
    got, _ = px.attempt("FixComponent() on the already fixed first component", lambda: asm.FixComponent())
    call(asm, "ClearSelection2", True)
    px.check(bool(call(first, "IsFixed")), "the first component is fixed")
```

**Fixing a component that floats** — at the end of the same probe, after the
mates ([assemblies/02](02-mates-from-code.md)), on the second component:

```python
    if not with_link:
        # Last, because a fixed second component would fight its mates.
        px.fact("second_component_fixed_before_fix_component", bool(call(second, "IsFixed")))
        call(asm, "ClearSelection2", True)
        px.require(bool(call(second, "Select4", False, sc.null(), False)), "the second component selects")
        got, _ = px.attempt("FixComponent() on the free second component", lambda: asm.FixComponent())
        call(asm, "ClearSelection2", True)
        fixed = bool(call(second, "IsFixed"))
        px.fact("second_component_fixed_after_fix_component", fixed)
        px.check(got and fixed, "FixComponent() fixes the selected component")
```

The tool's own form, which skips a component that is already fixed and reads
the result back:

```python
def fix_component(self, handle: str) -> None:
    """Fix a component, and read back that it is fixed.

    The first component inserted is already fixed (probe
    assembly_components_and_mates). ``FixComponent`` takes no arguments,
    so it is invoked explicitly: :func:`call` would only fetch it, which is
    how an earlier version never ran it at all.
    """
    component = self._handles[handle]["component"]
    if bool(call(component, "IsFixed")):
        return
    doc = self._doc()
    call(doc, "ClearSelection2", True)
    if not call(component, "Select4", False, _null_dispatch(), False):
        raise SolidWorksError(f"{call(component, 'Name2')} could not be selected to fix it.")
    doc.FixComponent()
    call(doc, "ClearSelection2", True)
    if not bool(call(component, "IsFixed")):
        raise SolidWorksError(f"{call(component, 'Name2')} is still floating after FixComponent.")
```

(The `try` closes with the parts and the assembly being closed; the mates in
between are [assemblies/02](02-mates-from-code.md).) `SW_UNITS_LINEAR` is 47,
`SW_UNIT_SYSTEM` 263, `SW_UNIT_SYSTEM_MMGS` 5, `SW_MM` 0, `SW_DOC_ASSEMBLY` 2,
`CENTRE` 60.0 mm.

**Where a component is:**

```python
def _translation_mm(component: Any) -> Tuple[float, float, float]:
    data = call(call(component, "Transform2"), "ArrayData")
    return (float(data[9]) * sc.MM, float(data[10]) * sc.MM, float(data[11]) * sc.MM)
```

Interfaces and units:

- `AddComponent5(path, 0, "", False, "", x, y, z)` on **IAssemblyDoc** (the
  assembly's `IModelDoc2`, late-bound), position in **metres**. It returns the
  component (`IComponent2`). Only these values of the middle four arguments
  were tried.
- `Name2`, `IsFixed`, `Select4(append, data, ...)` and `Transform2` on
  **IComponent2**. `Transform2.ArrayData` is sixteen doubles; items 9, 10 and 11
  are the translation in metres ([reading/05](../reading/05-sketch-to-model-transform.md)
  for the layout).
- `FixComponent()` on **IAssemblyDoc** fixes the selected component and returns
  `None`. Judge it by `IComponent2.IsFixed` afterwards, and call it with
  parentheses; see below.

## Why it is not obvious

**The assembly template was inches too.** The default assembly template was the
2025 folder's `Assembly.asmdot` and the new assembly read `swUnitsLinear` 3.
Set MMGS on it as for a part ([documents/01](../documents/01-new-part-from-template.md));
an assembly global that drives a mate distance is in document units.

**Components are named `<file stem>-1`.** Inserting `Probe Add A.SLDPRT` gave
`Probe Add A-1`. Read `Name2` rather than building the name yourself.

**The first component is already fixed** — with that template. `IsFixed` read
`True` on the first component straight after `AddComponent5`, before anything
was done to it. Later it turned out to follow the session's default assembly
template: on SolidWorks 2026 (34.0.0 and 34.1.1, 2026-11-13 and -14) with a
different default template, the first component came in **floating**, while
SolidWorks 2024 SP5 on the same machine still fixed it. Fix or unfix every
component yourself rather than relying on either.

**`FixComponent` works, when it is actually called.** Select the component
with `Select4(False, null, False)` and call `asm.FixComponent()`: on a free
second component `IsFixed` read `False` before and `True` after, and the call
returned `None`. It has to be called with parentheses. The first probe run
reached it through the late-bound helper, `call(asm, "FixComponent")`, which
with no arguments only fetches the attribute: it came back as a Python `method`
object and never ran, and its check passed only because the first component
was already fixed. See [connect/02](../connect/02-attach-from-python.md) and
[GOTCHAS §5, §31](../../GOTCHAS.md).

**Where it lands is not quite where you asked.** Part B was inserted at
(60, 0, 0) mm and its transform read (60.0, 0.0, -5.0) mm. The part is a
cylinder 10 mm deep from its front plane; that the 5 mm is half its depth is a
likely explanation, not an established one. Mate it into place rather than
relying on the insertion point.

It was seen again in development run 20260915-015506: a component left where
`AddComponent5` put it at (0, 0, 0), used as the reference for an
origin-to-origin mate, put the mated component's origin 5.0 mm from the
assembly origin. Setting that first component's frame with `Transform2` too
made the error 0 mm. The same 10 mm part both times, so the rule is still not
established; setting every frame is the fix. See
[assemblies/04](04-mates-between-non-parallel-axes.md) and [GOTCHAS §41](../../GOTCHAS.md).

## Inserting a part that is not open, and two parts of one file name

Added from the Gear-Generator probe's tier 7 (`add_component_opened_part` and
`add_component_same_name_elsewhere`), SolidWorks 2026
(34.0.0, 34.1.1) and 2024 SP5 (32.5.0). The calls, as copied from [`code/python/gear_train/gear_train_check.py`](../../code/python/gear_train/gear_train_check.py)
(the last two lines are from its step; it ran on SolidWorks 2026 (34.1.1) and 2024 SP5 (32.5.0), results `gear-train-check-20261114-140356` and `gear-train-check-20261114-140631` beside it):

```python
import pythoncom
from win32com.client import VARIANT

SW_DOC_PART, SW_DOC_ASSEMBLY = 1, 2
OPEN_SILENT = 1                       # swOpenDocOptions_Silent


def call(obj, name, *args):
    """Late-bound member: invoked when given arguments, read by attribute access otherwise."""
    member = getattr(obj, name)
    return member(*args) if args else member


def out_long():
    return VARIANT(pythoncom.VT_BYREF | pythoncom.VT_I4, 0)  # a by-reference long


def insert(asm, path, x_m=0.0, y_m=0.0, z_m=0.0):
    """IAssemblyDoc.AddComponent5; None when SolidWorks would not insert it."""
    return call(asm, "AddComponent5", path, 0, "", False, "", x_m, y_m, z_m)


def open_doc(app, path, doc_type):
    """ISldWorks.OpenDoc6; returns (document, errors, warnings)."""
    errors, warnings = out_long(), out_long()
    doc = call(app, "OpenDoc6", path, doc_type, OPEN_SILENT, "", errors, warnings)
    return doc, errors.value, warnings.value


s.fact("insert closed part", insert(first, part_path) is None)
part, errors, warnings = open_doc(app, part_path, SW_DOC_PART)
```

`OpenDoc6` returned the document itself, not a tuple; the errors and warnings
come back in the by-reference longs.

- **`AddComponent5` of a part saved and closed returned `None`** — no error,
  no component, and the part was not left open. The same part opened by
  `OpenDoc6` first went in, even with the part (not the assembly) the active
  document. So open a part before inserting it; this is what the API help's
  "the file must be loaded" means in practice.
- The same file inserted twice is `<stem>-1` and `<stem>-2`.
- **Two files of the same name cannot be in one session.** With
  `<stem>.SLDPRT` already a component, `OpenDoc6` of another folder's
  `<stem>.SLDPRT` returned nothing with error **65536**
  (`swFileWithSameTitleAlreadyOpen`, read from `swconst.tlb`), and
  `AddComponent5` of it returned `None`. No dialog.

**A second new assembly beside an unsaved one.** With a new assembly left open
and unsaved (titled `Assem1` by SolidWorks, say), holding a component of a saved
part and one mate, a second new assembly made from the same part took the same
component name (`<stem>-1`), took its mate (status 1) and saved to its own path
under its file name. No dialog, no refusal and no name clash; both closed
afterwards. SolidWorks 2026 (34.1.1) and 2024 SP5, probe
`second_assembly_beside_unsaved` (runs 20261114-095421 and 20261114-102300).

## Finding and moving components after a reopen

From the same tier (`layout_assembly_five`, `layout_assembly_reopen`), both
versions: five components (one part twice) placed by `Transform2` puts and
fixed, saved, closed and opened again by `OpenDoc6`. Each was where it was left,
still fixed, and read `GetSuppression2` 2 (`swComponentFullyResolved`).
`IAssemblyDoc.GetComponentByName(name)` found each by its `Name2` (as did
`GetComponents(True)`, the root component's `GetChildren`, and
`IModelDoc2.FeatureByName` then `GetSpecificFeature2`). **A `Transform2` put
moved a fixed component without unfixing it**, and the new frames survived a
save and reopen.

## Replacing a component with an edited copy

A component that should become a changed version of itself (a longer sleeve
made from a stock one) without its mates being made again: copy the part,
change the copy, and replace the component with it. On SolidWorks 2024 SP5,
from the scripts that ran, names replaced by placeholders:

```python
def copy(src_name, dest_name):
    src = app.GetOpenDocumentByName(os.path.join(FOLDER, src_name))
    dest = os.path.join(FOLDER, dest_name)
    if src is None or src.GetSaveFlag:
        raise SystemExit(f"STOP: {src_name} not open, or has unsaved changes")
    e1, e2 = out(), out()
    call(call(src, "Extension"), "SaveAs3", dest, 0, 1 | 2, swcom._null_dispatch(), swcom._null_dispatch(), e1, e2)
    spec = app.GetOpenDocSpec(dest); spec.Silent = True
    doc = app.OpenDoc7(spec)
    print(f"--- {dest_name} made from {src_name}; opened:", doc is not None, "| source still unsaved-free:", not src.GetSaveFlag)
    return doc
```

`IModelDocExtension.SaveAs3` with options `1 | 2` (silent, copy) wrote the
copy and left the open source as it was (`GetSaveFlag` still `False`);
`ISldWorks.OpenDoc7` with a silent `GetOpenDocSpec` opened the copy. The copy
was then changed through its globals ([equations/01](../equations/01-global-variables-from-code.md)):
a face width from 10 to 26 mm took its volume from 4406.4 to 11456.7 mm³,
exactly 2.6 times, and another from 5 to 20 mm from 1360.8 to 5443.2 mm³, 4
times ([reading/10](../reading/10-mass-properties-as-an-oracle.md)). Saved with
`Save3(1, e1, e2)`, `True`. Then, in the assembly:

```python
c = comps()["Sleeve-1"]
cfg = c.ReferencedConfiguration
call(asm, "ClearSelection2", True)
c.Select4(False, swcom._null_dispatch(), False)
ok = asm.ReplaceComponents2(os.path.join(FOLDER, "LongSleeve.SLDPRT"), cfg, False, 0, True)
asm.EditRebuild3
print("replace sleeve:", ok, "| now:", [n for n in comps() if "Sleeve" in n], "| errors:", errors() or "none")
```

It returned `True`; the component was then named after the new file
(`LongSleeve-1`); its mates, all named, kept their names and read no error. `0` is
`swReplaceComponentsConfiguration_MatchName`: the copy kept the configuration's
name. The same call replaced Toolbox parts with plain copies in
[assemblies/09](09-keep-an-edited-toolbox-copy.md#turning-a-toolbox-part-into-a-plain-part-from-code).

## What it does not do

- The parts were saved **and still open** when inserted, because the API help
  says the file must be loaded. Inserting a part that is not open was not tried
  in these runs; it has since been tried and returned `None`
  ([above](#inserting-a-part-that-is-not-open-and-two-parts-of-one-file-name)).
- Configurations, sub-assemblies, and `AddComponent5`'s other options were not
  explored.
- Only fixing was tried; unfixing a component was not.

## Evidence

SolidWorks 2026 (revision 34.0.0), Python over pywin32, probe run
20260914-180426, probes `assembly_components_and_mates` and
`assembly_distance_link` in
[`code/python/gear_generator/probe/p4_assembly.py`](../../code/python/gear_generator/probe/p4_assembly.py).
Both passed, each on its own new pair of saved parts and assembly.

- `assembly_units_before_setting = 3`; `GetType` 2.
- `AddComponent5` returned a component both times;
  `component_names = ('Probe Add A-1', 'Probe Add B-1')` and
  `('Probe Link A-1', 'Probe Link B-1')`.
- `component_b_translation_mm_as_inserted = (60.0, 0.0, -5.0)`.
- `IsFixed of the first component: returned True`;
  `first_component_fixed_on_insert = True`.
- `Select4(False, null, False)` on the first component selected it.
- In that run, `FixComponent: returned 'method'`: fetched, not called.
- The probe run closed all three documents afterwards and left nothing open.

Rerun 20260914-183429 on the same SolidWorks 2026 (revision 34.0.0), all 33
probes passing, with the probe calling `asm.FixComponent()`
([`probe-results-20260914-183429.txt`](../../code/python/gear_generator/probe/results/probe-results-20260914-183429.txt)),
in `assembly_components_and_mates`:

- `first_component_fixed_on_insert = True`; `FixComponent() on the already
  fixed first component: returned None`.
- `second_component_fixed_before_fix_component = False`; the second component
  selected; `FixComponent() on the free second component: returned None`;
  `second_component_fixed_after_fix_component = True`; check
  "FixComponent() fixes the selected component" ok.
- Every other assembly fact above was the same in the rerun.

Tier 7 and the gear-mate probe, SolidWorks 2026 34.0.0 (run 20261113-183654)
and 34.1.1 (run 20261114-034458), SolidWorks 2024 SP5 32.5.0 (run
20261113-184353): `add_component_routes = {'closed': False, 'opened': True}`,
`attempt:AddComponent5(a part saved and closed) = {'ok': True, 'value': None}`,
`closed_part_listed_open_after_insert = False`;
`same_name_open = {'errors': 65536, 'returned': False}`, `same_name_elsewhere = {'inserted': False}`;
`replace_fixed_route = 'Transform2 put'`, `component_find_route = 'GetComponentByName'`,
`suppression_after_reopen` 2 for all five; `first_component_fixed_on_insert`
`False` on 2026 and `True` on 2024. Those result files are kept in the
Gear-Generator repository, not here.
- Again by the gear-train runner ([`code/python/gear_train/`](../../code/python/gear_train/README.md)), results `gear-train-check-20261114-140356` (SolidWorks 2026 34.1.1) and `gear-train-check-20261114-140631` (2024 SP5 32.5.0): on both versions `AddComponent5` of the closed part returned
  `None`; opened first, it went in; a second new assembly beside an unsaved one
  took the same component name, its mate (status 1), and saved.

## Insert several parts with explicit transforms

With saved native parts already loaded, `IAssemblyDoc.AddComponents3` takes
the part paths, a flat array of one 16-double transform per path, and one
coordinate-system name per path. Use an empty name to place a part relative to
its default origin and planes. Each transform contains the three rotation
axes, three translation coordinates in metres, the scale and three unused
values. See [the official AddComponents3 help](https://help.solidworks.com/2026/english/api/sldworksapi/SolidWorks.Interop.sldworks~SolidWorks.Interop.sldworks.IAssemblyDoc~AddComponents3.html).

Read the returned occurrences' `IComponent2.Transform2.ArrayData` after
fixing them if needed. On SolidWorks 2026 SP0 (34.0.0), four parts inserted in
one call kept their requested rotations and translations within 1e-9. The
STEP copy read back with four child occurrences and the root at identity.
This run covered saved and already loaded direct parts. See the
[recorded evidence](../../evidence/2026-12-20-assemblies-01-addcomponents3-explicit-transforms-csharp-34.json).

## See also

- [assemblies/09 — Keep an edited Toolbox copy](09-keep-an-edited-toolbox-copy.md) — `ReplaceComponents2`, and Toolbox parts that reload from the library
- [assemblies/02 — Mates from code](02-mates-from-code.md)
- [documents/01 — New part from a template](../documents/01-new-part-from-template.md)
- [documents/02 — Save as, and close](../documents/02-save-as-and-close.md)
- [features/03 — Circular pattern](../features/03-circular-pattern.md) — the `InsertAxis2` call used on each part
- [reading/05 — Sketch to model transform](../reading/05-sketch-to-model-transform.md) — `ArrayData` layout
- [connect/02 — Attach from Python](../connect/02-attach-from-python.md)
- [assemblies/03 — Interference detection](03-interference-detection.md) — checking inserted parts for overlap
- [assemblies/04 — Mates between non-parallel axes](04-mates-between-non-parallel-axes.md) — setting a component's frame
- [assemblies/08 — Exploded view from code](08-exploded-view-from-code.md) — `Transform2` as the check on each explode step
- [assemblies/10 — Mate a gear train that turns](10-mate-a-gear-train-that-turns.md) — `UnfixComponent`, and mating placed components
- [assemblies/12 — Rebuild an assembly without marking every part modified](12-rebuild-scope-and-the-save-flag.md) — `OpenDoc6` on a part already loaded
- [GOTCHAS §99](../../GOTCHAS.md)
