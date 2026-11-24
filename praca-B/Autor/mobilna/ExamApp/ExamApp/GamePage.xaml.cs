using System;
using System.Collections.Generic;
using System.Text;

namespace ExamApp
{
    public partial class GamePage
    {
        private async void OnBackClicked(object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
