using ExamApp.ViewModels;

namespace ExamApp;

public partial class LosowaniePage : ContentPage
{
	public LosowaniePage(MainViewModel vm)
	{
		BindingContext = vm;
		InitializeComponent();
	}
}