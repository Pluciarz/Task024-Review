namespace ExamApp
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
            var liczbaKosci = this.FindByName<Label>("liczbaKosci");
            
        }

        public async void OnThrowClicked(object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(GamePage));

        }
        private void sliderChange(object? sender, ValueChangedEventArgs e)
        {
            double nowaWartosc = Math.Round(e.NewValue);
            liczbaKosci.Text = nowaWartosc.ToString();

        }
    }
}
