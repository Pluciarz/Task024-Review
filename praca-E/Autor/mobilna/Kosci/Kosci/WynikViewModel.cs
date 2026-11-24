using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;


namespace Kosci
{
    public partial class WynikViewModel: ObservableObject
    {
        [ObservableProperty]
        private TimeSpan _czas;
        [ObservableProperty]
        private string _kosc1;
        [ObservableProperty]
        private string _kosc2;
        [ObservableProperty]
        private string _kosc3;
        [ObservableProperty]
        private string _kosc4;
        [ObservableProperty]
        private string _kosc5;
        [ObservableProperty]
        private string _kosc6;
        [ObservableProperty]
        private int _wynik;

        private bool CzyZero = false; 

        [RelayCommand]
        private async Task Losuj()
        {
            Random random = new Random();
            if(CzyZero)
            {
                int pierwsza = random.Next(0, 6);
                int druga = random.Next(0, 6);
                int trzecia = random.Next(0, 6);
                int czwarta = random.Next(0, 6);
                int piąta = random.Next(0, 6);
                int szósta = random.Next(0, 6);
                Kosc1 = $"kosc{pierwsza}.png";
                Kosc2 = $"kosc{druga}.png";
                Kosc3 = $"kosc{trzecia}.png";
                Kosc4 = $"kosc{czwarta}.png";
                Kosc5 = $"kosc{piąta}.png";
                Kosc6 = $"kosc{szósta}.png";
                Wynik = pierwsza + druga + trzecia + czwarta + piąta + szósta;
            }
            else
            {
                int pierwsza = random.Next(1, 6);
                int druga = random.Next(1, 6);
                int trzecia = random.Next(1, 6);
                int czwarta = random.Next(1, 6);
                int piąta = random.Next(1, 6);
                int szósta = random.Next(1, 6);
                Kosc1 = $"kosc{pierwsza}.png";
                Kosc2 = $"kosc{druga}.png";
                Kosc3 = $"kosc{trzecia}.png";
                Kosc4 = $"kosc{czwarta}.png";
                Kosc5 = $"kosc{piąta}.png";
                Kosc6 = $"kosc{szósta}.png";
                Wynik = pierwsza + druga + trzecia + czwarta + piąta + szósta;

            }
                
            }

        [RelayCommand]
        private async Task Powrot()
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
