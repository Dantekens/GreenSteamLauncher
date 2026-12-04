using GreenSteam.Views.Pages;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace GreenSteam.ViewModels
{
    public class Game
    {
        public string Name { get; set; }
        public string Path { get; set; }
        public string ImagePath { get; set; }
    }
    class LibraryTest : BaseViwModel
    {
        public ObservableCollection<Game> games { get; set; } = new(){
        new Game
        {
            Name = "Minecraft",
            Path = @"D:\Games\Minecraft.exe",
            ImagePath = "pack://application:,,,/resorse/images/LogoName.png"
        },
        new Game
        {
            Name = "GTA V",
            Path = @"D:\Games\GTA5.exe",
            ImagePath = "pack://application:,,,/resorse/images/LogoName.png"
        },
        new Game
        {
            Name = "Terraria",
            Path = @"D:\Games\Terraria.exe",
            ImagePath = "pack://application:,,,/resorse/images/LogoName.png"
        }
        };

        private Game? _selectedGame;

        public Game? SelectedGame
        {
            get => _selectedGame;
            set
            {

                OnPropertyChanged(value,ref _selectedGame);
                OnPropertyChanged(nameof(IsDetailsOpen));
            }
        }

        public bool IsDetailsOpen => SelectedGame != null;
    }
}
