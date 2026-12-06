using GreenSteam.Models;
using GreenSteam.Services;
using GreenSteam.ViewModels.Command;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace GreenSteam.ViewModels
{
    class MainViewModel : BaseViewModel
    {
        public ICommand AddGameCommand { get; }
        public ICommand AddGameFromDirectoryCommand { get; }
        public ICommand ViewFavoritGame { get; }
        public ICommand ViewAllGame { get; }
        public ICommand FavoriteCommand { get; }
        public ICommand ExportGameFromJson {  get; }
        public ICommand ImportGameFromJson { get; }


        public LibraryViewModel Library { get; set; } = new(); 
        public NavigationDrawerViewModel Navigation { get; set; } = new();
        public MainViewModel()
        {
            ImportGameFromJson = new RelayCommand(ImportGameFromJson_Click);
            ExportGameFromJson = new RelayCommand(ExportGameFromJson_Click);
            FavoriteCommand = new RelayCommand(Favorite_Click);
            ViewFavoritGame = new RelayCommand(ViewFavoritGame_Click);
            ViewAllGame = new RelayCommand(ViewAllGame_Click);
            AddGameCommand = new RelayCommand(InitGame_Click);
            AddGameFromDirectoryCommand = new RelayCommand(InitGameDirectory_Click);
        }
        private bool isDowlandGame;
        public bool isDowlGame { get => isDowlandGame; set => OnPropertyChanged(value, ref isDowlandGame,nameof(isDowlGame)); }
        public int GamesCount => Library._ListAllGame?.Count ?? 0;
        
        public int FavoriteGamesCount => Library._ListAllGame.Count(game => game.IsFavorit);


        private async void ExportGameFromJson_Click(object? parameter)
        {
            var dialog = new SaveFileDialog
            {
                Filter = "Программы (*.json)|*.json",
                Title = "Выберите джсон для экспорта"
            };
            if (dialog.ShowDialog() != true) return;

            GameScannerService scan = new GameScannerService();
            await scan.ExportListGame(dialog.FileName,Library._ListAllGame.ToList());
        }

        private async void ImportGameFromJson_Click(object? parameter)
        {
            var dialog = new OpenFileDialog
            {
                Filter = "Программы (*.json)|*.json",
                Title = "Выберите джсон для импорта"
            };
            if (dialog.ShowDialog() != true) return;

            GameScannerService scan = new GameScannerService();
            AddGameFromCollection(await scan.ImportListGame(dialog.FileName));
        }
        private void AddGameFromCollection(List<Game>? games)
        {
            if (games is null) return;
            Library._ListAllGame.Clear();

            foreach (Game game in games)
            {
                Library._ListAllGame.Add(game);
            }
            isDowlGame = false;
            OnPropertyChanged(nameof(GamesCount));
            Library._GameView.Refresh();
        }
        private async void InitGameDirectory_Click(object? parameter)
        {
            var dialog = new OpenFolderDialog
            {
                Title = "выберете папку"
            };

            if (dialog.ShowDialog() != true) return;

            isDowlGame = true;
            GameScannerService scan = new GameScannerService();
          
            AddGameFromCollection(await Task.Run(() => scan.ScanningDirectory(dialog.FolderName)));


        }
        private async void InitGame_Click(object? parameter)
        {

            var dialog = new OpenFileDialog
            {
                Title = "Выберете фаил",
                CheckPathExists = false,
                CheckFileExists = false,
                Filter = "Программы (*.exe)|*.exe",
                ValidateNames = false
            };
            if (!dialog.ShowDialog() == true) return;

            string pathObject = dialog.FileName;
            GameScannerService scan = new GameScannerService();
            isDowlGame = true;
            Game? game = null;
            await Task.Run(() => scan.ScanningFile(pathObject, ref game));

            if (game != null)
            {
                Library._ListAllGame.Add(game);
                OnPropertyChanged(nameof(GamesCount));
                isDowlGame = false;
                Library._GameView.Refresh();
                return;
            }
            MessageBox.Show("Выберете другой exe фаил", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        private async void ViewFavoritGame_Click(object? parameter) => Library.ViewFavoritGame();
        private async void ViewAllGame_Click(object? parameter) => Library.ViewAllGame();
        private void Favorite_Click(object? parameter)
        {
            if (parameter is Game game)
            {
                game.IsFavorit = !game.IsFavorit;
                OnPropertyChanged(nameof(FavoriteGamesCount));
                Library._GameView.Refresh();
            }
        }



    }
}
