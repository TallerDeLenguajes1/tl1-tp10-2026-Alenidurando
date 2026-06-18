namespace paises;
using System.Text.Json.Serialization;


public class Country
{
    [JsonPropertyName("country_id")]
    public string CountryId { get; set; }

    [JsonPropertyName("probability")]
    public double Probability { get; set; }
}

public class NationalizeResponse
{
    [JsonPropertyName("name")]
    public string Name { get; set; }

    [JsonPropertyName("country")]
    public List<Country> Country { get; set; }

    [JsonPropertyName("count")]
    public int Count { get; set; }
}