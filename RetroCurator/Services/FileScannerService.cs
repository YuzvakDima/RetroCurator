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
                var ext = Path.GetExtension(file).ToLower();

                if (Array.Exists(_supportedExtensions, e => e == ext))
                {
                    foundGames.Add(new Game
                    {
                        Title = Path.GetFileNameWithoutExtension(file),
                        RomPath = file,
                        Platform = DeterminePlatform(ext),
                        FileHash = CalculateMD5(file)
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

        private string CalculateMD5(string filePath)
        {
            using var md5 = MD5.Create();
            using var stream = File.OpenRead(filePath);
            var hash = md5.ComputeHash(stream);
            return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
        }
    }
}