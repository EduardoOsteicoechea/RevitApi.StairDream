using Autodesk.Revit.DB;

public static class RevitCurveLoop
{
    public static CurveLoop HalfSphereProfile(XYZ point, double raidus)
    {
        var startPoint = point + new XYZ(raidus, 0, 0);
        var endPoint = point + new XYZ(-raidus, 0, 0);
        var pointOnArc = point + new XYZ(0, raidus, 0);

        var arc = Arc.Create(startPoint, endPoint, pointOnArc);
        var line = Line.CreateBound(endPoint, startPoint);

        var curves = new CurveLoop();
        curves.Append(arc);
        curves.Append(line);

        return curves;
    }
}