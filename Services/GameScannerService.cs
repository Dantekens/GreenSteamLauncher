using GreenSteam.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection.PortableExecutable;
using System.Text;

namespace GreenSteam.Services
{
    public class GameScannerService
    {
        private List<Game> bestFile = new List<Game>(10);
        public List<Game> ScanningDirectory(string path)
        {
            bestFile.Clear();
           
            foreach(string directory in Directory.EnumerateDirectories(path, "*", SearchOption.TopDirectoryOnly))
            {
                List<ScanExeFile> metadataFile = new List<ScanExeFile>();
                string directoryName = new DirectoryInfo(directory).Name;
                foreach(string file in Directory.EnumerateFiles(directory, "*.exe", SearchOption.AllDirectories))
                {
                    ScanExeFile scanExeFile = new ScanExeFile
                    {
                        nameParent = directoryName,
                        pathExe = file,
                        source = 0
                   
                    };  
                    scanExeFile.IsValidInfoFile(getDataInfoFile(file)).IsValidNameFile().IsGniFile().IsContains();
                    metadataFile.Add(scanExeFile);
                }
                var best = metadataFile.OrderByDescending(file => file.source).FirstOrDefault();
                if (best == null)
                    continue;
                bestFile.Add(new Game
                {
                    Name = Path.GetFileNameWithoutExtension(best.pathExe),
                    Path = best.pathExe,
                    PathIcon = GameIconService.ExtractAndSaveIcon(best.pathExe),
                    DataAdd = DateTime.Now,
                });
            }
            return bestFile;

        } 
        public FileVersionInfo getDataInfoFile(string path) => FileVersionInfo.GetVersionInfo(path);
       
    }
}
