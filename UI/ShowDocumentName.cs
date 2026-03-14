using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;

namespace UI;

[Transaction(TransactionMode.Manual)]
public class ShowDocumentName : ManagedExternalCommand
{
	protected override void Prepare()
	{
		Add(ShowDocumentTitle);
	}

	private string ShowDocumentTitle()
	{
		var title = Doc?.Title ?? "No document";
		System.Windows.MessageBox.Show(title);
		return title;
	}
}
