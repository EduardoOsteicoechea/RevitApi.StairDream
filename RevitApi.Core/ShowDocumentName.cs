using Autodesk.Revit.Attributes;

[Transaction(TransactionMode.Manual)]
public class ShowDocumentName : ManagedExternalCommand
{
	protected override void Prepare()
	{
		Add(ShowDocumentTitle);
	}

	public string ShowDocumentTitle()
	{
		var title = Doc?.Title ?? "No document";
		System.Windows.MessageBox.Show(title);
		return title;
	}
}