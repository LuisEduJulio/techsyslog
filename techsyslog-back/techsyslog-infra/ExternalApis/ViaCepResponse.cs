using System.Text.Json.Serialization;

namespace Techsyslog.Infra.ExternalApis;
public sealed class ViaCepResponse
{
    [JsonPropertyName("erro")]
    public bool Erro { get; set; }

    [JsonPropertyName("logradouro")]
    public string? Logradouro { get; set; }

    [JsonPropertyName("bairro")]
    public string? Bairro { get; set; }

    [JsonPropertyName("localidade")]
    public string? Localidade { get; set; }

    [JsonPropertyName("uf")]
    public string? Uf { get; set; }
}