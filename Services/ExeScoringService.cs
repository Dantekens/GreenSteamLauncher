using GreenSteam.Models;
using System;
using System.Collections.Generic;
using System.Reflection.PortableExecutable;
using System.Runtime.CompilerServices;
using System.Text;
using System.IO;
using System.Diagnostics;
using System.Linq;

namespace GreenSteam.Services
{
    //система  балов  для ехе файлов 
    static class ExeScoringService
    {
        //проверяет  являеться ли это графическим приложением
        static public ScanExeFile IsGniFile(this ScanExeFile exeFile)
        {
            try
            {
                using (var reader = new PEReader(File.OpenRead(exeFile.pathExe)))
                {
                    if (reader.PEHeaders.PEHeader?.Subsystem == Subsystem.WindowsGui)
                    {
                        exeFile.source += 20;
                    }
                    return exeFile;
                }
            }
            catch (IOException ex) { return exeFile; }
           

        }
        //проверяет информацию ехе  файла  по метаданным
        static public ScanExeFile IsValidInfoFile(this ScanExeFile exeFile, FileVersionInfo info) 
        {
            if(!string.IsNullOrEmpty(info.CompanyName)) exeFile.source += 5;
            if(!string.IsNullOrEmpty(info.FileDescription)) exeFile.source += 5;

            if(string.Equals(exeFile.nameParent,info.ProductName,StringComparison.OrdinalIgnoreCase)) exeFile.source += 30;
            return exeFile;
        }
        //проверяет  название  файла  с названием папки
        static public ScanExeFile IsValidNameFile(this ScanExeFile exeFile)
        {
           
            string nameFile = Path.GetFileNameWithoutExtension(exeFile.pathExe); 
            if (string.Equals(exeFile.nameParent,nameFile , StringComparison.OrdinalIgnoreCase)) exeFile.source += 30;
            return exeFile;
        }
        //проверяет на исключение в названии файла
        static public ScanExeFile IsContains(this ScanExeFile exeFile)
        {
            string[] unwantedWords =
                                    {
                                        "setup",
                                        "install",
                                        "uninstall",
                                        "unins",
                                        "updater",
                                        "crashreporter",
                                        "vcredist",
                                        "dxsetup",
                                        "script"
                                    };
            string nameExe = Path.GetFileNameWithoutExtension(exeFile.pathExe);
            if (unwantedWords.Any(word => nameExe.Contains(word, StringComparison.OrdinalIgnoreCase))) exeFile.source -= 100;
            return exeFile;
        }
    }
}
