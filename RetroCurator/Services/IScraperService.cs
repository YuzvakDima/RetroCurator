using System.Threading.Tasks;
using RetroCurator.Models;

namespace RetroCurator.Services
{
    public interface IScraperService
    {
        Task<Game> FetchMetadataAsync(string title, string platform);
    }
}