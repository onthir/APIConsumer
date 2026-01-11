
namespace Testing.Models
{
    public class JsonTableViewModel
    {
        public string? Endpoint { get; set; }
        public string? Error { get; set; }
        public List<string> Columns { get; set; } = new();
        public List<Dictionary<string, string>> Rows { get; set; } = new();

    }
}
