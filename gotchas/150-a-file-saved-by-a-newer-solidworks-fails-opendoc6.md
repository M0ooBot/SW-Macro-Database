---
id: G150
title: A file saved by a newer SolidWorks fails OpenDoc6 with 8192, and VersionHistory finds such files without opening them
always: false
members: [ISldWorks.OpenDoc6, ISldWorks.VersionHistory]
languages: [all]
---

`ISldWorks.OpenDoc6(path, 2, 1, "", out errors, out warnings)` from SolidWorks
2024 SP5 (32.5.0) on an assembly returned nothing, errors **8192**, warnings 0. The
assembly had last been saved from SolidWorks 2026 (34.0.0) in another session.

`ISldWorks.VersionHistory(path)` reads a closed file without opening it. Its last
element read `19000[2025/260]` for files last saved by 34.0.0 and
`17000[2024/282]` for files saved by 32.5.0. Run over 199 files of one project it
picked out the 90 saved from 2026 in about 2.5 s, loading nothing.

The older version cannot open, repair or re-save such a file: restore it from
version control or from a copy saved by the older version, then redo the later
changes there. When more than one SolidWorks major is installed, check
`ISldWorks.RevisionNumber` of the attached instance before any save. See also
the `VersionHistory` and `OpenDoc6` rows of [API-LEDGER.md](../API-LEDGER.md).
