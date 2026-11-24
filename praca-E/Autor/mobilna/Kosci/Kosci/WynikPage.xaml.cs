namespace Kosci;

public partial class WynikPage : ContentPage
{
	public WynikPage(WynikViewModel vm)
	{
		BindingContext = vm;
		InitializeComponent();
	}
}