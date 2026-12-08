using GreenSteam.Models;
using GreenSteam.Services;
using GreenSteam.ViewModels.Command;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Windows;
using System.Windows.Input;

namespace GreenSteam.ViewModels
{
    class MainViewModel : BaseViewModel
    {
        public ICommand AddGameCommand { get; }
        public ICommand AddGameFromDirectorysCommand { get; }
        public ICommand AddGameFromDirectoryCommand { get; }
        public ICommand ViewFavoritGame { get; }
        public ICommand ViewAllGame { get; }
        public ICommand FavoriteCommand { get; }
        public ICommand ExportGameFromJson {  get; }
        public ICommand ImportGameFromJson { get; }
        public ICommand CloneDirectoryGame { get; }

        public CancellationTokenSource CancellationToken { get; set; }
        public LibraryViewModel Library { get; set; } = new(); 
        public NavigationDrawerViewModel Navigation { get; set; } = new();
        public  MainViewModel()
        {
            settingData = new SettingData();
            InitProject();
            CloneDirectoryGame = new RelayCommand(CloneDirectoryGame_Click);
            ImportGameFromJson = new RelayCommand(ImportGameFromJson_Click);
            ExportGameFromJson = new RelayCommand(ExportGameFromJson_Click);
            FavoriteCommand = new RelayCommand(Favorite_Click);
            ViewFavoritGame = new RelayCommand(ViewFavoritGame_Click);
            ViewAllGame = new RelayCommand(ViewAllGame_Click);
            AddGameCommand = new RelayCommand(InitGame_Click);
            AddGameFromDirectoryCommand = new RelayCommand(InitGameDirectory_Click);
            AddGameFromDirectorysCommand = new RelayCommand(InitGameDirectorys_Click);
           
        }
        private bool isDowlandGame;
        public bool isDowlGame { get => isDowlandGame; set => OnPropertyChanged(value, ref isDowlandGame,nameof(isDowlGame)); }
        public int GamesCount => Library._ListAllGame?.Count ?? 0;
        
        public int FavoriteGamesCount => Library._ListAllGame.Count(game => game.IsFavorit);

        public SettingData settingData {  get; set; }
        public string PathFileSetting {  get; set; }
        private async Task InitProject()
        {
            
            PathFileSetting = @"C:\GreenSteam\setting.json";
            string? pathBaseFolder = Path.GetDirectoryName(PathFileSetting);
            settingData.PathLibraryJson = Path.Combine(pathBaseFolder, "library.json");
           
            if (!File.Exists(PathFileSetting) && pathBaseFolder is not null) 
            {
                Directory.CreateDirectory(pathBaseFolder);
                File.Create(PathFileSetting).Close();
               
               
                await GameScannerService.ExportSettingData(PathFileSetting, settingData);
               
            }
            if (!File.Exists(settingData.PathLibraryJson))
            {
                File.Create(settingData.PathLibraryJson).Close();
                await GameScannerService.ExportListGame(settingData.PathLibraryJson, Library._ListAllGame.ToList());
            }


            AddListGameFromCollection(await GameScannerService.ImportListGame(settingData.PathLibraryJson));
        }
        private async void ExportGameFromJson_Click(object? parameter)
        {
            var dialog = new SaveFileDialog
            {
                Filter = "Программы (*.json)|*.json",
                Title = "Выберите джсон для экспорта",
                FileName = "library.json"
            };
            if (dialog.ShowDialog() != true) return;
            try
            {
                if (File.Exists(settingData.PathLibraryJson))
                {
                    File.Copy(settingData.PathLibraryJson, dialog.FileName,overwrite: true);
                    return;
                }

                await GameScannerService.ExportListGame(dialog.FileName, Library._ListAllGame.ToList());

            }
            catch(UnauthorizedAccessException ex)
            {
                MessageBox.Show("Увас нет прав к данному  файлу","Error",MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }


        }

        private async void ImportGameFromJson_Click(object? parameter)
        {
            var dialog = new OpenFileDialog
            {
                Filter = "Программы (*.json)|*.json",
                Title = "Выберите джсон для импорта"
            };
            if (dialog.ShowDialog() != true) return;

            try
            {
                AddListGameFromCollection(await GameScannerService.ImportListGame(dialog.FileName));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            
        }
        private async void AddListGameFromCollection(IEnumerable<Game>? games)
        {
            if (games is null || games.Count() == 0  ) return;
            
            var allPathGame = new HashSet<string>(Library._ListAllGame.Select(game => game.Path));
            bool isAddGame = false;
            foreach (Game game in games)
            {
                if (allPathGame.Add(game.Path))
                {
                    Library._ListAllGame.Add(game);
                    isAddGame = true;
                }
                
            }
           
            if (!isAddGame) return; 

            OnPropertyChanged(nameof(GamesCount));
           
            Library._GameView.Refresh();
            if (!await GameScannerService.ExportListGame(settingData.PathLibraryJson, Library._ListAllGame.ToList())) InitProject();
        }
        private async void AddGameFromCollection(Game? game)
        {
            if (game is null) return;


            bool isAddGame = false;
            if (!Library._ListAllGame.Any(games => object.Equals(game.Path, games.Path)))
            {
               Library._ListAllGame.Add(game);
                isAddGame= true;
            }
            if (!isAddGame) return;
            OnPropertyChanged(nameof(GamesCount));
            isDowlGame = false;
            Library._GameView.Refresh();
            
            if (!await GameScannerService.ExportListGame(settingData.PathLibraryJson, Library._ListAllGame.ToList())) InitProject();
         


        }
        private async void InitGameDirectorys_Click(object? parameter)
        {
            var dialog = new OpenFolderDialog
            {
                Title = "выберете папку"
            };

            if (dialog.ShowDialog() != true) return;

           
            GameScannerService scan = new GameScannerService();
            isDowlGame = true;
            AddListGameFromCollection(await Task.Run(() => scan.ScanningDirectory(dialog.FolderName)));
            isDowlGame = false;


        }
        private async void InitGameDirectory_Click(object? parameter)
        {
            var dialog = new OpenFolderDialog
            {
                Title = "выберете папку"
            };

            if (dialog.ShowDialog() != true) return;

            Game game = null;
            isDowlGame = true;
            await Task.Run(() => GameScannerService.ScanningFileFromDirectory(dialog.FolderName, ref  game));
            AddGameFromCollection(game);
            isDowlGame = false;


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
            
           
            Game? game = null;
            isDowlGame = true;
            await Task.Run(() => GameScannerService.ScanningFile(pathObject, ref game));

            AddGameFromCollection(game);
            isDowlGame = false;
        }
       
        private async void CloneDirectoryGame_Click(object? parameter)
        {
            if (parameter is not Game game) return;
            CancellationToken = new CancellationTokenSource();
           
            string SourceFolder = Path.GetDirectoryName(game.Path);
            string baseFolder = Path.Combine(Path.GetDirectoryName(PathFileSetting), "Games",new DirectoryInfo(Path.GetDirectoryName(game.Path)).Name);
            Directory.CreateDirectory(baseFolder);
            game.PathLocal = baseFolder;
            if (GameScannerService.CloneGameDelay(SourceFolder, baseFolder, CancellationToken.Token)) 
            {
                game.PathLocal = Path.Combine(baseFolder, Path.GetFileName(game.Path));
                game.PathLocal = Path.Combine(baseFolder, Path.GetFileName(game.PathIcon));
                if (!await GameScannerService.ExportListGame(settingData.PathLibraryJson, Library._ListAllGame.ToList())) InitProject();
            } 
        }



        private  void ViewFavoritGame_Click(object? parameter) => Library.ViewFavoritGame();
        private  void ViewAllGame_Click(object? parameter) => Library.ViewAllGame();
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
