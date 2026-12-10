// recipe-effects: edits-open-document
// recipe-param: driver string required Exact path of the installed 18-tooth pinion.
// recipe-param: driven string required Exact path of the installed 62-tooth wheel.
var model = ctx.Document ?? throw new InvalidOperationException("The assembly is missing.");
var assembly = (IAssemblyDoc)model;
var parts = ((object[])assembly.GetComponents(true)).Cast<IComponent2>().ToArray();
var backplate = parts.Single(c => c.IsFixed());
var pinion = parts.Single(c => c.GetPathName() == ctx.Params.GetString("driver"));
var gear = parts.Single(c => c.GetPathName() == ctx.Params.GetString("driven"));
var pinionPose = pinion.Transform2;
var gearPose = gear.Transform2;
double Angle(IComponent2 c) {
    var t = (double[])c.Transform2.ArrayData;
    return Math.Atan2(t[1], t[0]) * 180 / Math.PI;
}
double Delta(double a, double b) {
    var q = a - b;
    return Math.Atan2(Math.Sin(q * Math.PI / 180), Math.Cos(q * Math.PI / 180)) * 180 / Math.PI;
}
IFeature[] Mates() {
    var features = new List<IFeature>();
    for (var f = (IFeature)model.FirstFeature(); f != null; f = (IFeature)f.GetNextFeature()) {
        if (f.GetTypeName2() != "MateGroup") continue;
        for (var mate = (IFeature)f.GetFirstSubFeature(); mate != null; mate = (IFeature)mate.GetNextSubFeature())
            features.Add(mate);
    }
    return features.ToArray();
}
double[] Interference() {
    var mgr = assembly.InterferenceDetectionManager;
    bool coincidence = mgr.TreatCoincidenceAsInterference;
    bool transparency = mgr.MakeInterferingPartsTransparent;
    bool transform = mgr.UseTransform;
    try {
        mgr.TreatCoincidenceAsInterference = false;
        mgr.MakeInterferingPartsTransparent = false;
        mgr.UseTransform = false;
        var hits = (object[])mgr.GetInterferences() ?? new object[0];
        return hits.Cast<IInterference>().Select(hit => hit.Volume * 1e9).ToArray();
    }
    finally {
        mgr.Done();
        mgr.TreatCoincidenceAsInterference = coincidence;
        mgr.MakeInterferingPartsTransparent = transparency;
        mgr.UseTransform = transform;
    }
}
double g0 = Angle(gear), p0 = Angle(pinion);
var baseline = Interference();
var samples = new List<object>();
IFeature drive = null;
try
{
    var existing = Mates().Select(f => f.Name).ToHashSet();
    model.ClearSelection2(true);
    if (!gear.FeatureByName("Right Plane").Select2(false, 1) || !backplate.FeatureByName("Right Plane").Select2(true, 1))
        throw new InvalidOperationException("The two drive planes did not select.");
    double theta = Math.Abs(g0) * Math.PI / 180;
    var result = assembly.AddMate5(6, 2, false, 0, 0, 0, 1, 1, theta, theta, theta, false, false, 0, out int status);
    model.ClearSelection2(true);
    drive = Mates().SingleOrDefault(f => !existing.Contains(f.Name));
    model.EditRebuild3();
    if (result == null || drive == null || Math.Abs(Delta(Angle(gear), g0)) > 1e-5 || Math.Abs(Delta(Angle(pinion), p0)) > 1e-5)
        throw new InvalidOperationException($"The temporary motion-test mate would not hold the initial phase (status {status}).");
    var dim = ((IDisplayDimension)drive.GetFirstDisplayDimension()).GetDimension2(0);
    double start = ((double[])dim.GetSystemValue3(1, null))[0];
    for (int step = 1; step <= 12; step++) {
        double turn = step / 12.0 * 360.0 / 62.0;
        int set = dim.SetSystemValue3(start + turn * Math.PI / 180, 1, null);
        model.EditRebuild3();
        var dp = Delta(Angle(pinion), p0);
        var dg = Delta(Angle(gear), g0);
        var errors = Mates().Select(f => new { f.Name, code = f.GetErrorCode2(out bool warning) }).Where(f => f.code != 0).ToArray();
        var volumesMm3 = Interference();
        samples.Add(new { step, set, dp, dg, volumesMm3, errors });
    }
}
finally
{
    if (drive != null) {
        model.ClearSelection2(true);
        if (!drive.Select2(false, 0) || !model.Extension.DeleteSelection2(0))
            throw new InvalidOperationException("The temporary drive mate could not be removed.");
    }
    model.ClearSelection2(true);
    gear.Transform2 = gearPose;
    pinion.Transform2 = pinionPose;
    model.EditRebuild3();
}
ctx.SetResult(new { baseline, samples, afterRestore = Interference(), pinionRestoreDeg = Delta(Angle(pinion), p0), drivenRestoreDeg = Delta(Angle(gear), g0), permanentMates = Mates().Select(f => f.Name).ToArray() });
