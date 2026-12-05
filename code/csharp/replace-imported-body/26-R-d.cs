// ===== 26-R-d.cs: what the converter-tip plan's Phase 5 does today: delete tip_knit then tip_cap,
// roll back to after tip_parent, insert cap B and knit under the same names, roll forward, rebuild. =====
Arrangement("R-d", () => DeleteReinsert());

object DeleteReinsert()
{
    var rec = new Dictionary<string, object>
    {
        ["features_before"] = FeatureRows(work), ["DeleteSelection2_options"] = 0,
        ["options_meaning"] = "0: neither swDelete_Children (1) nor swDelete_Absorbed (2)",
    };
    foreach (var name in new[] { "tip_knit", "tip_cap" })
    {
        work.ClearSelection2(true);
        if (!Named(work, name).Select2(false, 0)) throw Stop("could not select " + name + " to delete it");
        var deleted = Timed("DeleteSelection2", () => work.Extension.DeleteSelection2(0));
        rec["delete_" + name] = deleted;
        rec["features_after_deleting_" + name] = FeatureRows(work);
        // GOTCHAS 67: deleting a feature can take what is built on it; never carry on past a failed delete.
        if (!deleted || Named(work, name) != null) throw Stop("DeleteSelection2 did not delete " + name);
        Persist();
    }
    rec["EditRollback_after_tip_parent"] = Timed("EditRollback",
        () => work.FeatureManager.EditRollback((int)swMoveRollbackBarTo_e.swMoveRollbackBarToAfterFeature, "tip_parent"));
    // GOTCHAS 57: EditRollback can answer True and move nothing; the feature after tip_parent must be rolled back.
    var order = Features(work);
    var at = order.FindIndex(f => f.Name == "tip_parent");
    var next = at >= 0 && at + 1 < order.Count ? order[at + 1] : null;
    rec["after_tip_parent"] = next?.Name;
    if (next == null || !next.IsRolledBack()) throw Stop("EditRollback(AfterFeature, tip_parent) did not roll back " + (next?.Name ?? "the next feature"));
    rec["new_cap"] = Insert(capNew, "cap.step", "cap_faces", "tip_cap");
    rec["knit"] = Knit(false);
    rec["roll_forward"] = RollForward();
    rec["ForceRebuild3"] = Timed("ForceRebuild3", () => work.ForceRebuild3(false));
    rec["features_after"] = FeatureRows(work);
    return rec;
}
