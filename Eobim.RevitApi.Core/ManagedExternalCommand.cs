using System.IO;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

[Transaction(TransactionMode.Manual)]
public abstract class ManagedExternalCommand : IExternalCommand
{
	private readonly List<Func<dynamic>> _actions = new();
	protected readonly Dictionary<string, dynamic> _dto = new();
	protected Document? Doc { get; set; }

	protected abstract void Prepare();

	public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
	{
		Doc = commandData.Application.ActiveUIDocument.Document;
		Prepare();
		return Run();
	}

	protected static void Show(string a)
	{
		System.Windows.MessageBox.Show(a);
	}

	protected dynamic Get(string a)
	{
		return _dto[a];
	}

	protected void Add(Func<dynamic> action)
	{
		_actions.Add(action);
	}

	public virtual Result Run()
	{
		using (Transaction t = new(Doc, $"{this.GetType().Name}"))
		{
			try
			{
				t.Start();

				var actionsCount = _actions.Count;
				for (int x = 0; x < actionsCount; x++)
				{
					var action = _actions[x];
					var actionName = $"{action.Method.Name}";
					var actionResult = action();

					if (actionResult is null)
					{
						throw new Exception($"Action {actionName} returned null.");
					}

					_dto.Add(actionName, actionResult);
				}

				t.Commit();
			}
			catch (Exception ex)
			{
				if (t.GetStatus() == TransactionStatus.Started)
				{
					t.RollBack();
				}
				Show(ex.Message);
			}
		}

		//try
		//{
		//	if (Global.MustLog)
		//	{
		//		var desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
		//		var fullPath = Path.Combine(desktopPath, "output.txt");

		//		var options = new System.Text.Json.JsonSerializerOptions { WriteIndented = true };
		//		var jsonString = System.Text.Json.JsonSerializer.Serialize(_dto, options);

		//		File.WriteAllText(fullPath, jsonString);

		//		Show($"Success! File saved to: {fullPath}");
		//	}
		//}
		//catch (Exception ex)
		//{
		//	Show(ex.Message);
		//}

		return Result.Succeeded;
	}
}