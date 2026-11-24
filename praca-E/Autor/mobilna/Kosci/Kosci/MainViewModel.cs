using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace Kosci
{
    public partial class MainViewModel: ObservableObject
    {
        [ObservableProperty]
        private int _iloscKosci = 1;
        [ObservableProperty]
        private bool _switch = false;



        [RelayCommand]
        private async Task Rzut()
        {
            await Shell.Current.GoToAsync($"WynikPage");
        }

    }
}
