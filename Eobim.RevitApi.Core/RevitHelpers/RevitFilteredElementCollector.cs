using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;

public static class RevitFilteredElementCollector
{
    public static List<Room> AllRooms(Document doc)
    {
        return new FilteredElementCollector(doc)
            .WhereElementIsNotElementType()
            .OfClass(typeof(SpatialElement))
            .OfCategory(BuiltInCategory.OST_Rooms)
            .Cast<Room>()
            .ToList();
    }
}