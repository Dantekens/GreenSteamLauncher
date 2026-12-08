using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows;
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
       
        public ICommand StartGameCommand { get; }
        public ICommand CloseDetailViewCommand { get; }
        public ICommand SearchGameCommand { get; }


        public LibraryViewModel()
        {
           
            StartGameCommand = new RelayCommand(StartGame_Click);
             CloseDetailViewCommand = new RelayCommand(CloseDetailGame_Click);
            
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
        private string test;
        public string SearchQuery { get => test; 
            set 
            {
                test = value;
                SearchGame_Click(value);
            }  }


        private void SearchGame_Click(string search)
        {
            if(string.IsNullOrWhiteSpace(search)) {
                ViewAllGame();
                return;
            }
            
           
            CustomFilterColection(game => game.Name.StartsWith(search, StringComparison.OrdinalIgnoreCase));
        }

        public void CustomFilterColection(Predicate<Game> filter) => _GameView.Filter = obj => obj is Game game && filter(game);
        public void ViewFavoritGame() => CustomFilterColection(game => game.IsFavorit);
        public void ViewAllGame() => _GameView.Filter = null;

        private  void CloseDetailGame_Click(object? parameter)
        {
            
            SelectGame = null;
        }
       
       
        private  void StartGame_Click(object? parameter)
        {
            if(parameter is Game game)
            {
               if(game.PathLocal != null && File.Exists(game.PathLocal)) Start(game.PathLocal);
               else Start(game.Path);


            }
            
        }
        private void Start(string pathExe)
        {
            if (Path.Exists(pathExe) && Path.Exists(Path.GetDirectoryName(pathExe)))
            {
                try
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = pathExe,
                        WorkingDirectory = Path.GetDirectoryName(pathExe),
                        UseShellExecute = true
                    });
                }
                catch (Win32Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("сеть была закрыта или фаил удален", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }

            }
            else
            {
                MessageBox.Show("Ненайден фаил или директория", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

    }
}
