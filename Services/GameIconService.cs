using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing.Imaging;
using System.Drawing;
using System.IO;

namespace GreenSteam.Services
{
    class GameIconService
    {
        //вытаскиваем с  ехе  иконку и конвертируем в png
        static public string? ExtractAndSaveIcon(string ExePath)
        {
            try
            {
                string pathDirectory = Path.GetDirectoryName(ExePath)!;
                string namefile = Path.GetFileNameWithoutExtension(ExePath);
                string iconPath = Path.Combine(pathDirectory, namefile + ".png");
                if (File.Exists(iconPath)) return iconPath;
               using Icon? icon = Icon.ExtractAssociatedIcon(ExePath);
                if (icon == null) return null;


                using (Bitmap bitmap = icon.ToBitmap())
                {
                    bitmap.Save(iconPath, ImageFormat.Png);
                    return iconPath;
                }
            } catch(IOException ex) { return null; }
            catch (Exception ex) { return null; }

        }
    }
}
