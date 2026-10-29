using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Ookii.Dialogs.Wpf; 
using RetroCurator.Data;
using RetroCurator.Models;
using RetroCurator.Services; 
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace RetroCurator.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<Game> _games = new();

        public MainViewModel()
        {
            LoadGames();
        }

        private void LoadGames()
        {
            using var db = new AppDbContext();
            db.Database.EnsureCreated();
            Games = new ObservableCollection<Game>(db.Games.ToList());
        }

        [RelayCommand]
        private async Task ScanFolderAsync()
        {
            var dialog = new VistaFolderBrowserDialog
            {
                Description = "Оберіть папку з ретро-іграми",
                UseDescriptionForTitle = true
            };

            if (dialog.ShowDialog() == true)
            {
                var scanner = new FileScannerService();

                var scannedGames = await Task.Run(() => scanner.ScanDirectory(dialog.SelectedPath));

                using var db = new AppDbContext();
                int addedCount = 0;

                foreach (var game in scannedGames)
                {
                    if (!db.Games.Any(g => g.RomPath == game.RomPath))
                    {
                        db.Games.Add(game);
                        Games.Add(game); 
                        addedCount++;
                    }
                }

                await db.SaveChangesAsync(); 
                MessageBox.Show($"Сканування завершено! Додано нових ігор: {addedCount}", "RetroCurator");
            }
        }

        [ObservableProperty]
        private Game _selectedGame;

        [RelayCommand]
        private async Task ScrapeMetadataAsync()
        {
            if (SelectedGame == null)
            {
                MessageBox.Show("Будь ласка, оберіть гру зі списку для завантаження даних.", "Увага");
                return;
            }

            var scraper = new RawgScraperService();

            var metadata = await scraper.FetchMetadataAsync(SelectedGame.Title, SelectedGame.Platform);

            SelectedGame.Description = metadata.Description;
            SelectedGame.ReleaseYear = metadata.ReleaseYear;
            SelectedGame.CoverImagePath = metadata.CoverImagePath;

            using var db = new AppDbContext();
            db.Games.Update(SelectedGame);
            await db.SaveChangesAsync();

            var temp = SelectedGame;
            SelectedGame = null;
            SelectedGame = temp;

            MessageBox.Show("Метадані успішно оновлено!", "RetroCurator");
        }

        [RelayCommand]
        private async Task SaveManualChangesAsync()
        {
            if (SelectedGame == null) return;

            using var db = new AppDbContext();
            db.Games.Update(SelectedGame);
            await db.SaveChangesAsync();

            MessageBox.Show("Зміни успішно збережено в базі!", "RetroCurator");
        }

        [RelayCommand]
        private async Task ExportLibraryAsync() 
        {
            if (Games.Count == 0)
            {
                MessageBox.Show("Колекція порожня. Немає що експортувати.", "Увага");
                return;
            }

            var dialog = new VistaFolderBrowserDialog
            {
                Description = "Оберіть папку для експорту (наприклад, SD-карту)",
                UseDescriptionForTitle = true
            };

            if (dialog.ShowDialog() == true)
            {
                var exporter = new ExportService();

                await exporter.ExportLibraryAsync(Games, dialog.SelectedPath);

                MessageBox.Show($"Експорт завершено!\nІгри, картинки та gamelist.xml зібрано у папці:\n{dialog.SelectedPath}", "RetroCurator");
            }
        }
    }
}