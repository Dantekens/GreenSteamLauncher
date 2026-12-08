using GreenSteam.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Windows;

namespace GreenSteam.Services
{
    public  class GameScannerService
    {
        //выбраные ехе файлы
        public List<Game>? BestFile { get; private set; }
        public List<Game>? ScanningDirectory(string path)
        {
            if (!Path.Exists(path)) { return null; }
            BestFile = new List<Game>(10);
            try
            {
                //перибираем в директории подпапка
                foreach (string directory in Directory.EnumerateDirectories(path, "*", SearchOption.TopDirectoryOnly))
                {
                    //масив  всех найденых ехе
                    List<ScanExeFile> metadataFile = new List<ScanExeFile>();
                    //название  папки
                    string directoryName = new DirectoryInfo(directory).Name;

                    //перибираем все ехе папки в поддирикторией
                    foreach (string file in Directory.EnumerateFiles(directory, "*.exe", new EnumerationOptions() { RecurseSubdirectories = true, IgnoreInaccessible = true, AttributesToSkip = FileAttributes.System | FileAttributes.Hidden }))
                    {
                        //записываем данные
                        ScanExeFile scanExeFile = new ScanExeFile
                        {
                            nameParent = directoryName,
                            pathExe = file,
                            source = 0

                        };
                        //даем баллы
                        scanExeFile.IsValidInfoFile(getDataInfoFile(file)).IsValidNameFile().IsGniFile().IsContains();
                        //добавляем в масив
                        metadataFile.Add(scanExeFile);
                    }
                    //выбираем лучший 
                    var best = metadataFile.OrderByDescending(file => file.source).FirstOrDefault();
                    if (best == null)
                        continue;
                    BestFile.Add(new Game
                    {
                        Name = Path.GetFileNameWithoutExtension(best.pathExe),
                        Path = best.pathExe,
                        PathIcon = GameIconService.ExtractAndSaveIcon(best.pathExe),
                        DataAdd = DateTime.Now,
                    });
                }
                return BestFile;
            }
            catch (IOException ex)
            {
                MessageBox.Show("сеть была закрыта или фаил удален", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return null;

            }
           

        } 
        public static bool ScanningFile(string path,ref Game? game)
        {
            if (!Path.Exists(path) || !Path.GetExtension(path).Equals(".exe",StringComparison.OrdinalIgnoreCase))
            {
                game = null;
                return false;
            }

            ScanExeFile scanExeFile = new ScanExeFile()
            {
                pathExe = path,
                nameParent = new DirectoryInfo(Path.GetDirectoryName(path)).Name,
                source = 0
            };
            scanExeFile.IsValidInfoFile(getDataInfoFile(path)).IsValidNameFile().IsGniFile().IsContains();

            if(scanExeFile.source < 20) 
            {
                game = null;
                return false;
            }
            game = new Game()
            {
                Name = Path.GetFileNameWithoutExtension(path),
                Path = path,
                PathIcon = GameIconService.ExtractAndSaveIcon(path),
                DataAdd = DateTime.Now

            };
            return true;
        }
        public static bool ScanningFileFromDirectory(string path,ref Game? game)
        {
            if (!Path.Exists(path)) { game = null; return false; }

            string nameParent = new DirectoryInfo(path).Name;
            try
            {
                List<ScanExeFile> scanExeFiles = new List<ScanExeFile>();
                foreach (string gamePath in Directory.EnumerateFiles(path, "*.exe", new EnumerationOptions() { RecurseSubdirectories = true, IgnoreInaccessible = true, AttributesToSkip = FileAttributes.System | FileAttributes.Hidden }))
                {
                    ScanExeFile scan = new ScanExeFile()
                    {
                        pathExe = gamePath,
                        nameParent = nameParent,
                        source = 0
                    };
                    scan.IsValidNameFile().IsGniFile().IsContains().IsValidInfoFile(getDataInfoFile(gamePath));
                    scanExeFiles.Add(scan);

                }
                var bestGame = scanExeFiles.OrderByDescending(game => game.source).FirstOrDefault();
                if (bestGame == null) { game = null; return false; }
                game = new Game
                {
                    Path = bestGame.pathExe,
                    Name = Path.GetFileNameWithoutExtension(bestGame.pathExe),
                    PathIcon = GameIconService.ExtractAndSaveIcon(bestGame.pathExe),
                    DataAdd = DateTime.Now
                };
                return true;
            }
            catch (IOException ex)
            {
                MessageBox.Show("сеть была закрыта или фаил удален", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;

            }
           
            
        }
        public bool getFiltedListGame(Func<Game,bool> filter,out List<Game>? games)
        {
            if (BestFile == null) 
            {
                games = null;
                return false;
            }
           
            games = BestFile?.Where(filter).ToList();
            return true;
        }
        public static bool CloneGameDelay(string baseDictionarySource, string destinationPathDictionary,CancellationToken token) 
        { 
            if(!Directory.Exists(baseDictionarySource) ) {  return false; }
            
            
            token.ThrowIfCancellationRequested();
            try
            {
               
                foreach (string file in Directory.EnumerateFiles(baseDictionarySource))
                {
                    token.ThrowIfCancellationRequested();
                    string nameSourceFile = Path.GetFileName(file);
                    string pathDestinationFile = Path.Combine(destinationPathDictionary, nameSourceFile);
                    var sourceFileInfo = new FileInfo(file);
                    var destinationFileInfo = new FileInfo(pathDestinationFile);
                    if (destinationFileInfo.Exists)
                    {
                        token.ThrowIfCancellationRequested();
                       
                        if (sourceFileInfo.Length == destinationFileInfo.Length && sourceFileInfo.LastWriteTimeUtc <= destinationFileInfo.LastWriteTimeUtc) continue;
                    }
                    token.ThrowIfCancellationRequested();
                    File.Copy(file, pathDestinationFile+".tmp", true);
                    File.Move(pathDestinationFile + ".tmp", pathDestinationFile ,true);
                }
                foreach(string dictinary in Directory.EnumerateDirectories(baseDictionarySource,"*",SearchOption.TopDirectoryOnly))
                {
                    string topdictinary = Path.Combine(destinationPathDictionary, new DirectoryInfo(dictinary).Name);
                    Directory.CreateDirectory(topdictinary);
                    if (!CloneGameDelay(dictinary, topdictinary, token)) return false;
                }
                return true;

            }catch(IOException ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }
        public static async Task<List<Game>?> ImportListGame(string pathJson)
        {
            if (!File.Exists(pathJson)) { return null; }
            using (var stream = File.OpenRead(pathJson))
            {
                return await JsonSerializer.DeserializeAsync<List<Game>>(stream);
            }
            
        }
        public static async Task<bool> ExportListGame(string pathJson,  List<Game> games)
        {
            if (!File.Exists(pathJson)) { return false; }
            using (var stream = File.Create(pathJson))
            {
                await JsonSerializer.SerializeAsync(stream, games,new JsonSerializerOptions
                 {
                     WriteIndented = true,
                     Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                 });
                return true;
            }

        }
        //берем метаданные  майла (доп инфу)
        public static async Task<SettingData?> ImportSettingData(string pathJson)
        {
            if (!File.Exists(pathJson)) { return null; }
            using (var stream = File.OpenRead(pathJson))
            {
                return await JsonSerializer.DeserializeAsync<SettingData>(stream);
            }
        }
        public static async Task<bool> ExportSettingData(string pathJson, SettingData games)
        {

            using (var stream = File.Create(pathJson))
            {
                await JsonSerializer.SerializeAsync(stream, games, new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                });
                return true;
            }

        }
        public static FileVersionInfo getDataInfoFile(string path) => FileVersionInfo.GetVersionInfo(path);
       
    }
}
