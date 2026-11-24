using System;
using System.Collections.Generic;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ExamApp.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        string _tak = "tak";
        [ObservableProperty]
        string _ilosckosci;
        [ObservableProperty]
        int _sliderwartosc;
        [ObservableProperty]
        bool _wartosczero;
        [ObservableProperty]
        string _zrodlozdjecie1 = "kosc0.png";
        [ObservableProperty]
        string _zrodlozdjecie2 = "kosc0.png";
        [ObservableProperty]
        string _zrodlozdjecie3 = "kosc0.png";
        [ObservableProperty]
        string _zrodlozdjecie4 = "kosc0.png";
        [ObservableProperty]
        string _zrodlozdjecie5 = "kosc0.png";
        [ObservableProperty]
        string _zrodlozdjecie6 = "kosc0.png";

        [RelayCommand]
       public async Task Rzuc()
        {
            //await Shell
        }

        







    }
}
