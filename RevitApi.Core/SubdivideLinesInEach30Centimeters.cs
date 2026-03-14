using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;

[Transaction(TransactionMode.Manual)]
public class SubdivideLinesInEach30Centimeters : ManagedExternalCommand
{
	protected override void Prepare()
	{
		Add(GetAllModelCurves);
		Add(GetInterestCurvesByLineStyleName);
		Add(ModelTesellatedInterestCurvesPoints);
	}

	List<ModelCurve> GetAllModelCurves()
	{
		var allModelCurves = new FilteredElementCollector(Doc)
			.OfClass(typeof(CurveElement))
			.WhereElementIsNotElementType()
			.OfType<ModelCurve>()
			.Cast<ModelCurve>()
			.ToList();

		return allModelCurves;
	}

	IEnumerable<ModelCurve> GetInterestCurvesByLineStyleName()
	{
		var a = (List<ModelCurve>)Get("GetAllModelCurves");
		return a.Where(b => b.LineStyle.Name.Equals("AlgDet"));
	}

	string ModelTesellatedInterestCurvesPoints() 
	{
		var a = (IEnumerable<ModelCurve>)Get("GetInterestCurvesByLineStyleName");
		var interestCurves = a.ToList();
		var interestCurvesCount = interestCurves.Count;

		var interestDistance = UnitUtils.ConvertToInternalUnits(.3, UnitTypeId.Meters);

		for (int h = 0; h < interestCurvesCount; h++)
		{
			var currentItem = interestCurves[h];

			var currentCurve = currentItem.GeometryCurve;

			var currentSubdivisions = Math.Round(currentCurve.ApproximateLength / interestDistance);

			var currentSubdivisionUnit = 1 / currentSubdivisions;

			if (currentSubdivisions <= 1)
				return "";

			for (int i = 0; i < currentSubdivisions; i++)
			{
				var currentSubdivision = currentSubdivisionUnit * (i);
				var nextSubdivision = currentSubdivision + currentSubdivisionUnit;

				//Show($"currentSubdivision: {currentSubdivision}\nnextSubdivision: {nextSubdivision}");

				var currentSubdivisionPoint = currentCurve.Evaluate(currentSubdivision, true);
				var nextSubdivisionPoint = currentCurve.Evaluate(nextSubdivision, true);

				var line = Line.CreateBound(currentSubdivisionPoint, nextSubdivisionPoint);

				var solid = RevitSolid.BarFromBoundedLine(Doc, line, .1);
				RevitDirectShape.GenericModelFromSolid(Doc, solid);
			}
		}

		return "";
	}
}
