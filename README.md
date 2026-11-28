# SolidWorks Macro & Automation Database

A reference for driving SolidWorks from outside itself: VBA macros, VBScript,
Python and C#. Every entry is something that has already been built, and each
one says plainly whether it has been run against a real SolidWorks or only
written against the documented API. New entries are written in two languages:
Python, and C# recipes that SW-Agent runs (CONTRIBUTING.md, Rule 11); the VBA,
VBScript and other code already here stays as it ran.

The point is that the next time something needs automating, you check here
first instead of rediscovering it.

**This repo is standalone.** Every entry carries its own explanation and its own
code. You never need to open the projects the entries came from.

## Start here

| If you are… | Read |
|---|---|
| An AI agent looking something up | [AGENTS.md](AGENTS.md), then [`lookup.py`](skills/sw-macro-database/lookup.py) |
| An AI agent adding an entry | [CONTRIBUTING.md](CONTRIBUTING.md) |
| A person browsing by task | [INDEX.md](INDEX.md) |
| Checking whether one API call is proven | [API-LEDGER.md](API-LEDGER.md) (generated from [`api-ledger.json`](api-ledger.json)) |
| About to write any automation at all | [GOTCHAS.md](GOTCHAS.md) (generated from [`gotchas/`](gotchas/)) |
| After working code to copy | [`code/`](code/) |
| After a ready-to-run script for a common task | [`scripts/`](scripts/) |
| Using the collection from SW-Agent, Claude Code or Codex | the latest [release](https://github.com/M0ooBot/SW-Macro-Database/releases/latest) |

## What's in here

104 entries, grouped twelve ways:

- **[entries/connect/](entries/connect/)** — reaching a running SolidWorks from
  VBScript, Python, C# and VBA, keeping the connection alive safely, and
  probing an API call on a live session before depending on it, and reading
  the API help offline from the installed `.chm` files.
- **[entries/documents/](entries/documents/)** — making a new part or assembly
  in the right units, saving it somewhere, and closing it.
- **[entries/equations/](entries/equations/)** — global variables in the
  Equation Manager, and dimensions linked to them: what makes a part
  parametric.
- **[entries/curves/](entries/curves/)** — the Curve Through XYZ Points
  workflow end to end: the file format, inserting, refreshing in place (and
  rolling the tree back so that refresh is affordable), reading points back,
  joining curves (and lofting through the joins), naming features, and
  gathering them into folders.
- **[entries/sketches/](entries/sketches/)** — generating 2D and 3D sketches as
  VBA, with the full relation and dimension constant tables, equation driven
  curves, checking a sketch is fully defined, and an honest list of what the
  sketch API cannot be made to do.
- **[entries/features/](entries/features/)** — boss extrude, cut extrude,
  revolve, lofted cut, a loft through curves along guide curves, planes square
  to a line and offset from another, a
  twisted sweep and swept cut, mirroring a body, and circular pattern, and
  finding the dimensions they make.
- **[entries/assemblies/](entries/assemblies/)** — inserting components and
  mating them, with a mate driven by a global, on parallel axes and on axes at
  an angle, checking the result for interference, and testing whether it can
  move and which mate stops it; gear trains mated to turn and changed in place,
  and which rebuild leaves untouched parts unmodified; freeing a held
  component's rotation without moving anything, turning an existing mechanism
  with a temporary drive and putting every configuration back, and flexible
  sub-assemblies.
- **[entries/reading/](entries/reading/)** — interrogating a model: a closed
  file's references, reference trees, what the user has selected, sketch to
  model coordinates, and reading dimensions, equations and sizes back out.
  It also covers the part's volume as a check on what a feature did, the wall
  between two bodies measured without leaving SolidWorks, putting a part's
  suppression back after it cascaded, and polling for changes cheaply enough
  that SolidWorks does not stutter.
- **[entries/surfacing/](entries/surfacing/)** — the parts that stay manual, the
  axis conventions that decide which way geometry lands, how far a loft between
  two profiles strays, measured against the number of guides, and how to build
  a solid out of a loft SolidWorks refuses without saying so.
- **[entries/appearance/](entries/appearance/)** — reading a part's colour,
  transparency and applied appearances, and removing an appearance that every
  body inherits.
- **[entries/drawings/](entries/drawings/)** — drawings from code: views at
  scale, section views, BOMs and balloons, notes and the title block, centre
  marks, dimensions with ± and fit tolerances, general tables, alternate
  positions and explode lines.
- **[entries/files/](entries/files/)** — whole-library operations: importing
  neutral formats such as STEP in bulk, writing one file per configuration, and
  moving a tree onto a newer file version, and writing one body out to STEP.

## The status field is the whole point

Every entry declares one status, for the entry as a whole:

| Value | Means |
|---|---|
| `verified` | Run against SolidWorks and observed. The entry names the version and what was seen. |
| `partly-verified` | Some of it was run. The entry says which part. |
| `unverified` | Well-formed against the documented API. Nobody has watched it run. |
| `superseded` | Do not use. The entry links to what replaced it. |

Currently: **87 verified, 13 partly verified, 4 unverified.**

`verified_on` says what was run, on what, and `majors` lists the SolidWorks
revision majors (32 = 2024, 34 = 2026) the claim was run on. An entry with a C#
recipe, the code SW-Agent runs, gives that recipe a status of its own.

This distinction is the most valuable thing here, so it is never blurred. An
entry that guesses says so.

## Ground rules the collection follows

1. **Never guess an API call.** Where the documented surface has no way to do
   something, the output says so and asks for a manual step, counted in the
   header. A macro that silently does the wrong thing is worse than one that
   stops.
2. **The API is in metres.** Every entry that crosses that boundary states which
   side it is on.
3. **Read a name back after you set it.** SolidWorks quietly renames on
   collision.
4. **All COM calls on one apartment thread.** Three of the four languages here
   have a helper for it, in [`code/`](code/).

## Maintaining it

```
python3 tools/build_manifest.py
```

Rebuilds the generated files: [`manifest.json`](manifest.json) from each entry's
frontmatter, `gotchas.json` and [GOTCHAS.md](GOTCHAS.md) from [`gotchas/`](gotchas/),
and [API-LEDGER.md](API-LEDGER.md) from [`api-ledger.json`](api-ledger.json). It
refuses to write if an entry is missing a field, duplicates an `id`, claims
`verified` without an observation, or names evidence that does not exist. Run it
after any change and commit the result. Then:

```
python3 tools/validate.py
```

The same check every pull request runs: the source checks, a stale check of
every generated file, every script's header and forbidden calls, one package
build, the search self-test on that package, the release notes, and the unit
tests in `tools/tests/`.

## Search without SW-Agent

```
python3 skills/sw-macro-database/lookup.py "export one body to STEP"
python3 skills/sw-macro-database/lookup.py --gotchas "rebuild"
```

Ranks entries (or gotchas) the way SW-Agent's `db_search` does, from
`search.sql` beside it, with an index it builds in memory. It needs Python 3.9
or later whose SQLite has FTS5 (python.org and Ubuntu builds do). The released
skill folder carries it too.

## Scripts and releases

[`scripts/`](scripts/) holds parameterised C# versions of common tasks
(converting STEP, splitting configurations into files, upgrading the file
version). Each links to the entry that explains its method and carries its own
`status`: a script is `unverified` until that exact script has run.

Tagging `main` as `vX.Y.Z` publishes a release: one zip,
`sw-macro-database-X.Y.Z.zip`, with two skills — `sw-macro-database` (this
collection, with a generated index and the always-list of gotchas) and
`sw-macro-contribute` (how to write results back) — and the scripts. Claude Code
and Codex both read the skills; SW-Agent installs releases itself, checks every
file's hash, and runs the scripts. Rules for both are in
[CONTRIBUTING.md](CONTRIBUTING.md); changes from anyone but the owner arrive as
pull requests or Verification report issues.

## Where this came from

| Project | What it does | Language |
|---|---|---|
| **Fuselage-Builder** | Parametric fuselage exported as curve files, pushed live into an open part | TypeScript emitting VBScript and VBA |
| **Airfoil-Converter** | Airfoil sections placed on a picked plane and inserted into a part; since 2026-09-16 also whole wings, lofted in SolidWorks along guide curves and written to STEP to be measured; since 2026-09-22 driving a real 397-feature part, with the tree rolled back to make the reloads affordable and refused solid lofts capped and knitted into solids | Python with pywin32 |
| **SW-File-Manager** | Reference trees, broken-reference detection, safe rename | C# on .NET 8 |
| **Gear-Generator** | Parametric spur gears and gear pairs built straight into SolidWorks, and the API probe that verified every call first. Since extended to helical, herringbone, internal and straight bevel gears, and to pairs on crossed and intersecting shafts checked for interference; written back here as of its 54-probe run 20260915-023929, and again from its probe tiers 7 and 8 on SolidWorks 2026 and 2024 (2026-11-13 and -14): gear trains mated to turn, and which assembly rebuild marks what modified. The results of those later runs stay in that repository | Python with pywin32 |

The code in `code/` is lifted from those projects verbatim or generated by them.
The Gear-Generator probe, its results and the COM module written from them are
in [`code/python/gear_generator/`](code/python/gear_generator/probe/harness.py),
with the reports of its full runs 20260915-002812 and 20260915-023929, and
excerpts of its 2026-09-15 development runs, beside the results;
its gear maths and interface are application logic and are not copied.
The gear-train entries' listings are in
[`code/python/gear_train/`](code/python/gear_train/README.md), a self-contained runner that builds
its own plain-cylinder fixtures and ran on SolidWorks 2026 and 2024, with its results beside it.
The Airfoil-Converter's COM module and its push and loft orchestration are in
[`code/python/`](code/python/swcom.py) as of commit `ef16606` on its
`offset-sections` branch, 2026-09-28, every part of which was run against
SolidWorks 2026 before it was copied; its pick logic is as of its v1.7
release, 2026-09-22. Its airfoil, wing and offset geometry is application
logic and is not copied.
Where an entry reproduces code, that code is the real thing, not a paraphrase.
