using System;
using System.Collections.Generic;
using System.Text;

namespace GreenSteam.ViewModels
{
    class MainViewModel : BaseViewModel
    {
        public LibraryViewModel Library { get; set; } = new();

    }
}
