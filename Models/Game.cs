using GreenSteam.Services;

using System;
using System.Collections.Generic;
using System.Text;

namespace GreenSteam.Models
{
    public class Game : ObservableObject
    {
        public bool _isFavorit;
        public string Name { get; set; }
        public string Path { get; set; }
        public string PathLocal { get; set; }
        public string PathIcon { get; set; }
        public bool IsFavorit 
        {
            get => _isFavorit;
            set => OnPropertyChanged(value,ref _isFavorit);
        }
        public DateTime DataAdd { get; set; }
    }
}
