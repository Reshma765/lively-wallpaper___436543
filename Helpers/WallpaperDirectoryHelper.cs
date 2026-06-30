using Lively.Common;
using System.Collections.Generic;
using System.IO;

namespace Lively.Helpers
{
    public static class WallpaperDirectoryHelper
    {
        /// <summary>
        /// Collects all top-level subdirectories from the wallpaper install and temp-install folders.
        /// </summary>
        public static List<string> GetWallpaperDirectories(string wallpaperDir)
        {
            var directories = new List<string>();
            string[] folderPaths = {
                Path.Combine(wallpaperDir, Constants.CommonPartialPaths.WallpaperInstallDir),
                Path.Combine(wallpaperDir, Constants.CommonPartialPaths.WallpaperInstallTempDir)
            };
            foreach (var folderPath in folderPaths)
            {
                try
                {
                    directories.AddRange(Directory.GetDirectories(folderPath, "*", SearchOption.TopDirectoryOnly));
                }
                catch { /* Directory may not exist */ }
            }
            return directories;
        }
    }
}
