using Microsoft.AspNetCore.Hosting;
using System.IO;

namespace BabyMedicine.Infrastructure
{
    public static class LibraryConfig
    {
        public static void CopyLibraryFiles(IWebHostEnvironment environment)
        {
            var packageRoot = Path.Combine(environment.ContentRootPath, "wwwroot", "lib");
            
            // Ensure the directory exists
            if (!Directory.Exists(packageRoot))
            {
                Directory.CreateDirectory(packageRoot);
            }
            
            // Setup AdminLTE directory
            var adminLteSrc = Path.Combine(environment.ContentRootPath, "node_modules", "admin-lte");
            var adminLteDest = Path.Combine(packageRoot, "adminlte");
            
            if (Directory.Exists(adminLteDest))
            {
                Directory.Delete(adminLteDest, true);
            }
            
            // Create destination directory if it doesn't exist
            if (!Directory.Exists(adminLteDest))
            {
                Directory.CreateDirectory(adminLteDest);
            }
            
            // Copy AdminLTE files
            CopyDirectory(adminLteSrc, adminLteDest);
            
            // Setup Chart.js directory
            var chartJsSrc = Path.Combine(environment.ContentRootPath, "node_modules", "chart.js", "dist");
            var chartJsDest = Path.Combine(packageRoot, "chart.js");
            
            if (Directory.Exists(chartJsDest))
            {
                Directory.Delete(chartJsDest, true);
            }
            
            // Create destination directory if it doesn't exist
            if (!Directory.Exists(chartJsDest))
            {
                Directory.CreateDirectory(chartJsDest);
            }
            
            // Copy Chart.js files
            CopyDirectory(chartJsSrc, chartJsDest);
        }
        
        private static void CopyDirectory(string sourceDir, string destinationDir)
        {
            // Get the subdirectories for the specified directory
            var dir = new DirectoryInfo(sourceDir);
            
            if (!dir.Exists)
            {
                throw new DirectoryNotFoundException($"Source directory not found: {sourceDir}");
            }
            
            // Get the files in the directory and copy them to the new location
            foreach (var file in dir.GetFiles())
            {
                string targetFilePath = Path.Combine(destinationDir, file.Name);
                file.CopyTo(targetFilePath, true);
            }
            
            // If copying subdirectories, copy them and their contents to new location
            foreach (var subDir in dir.GetDirectories())
            {
                string newDestinationDir = Path.Combine(destinationDir, subDir.Name);
                Directory.CreateDirectory(newDestinationDir);
                CopyDirectory(subDir.FullName, newDestinationDir);
            }
        }
    }
}