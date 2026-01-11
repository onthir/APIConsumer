using System.Text.Json;
using Testing.Models;

namespace Testing.Services
{
    public class APIReader: IAPIReader
    {
        private readonly HttpClient _httpClient;
        public APIReader(HttpClient httpClient) {
            _httpClient = httpClient;
        }


        public async Task<(bool Ok, string? error, JsonDocument? json)> FetchJsonAsync(string endpoint)
        {
            try
            {
                using var response = await _httpClient.GetAsync(endpoint);

                if (!response.IsSuccessStatusCode)
                    return (false, $"HTTP {(int)response.StatusCode}", null);

                var stream = await response.Content.ReadAsStreamAsync();

                try
                {
                    var json = JsonDocument.Parse(stream);
                    return (true, null, json);
                }
                catch (JsonException)
                {
                    return (false, "Response was not valid JSON.", null);
                }
            }
            catch (TaskCanceledException)
            {
                return (false, "Request timed out.", null);
            }
            catch (HttpRequestException ex)
            {
                return (false, ex.Message, null);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }


    }
}
