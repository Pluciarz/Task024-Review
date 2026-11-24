using ExamApp.ViewModels;

namespace ExamApp
{
    public partial class MainPage : ContentPage
    {
        public MainPage(MainPageViewModel  VM)
        {
            InitializeComponent();
            BindingContext = VM;
        }

    }
}
