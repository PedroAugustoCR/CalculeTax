using System.Text.Json;

namespace CalculaTaxa
{
    public static class GlobalJsonOptions
    {
        public static readonly JsonSerializerOptions ReadOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        public static readonly JsonSerializerOptions WriteOptions = new JsonSerializerOptions
        {
            WriteIndented = false
        };
    }
}
