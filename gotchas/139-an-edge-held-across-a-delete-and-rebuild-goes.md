---
id: G139
title: An edge held across a delete and rebuild goes stale: `RPC_E_DISCONNECTED`
always: false
members: [IEntity.Select4]
languages: [all]
---

An `IEdge` fetched before a feature was deleted and the part rebuilt raised
**`0x80010108 RPC_E_DISCONNECTED`, "The object invoked has disconnected from its
clients"** on its next `Select4`. Nothing was wrong with SolidWorks, which
carried on with the next probe. Fetching the edge again after the change fixed
it. Do not keep `IEdge` (or face) objects across a delete, an insert or a
rebuild; keep what finds them (the feature, and where the edge is) and look them
up again. SolidWorks 2026 (34.0.0), Plane-Builder probe runs
`p9_creases-20261103-040530` (failed) and `-041135` (the edge fetched again per
attempt: built).

The same family as §108 and §113, where component handles and mate entities go
stale after a configuration change.
