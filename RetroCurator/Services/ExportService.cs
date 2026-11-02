using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using System.Xml.Linq;
using RetroCurator.Models;

namespace RetroCurator.Services
{
    public class ExportService
    {
        public async Task ExportLibraryAsync(IEnumerable<Game> games, string exportDirectory)
        {
            // 1. Санітизація та нормалізація шляху (вирішує зауваження SonarCloud)
            if (string.IsNullOrWhiteSpace(exportDirectory)) return;
            string safeExportDir = Path.GetFullPath(exportDirectory);

            var rootElement = new XElement("gameList");

            // 2. Використовуємо безпечний шлях для створення папки
            var imagesDir = Path.Combine(safeExportDir, "images");
            Directory.CreateDirectory(imagesDir);

            using var httpClient = new HttpClient();

            foreach (var game in games)
            {
                // 3. Гарантуємо, що береться ЛИШЕ ім'я файлу, без ін'єкцій шляху
                var romFileName = Path.GetFileName(game.RomPath);
                var destRomPath = Path.Combine(safeExportDir, romFileName);

                string imageXmlPath = string.Empty;

                if (File.Exists(game.RomPath) && !File.Exists(destRomPath))
                {
                    File.Copy(game.RomPath, destRomPath, true);
                }

                if (!string.IsNullOrEmpty(game.CoverImagePath) && game.CoverImagePath.StartsWith("http"))
                {
                    var imageFileName = Path.GetFileNameWithoutExtension(romFileName) + "-image.jpg";
                    var destImagePath = Path.Combine(imagesDir, imageFileName);

                    try
                    {
                        var imageBytes = await httpClient.GetByteArrayAsync(game.CoverImagePath);
                        await File.WriteAllBytesAsync(destImagePath, imageBytes);

                        imageXmlPath = $"./images/{imageFileName}";
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Помилка завантаження картинки: {ex.Message}");
                    }
                }

                var gameElement = new XElement("game",
                    new XElement("path", $"./{romFileName}"),
                    new XElement("name", game.Title),
                    new XElement("desc", game.Description ?? string.Empty)
                );

                if (game.ReleaseYear.HasValue)
                {
                    gameElement.Add(new XElement("releasedate", $"{game.ReleaseYear}0101T000000"));
                }

                if (!string.IsNullOrEmpty(imageXmlPath))
                {
                    gameElement.Add(new XElement("image", imageXmlPath));
                }

                rootElement.Add(gameElement);
            }

            var doc = new XDocument(new XDeclaration("1.0", "utf-8", "yes"), rootElement);
            doc.Save(Path.Combine(exportDirectory, "gamelist.xml"));
        }
    }
}