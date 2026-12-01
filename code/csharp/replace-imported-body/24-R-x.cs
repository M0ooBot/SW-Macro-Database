// ===== 24-R-x.cs: as R-a with cap B's upper and lower IDs swapped; P1 is also measured against cap B's lower skin =====
Arrangement("R-x", () => Replace(true, new Dictionary<string, int>
{
    ["upper"] = (int)Row(capNew, "cap_faces", "lower")["face_id"],
    ["lower"] = (int)Row(capNew, "cap_faces", "upper")["face_id"],
}, false));
