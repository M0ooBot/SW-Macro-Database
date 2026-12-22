---
id: G151
title: A Split can lose its pieces and still read error 0 until a full rebuild
always: false
members: [IFeature.GetErrorCode2, ISplitBodyFeatureData.GetSplitBodies, ISplitBodyFeatureData.GetSplitBodiesCount]
languages: [all]
---

A saved part opened with `GetErrorCode2` 0 on every feature. Two of its `Split`
features had **no result pieces stored**. The first `ForceRebuild3(false)` returned
`False` and put 10 features in error. Two later splits had three pieces stored
before that rebuild and **none after it**: a split that fails loses its picks, so
one empty split empties the splits that cut its pieces further. SolidWorks 2026
(34.0.0). What first emptied the two splits was not found.

Before trusting or saving a part with splits, call `ForceRebuild3(false)` on a
**copy** and read the errors there. To find the empty split, read
`GetSplitBodiesCount` inside `AccessSelections`: outside it the count is 0 on sound
splits too. `SetSplitBodies2` could not refill an empty split; the property page
could. Where a split only removes material, use a cut, which has no pieces to lose.
See [features/17](../entries/features/17-split-a-body-from-code.md).
