using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace Kosci
{
    public partial class Kosci: ObservableObject
    {
        public ObservableCollection<Kosc> kosci = new ObservableCollection<Kosc>();
    }
}
