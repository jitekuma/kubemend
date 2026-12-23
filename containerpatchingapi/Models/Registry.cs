using System.Text.Json.Serialization;

namespace clustercontainerpatchingapi.Models
{
    public class Registry
    {
        [JsonPropertyName("name")]
        [JsonRequired]
        public required string Name { get; set; }

        [JsonPropertyName("loginurl")]
        [JsonRequired]
        public required string LoginUrl { get; set; }
    }
}
