---
id: G136
title: `GetErrorCode2` and `GetWhatsWrong` put their outs in the VARIANTs, not in a tuple
always: false
members: [IFeature.GetErrorCode2, IModelDocExtension.GetWhatsWrong]
languages: [pywin32]
---

Through pywin32, `IFeature.GetErrorCode2(VARIANT(VT_BYREF | VT_BOOL, False))`
returned the error code as a **plain int** and wrote the warning flag into the
VARIANT's `.value`; code that unpacks a tuple fails or reads the wrong thing.
`IModelDocExtension.GetWhatsWrong` with three `VARIANT(VT_BYREF | VT_VARIANT,
None)` outs returned a bare `True`, with the features, codes and warnings in the
three VARIANTs (all empty on a part with nothing wrong). Accept both forms:

```python
def error_of(self, feature: Any) -> Dict[str, Any]:
    """``IFeature.GetErrorCode2``: 0 is clean (API-LEDGER, Airfoil Converter)."""
    flag = out_bool()
    res = call(feature, "GetErrorCode2", flag)
    if isinstance(res, tuple):
        code, warning = int(res[0]), bool(res[1])
    else:  # pywin32 writes the by-reference out into the VARIANT, and returns the code alone
        code, warning = int(res), bool(flag.value)
    return {"feature": str(call(feature, "Name")), "type": str(call(feature, "GetTypeName2")),
            "code": code, "warning": warning}
```

SolidWorks 2026 (34.0.0), the Plane-Builder probe harness, run
`p10_boundary-20261103-032408`. The run's record keeps the normalised result,
so which form came back is from the write-up of that run, not the record. See
[surfacing/06](../entries/surfacing/06-boundary-surface-from-code.md). The `whats_wrong` reader in
[assemblies/02](../entries/assemblies/02-mates-from-code.md) accepts both forms the same way.
