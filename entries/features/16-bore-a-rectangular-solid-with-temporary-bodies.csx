// recipe-effects: edits-open-document
// recipe-param: widthMm number required Outer width along the part X axis, in millimetres.
// recipe-param: heightMm number required Outer height along the part Y axis, in millimetres.
// recipe-param: lengthMm number required Length along the part Z axis, in millimetres.
// recipe-param: boreMm number required Centered through-bore diameter in millimetres.

double width = ctx.Params.GetNumber("widthMm") / 1000.0;
double height = ctx.Params.GetNumber("heightMm") / 1000.0;
double length = ctx.Params.GetNumber("lengthMm") / 1000.0;
double bore = ctx.Params.GetNumber("boreMm") / 1000.0;
if (new[] { width, height, length, bore }.Any(value => !double.IsFinite(value) || value <= 0)
    || bore >= Math.Min(width, height))
    throw new ArgumentException("Dimensions must be positive and finite, and the bore must fit inside both outer dimensions.");

var model = ctx.Document ?? throw new InvalidOperationException("Open a new, isolated part first.");
var part = (SolidWorks.Interop.sldworks.IPartDoc)model;
const int solidType = (int)SolidWorks.Interop.swconst.swBodyType_e.swSolidBody;
if ((part.GetBodies2(solidType, false) as object[])?.Length > 0)
    throw new InvalidOperationException("This recipe expects an empty part.");

const double toolOverrun = 0.001;
var modeler = (SolidWorks.Interop.sldworks.IModeler)ctx.Sw.GetModeler();
using (Kit.Batch(model))
{
    var blank = modeler.CreateBodyFromBox3(new[] { 0.0, 0.0, 0.0, 0.0, 0.0, 1.0, width, height, length })
        ?? throw new InvalidOperationException("Could not create the temporary rectangular blank.");
    var tool = (SolidWorks.Interop.sldworks.IBody2)modeler.CreateBodyFromCyl(new[]
        { 0.0, 0.0, -toolOverrun, 0.0, 0.0, 1.0, bore / 2, length + 2 * toolOverrun });
    if (tool == null || blank.Check3?.Count > 0 || tool.Check3?.Count > 0)
        throw new InvalidOperationException("The blank or bore tool failed its geometry check.");

    var result = blank.Operations2((int)SolidWorks.Interop.swconst.swBodyOperationType_e.SWBODYCUT,
        tool, out int cutError) as object[];
    if (cutError != 0 || result == null || result.Length != 1)
        throw new InvalidOperationException("Temporary body subtraction failed: " + cutError);

    var feature = part.CreateFeatureFromBody3(result[0], false,
        (int)SolidWorks.Interop.swconst.swCreateFeatureBodyOpts_e.swCreateFeatureBodyCheck) as SolidWorks.Interop.sldworks.IFeature
        ?? throw new InvalidOperationException("Could not insert the bored solid into the part.");
    feature.Name = "Bored rectangular tube";
}
var bodies = (object[])part.GetBodies2(solidType, false);
if (bodies.Length != 1) throw new InvalidOperationException("Expected one bored solid.");
var body = (SolidWorks.Interop.sldworks.IBody2)bodies[0];
int faults = body.Check3?.Count ?? 0;
if (faults != 0) throw new InvalidOperationException("The resulting solid failed its geometry check.");
ctx.SetResult(new { solidBodies = bodies.Length, faces = body.GetFaceCount(), faults });
