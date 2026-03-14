using Autodesk.Revit.DB;
public static class RevitDirectShape
{
    public static DirectShape GenericModelFromSolid
    (
        Document doc,
        Solid solid
    )
    {
        var solidCentroid = solid.ComputeCentroid();

        var directShapeCategory = Category.GetCategory(doc, BuiltInCategory.OST_GenericModel);

        var directShape = DirectShape.CreateElement(doc, directShapeCategory.Id);

        directShape.Name = $"Generic Model at ({solidCentroid!.X:F2}, {solidCentroid.Y:F2}, {solidCentroid.Z:F2})";

        directShape.SetShape([solid]);

        return directShape;
    }
}