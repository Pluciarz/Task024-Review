using ExamApp.ViewModels;

namespace ExamApp;

public partial class LosowaniePage : ContentPage
{
	public LosowaniePage(LosowanieViewModel VM)
	{
		InitializeComponent();
        BindingContext = VM;
    }
}