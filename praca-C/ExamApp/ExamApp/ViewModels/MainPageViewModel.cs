using System;
using System.Collections.Generic;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ExamApp.ViewModels
{
    public partial class MainPageViewModel : ObservableObject
    {

        [ObservableProperty]
        int wartosc_suwaka = 1;
        [ObservableProperty]
        bool wartosc_zero = true;


        [RelayCommand]
        async void Rzut()
        {
            await Shell.Current.GoToAsync(nameof(LosowaniePage));
        }



    }
}


