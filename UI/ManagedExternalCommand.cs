
using System.IO;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace UI;

[Transaction(TransactionMode.Manual)]
public abstract class ManagedExternalCommand : IExternalCommand
{
	private readonly List<Func<dynamic>> _actions = new();
	private readonly Dictionary<string, dynamic> _dto = new();
	private readonly bool _mustLog = Global.MustLog;
	protected Document? Doc { get; set; }

	protected abstract void Prepare();

	public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
	{
		Doc = commandData.Application.ActiveUIDocument.Document;
		Prepare();
		return Run();
	}

	protected void Add(Func<dynamic> action)
	{
		_actions.Add(action);
	}

	public virtual Result Run()
	{
		using Transaction t = new(Doc, $"{this.GetType().Name}");

		try
		{
			t.Start();

			var actionsCount = _actions.Count;
			for (int x = 0; x < actionsCount; x++)
			{
				var action = _actions[x];
				var actionName = $"{x + 1}.{action.Method.Name}";
				var actionResult = action();

				if (actionResult is null)
				{
					throw new Exception($"Action {actionName} returned null.");
				}

				_dto.Add(actionName, actionResult);
			}

			t.Commit();

			if (_mustLog)
			{
				File.WriteAllText(
				Path.Combine(
					Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
					"output.txt"
					)
				, System.Text.Json.JsonSerializer.Serialize(_dto)
				);
			}

			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			t.RollBack();
			System.Windows.MessageBox.Show(ex.Message);
			return Result.Failed;
		}
	}
}