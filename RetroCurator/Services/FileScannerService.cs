using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using RetroCurator.Models;

namespace RetroCurator.Services
{
    public class FileScannerService
    {
        private readonly string[] _supportedExtensions = { ".nes", ".sfc", ".smc", ".gen", ".md", ".chd", ".pbp", ".iso" };

        public List<Game> ScanDirectory(string rootPath)
        {
            var foundGames = new List<Game>();
            var files = Directory.GetFiles(rootPath, "*.*", SearchOption.AllDirectories);

            foreach (var file in files)
            {
                // Рядок 20: Додаємо Invariant
                var ext = Path.GetExtension(file).ToLowerInvariant();

                if (Array.Exists(_supportedExtensions, e => e == ext))
                {
                    foundGames.Add(new Game
                    {
                        Title = Path.GetFileNameWithoutExtension(file),
                        RomPath = file,
                        Platform = DeterminePlatform(ext),
                        FileHash = CalculateHash(file)
                    });
                }
            }
            return foundGames;
        }

        private string DeterminePlatform(string extension)
        {
            return extension switch
            {
                ".nes" => "NES",
                ".sfc" or ".smc" => "SNES",
                ".gen" or ".md" => "Sega Genesis",
                ".chd" or ".pbp" or ".iso" => "PS1 / CD-based",
                _ => "Unknown"
            };
        }

        private string CalculateHash(string filePath)
        {
            using var sha256 = System.Security.Cryptography.SHA256.Create();
            using var stream = File.OpenRead(filePath);
            var hash = sha256.ComputeHash(stream);
            // Використовуємо ToLowerInvariant замість звичайного ToLower
            return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
        }
    }
}