using clustercontainerpatchingapi.Models;
using k8s.Models;
using System.Text.Json.Serialization;

namespace clustercontainerpatchingapi.KubernetesStorage
{
    public class RegistryResource
    {
        [JsonPropertyName("apiVersion")]
        public string ApiVersion { get; set; } = "security.example.com/v1";

        [JsonPropertyName("kind")]
        public string Kind { get; set; } = "Registry";

        [JsonPropertyName("metadata")]
        public V1ObjectMeta Metadata { get; set; } = new();

        [JsonPropertyName("spec")]
        public RegistryResourceSpec Spec { get; set; } = new();

        public Registry ToRegistry()
        {
            return new Registry
            {
                Name = Metadata.Name
            };
        }

        public static RegistryResource FromRegistry(Registry registry)
        {
            return new RegistryResource
            {
                Metadata = new V1ObjectMeta { Name = registry.Name },
                Spec = new RegistryResourceSpec { Value = registry.Name }
            };
        }
    }

    public class RegistryResourceSpec
    {
        [JsonPropertyName("value")]
        [JsonRequired]
        public string Value { get; set; } = string.Empty;
    }

    public class RegistryResourceList
    {
        [JsonPropertyName("items")]
        public List<RegistryResource> Items { get; set; } = new();
    }
}
