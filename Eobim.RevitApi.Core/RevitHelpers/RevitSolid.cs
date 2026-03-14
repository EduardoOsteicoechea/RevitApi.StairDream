using Autodesk.Revit.DB;

public static class RevitSolid
{
	public static Solid SphereFromXYZAndRadius
	(
		XYZ point,
		double raidus = .5,
		double startAngle = 0,
		double endAngle = 2 * Math.PI
	)
	{
		return GeometryCreationUtilities.CreateRevolvedGeometry(
			RevitFrame.ZToXAndYToZNegative(point),
			[RevitCurveLoop.HalfSphereProfile(point, raidus)],
			startAngle,
			endAngle
		);
	}

	public static Solid BarFromBoundedLine
		(
			Autodesk.Revit.DB.Document doc,
			Autodesk.Revit.DB.Line item,
			double cubeSideLength = 0.5
		)
	{
		var category = Category.GetCategory(doc, BuiltInCategory.OST_GenericModel);

		var materialCollector = new FilteredElementCollector(doc)
				.OfClass(typeof(Autodesk.Revit.DB.Material));

		var defaultMaterial = materialCollector.Cast<Autodesk.Revit.DB.Material>().FirstOrDefault(m => m.Name == "Default" || m.Name == "Generic");

		var defaultMaterialSolidOptions = new SolidOptions(defaultMaterial.Id, ElementId.InvalidElementId);

		if (item == null) throw new ArgumentNullException(nameof(item));

		var lineLenght = item.ApproximateLength;

		var lineDirection = item.Direction;

		var curves = CreateBarsProfileCurveLoopFromBoundedLines(lineDirection, item.GetEndPoint(0), cubeSideLength);

		return GeometryCreationUtilities.CreateExtrusionGeometry(
			new List<CurveLoop> { curves },
			lineDirection,
			lineLenght,
			defaultMaterialSolidOptions
		);
	}

	public static Autodesk.Revit.DB.CurveLoop CreateBarsProfileCurveLoopFromBoundedLines
		(
			Autodesk.Revit.DB.XYZ lineDirection,
			Autodesk.Revit.DB.XYZ profilePlacement,
			double cubeSideLength
		)
	{
		Autodesk.Revit.DB.XYZ standardAxis = XYZ.BasisZ;

		if (lineDirection.IsAlmostEqualTo(standardAxis) || lineDirection.IsAlmostEqualTo(-standardAxis))
		{
			standardAxis = XYZ.BasisY;
		}
		Autodesk.Revit.DB.XYZ linePerpendicularDirection = lineDirection.CrossProduct(standardAxis).Normalize();

		var curves = new CurveLoop();

		var pointOffset = cubeSideLength / 2;

		XYZ thirdAxis = lineDirection.CrossProduct(linePerpendicularDirection).Normalize();

		XYZ point = profilePlacement;

		XYZ p1 = point + (-linePerpendicularDirection * pointOffset) + (thirdAxis * pointOffset);
		XYZ p2 = point + (linePerpendicularDirection * pointOffset) + (thirdAxis * pointOffset);
		XYZ p3 = point + (linePerpendicularDirection * pointOffset) + (-thirdAxis * pointOffset);
		XYZ p4 = point + (-linePerpendicularDirection * pointOffset) + (-thirdAxis * pointOffset);

		curves.Append(Autodesk.Revit.DB.Line.CreateBound(p1, p2));
		curves.Append(Autodesk.Revit.DB.Line.CreateBound(p2, p3));
		curves.Append(Autodesk.Revit.DB.Line.CreateBound(p3, p4));
		curves.Append(Autodesk.Revit.DB.Line.CreateBound(p4, p1));

		return curves;
	}
}