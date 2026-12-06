using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using System.Windows.Data;
using System.Windows.Input;
using GreenSteam.Models;
using GreenSteam.Services;
using GreenSteam.ViewModels.Command;
using Microsoft.Win32;

namespace GreenSteam.ViewModels
{
    class LibraryViewModel : BaseViewModel
    {
        //обработчики на  кнопки 
        public ICommand AddGameFromDirectoryCommand { get; }
        public ICommand CloseDetailViewCommand { get; }
        public ICommand FavoriteCommand { get; }
        public LibraryViewModel()
        {
            AddGameFromDirectoryCommand = new RelayCommand(InitGameDirectory_Click);
             CloseDetailViewCommand = new RelayCommand(CloseDetailGame_Click);
            FavoriteCommand = new RelayCommand(Favorite_Click);
            _GameView = CollectionViewSource.GetDefaultView(_ListAllGame);
        }
        public Game? _selectGame;

        
        public ObservableCollection<Game> _ListAllGame { get; private set; } = new ObservableCollection<Game>();
        public ICollectionView _GameView { get; private set; }

        public bool isOpenDetailGame { get => _selectGame != null; }
        public Game? SelectGame {
            get => _selectGame;
            set 
            {
                OnPropertyChanged(value, ref _selectGame, nameof(SelectGame));
                OnPropertyChanged(nameof(isOpenDetailGame));
            }
        }

        public void CustomFilterColection(Predicate<Game> filter) => _GameView.Filter = obj => obj is Game game && filter(game);
        public void ViewFavoritGame() => CustomFilterColection(game => game.IsFavorit);
        public void ViewAllGame() => _GameView.Filter = null;

        private  void CloseDetailGame_Click(object? parameter)
        {
            
            SelectGame = null;
        }
        private async void InitGameDirectory_Click(object? parameter)
        {
            var dialog = new OpenFolderDialog
            {
                Title = "выберете папку"
            };

            if (dialog.ShowDialog() != true) return;


            GameScannerService scan = new GameScannerService();
            List<Game> scannedGames = await Task.Run(() => scan.ScanningDirectory(dialog.FolderName));

            _ListAllGame.Clear();

            foreach (Game game in scannedGames)
            {
                _ListAllGame.Add(game);
            }
            _GameView.Refresh();
        }
        private void Favorite_Click(object? parameter)
        {
           if(parameter is Game game)
            {
                game.IsFavorit = !game.IsFavorit;
                _GameView.Refresh();
            }
        }

    }
}
