using System.Text.Json.Serialization;

namespace KingsQuickGottaGoToSummerhouse.Dto
{
    public class KingDto
    {
        [JsonPropertyName("id")]
        public required int Id { get; set; }

        [JsonPropertyName("nm")]
        public required string Name { get; set; }

        [JsonPropertyName("cty")]
        public required string Country { get; set; }

        [JsonPropertyName("hse")]
        public required string House { get; set; }

        [JsonPropertyName("yrs")]
        public required string Years { get; set; }
    }
}
