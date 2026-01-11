
using System.Text.Json;
using Testing.Models;
namespace Testing.Services
{
    public interface IAPIReader
    {
        public Task<(bool Ok, string? error, JsonDocument? json)> FetchJsonAsync(string endpoint);


    }
}
