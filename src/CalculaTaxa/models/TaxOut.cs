using System.Text.Json.Serialization;
using CalculaTaxa;

public class TaxOut
{

    [JsonPropertyName("tax")]
    [JsonConverter(typeof(DecimalTwoPlacesConverter))]
    public decimal Tax { get; set; }
}
