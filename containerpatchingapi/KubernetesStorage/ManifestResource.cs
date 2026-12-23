using clustercontainerpatchingapi.Models;
using k8s.Models;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Serialization;

namespace clustercontainerpatchingapi.KubernetesStorage
{
    public class ManifestResource
    {
        [JsonPropertyName("apiVersion")]
        public string ApiVersion { get; set; } = "security.example.com/v1";

        [JsonPropertyName("kind")]
        public string Kind { get; set; } = "Manifest";

        [JsonPropertyName("metadata")]
        public V1ObjectMeta Metadata { get; set; } = new();

        [JsonPropertyName("spec")]
        public ManifestResourceSpec Spec { get; set; } = new();

        public Manifest ToManifest()
        {
            return new Manifest { Name = Spec.Value };
        }

        public static ManifestResource FromManifest(
            string registryName,
            string repositoryName,
            Manifest manifest)
        {
            return new ManifestResource
            {
                Metadata = new V1ObjectMeta
                {
                    Name = GetResourceName(registryName, repositoryName, manifest.Name)
                },
                Spec = new ManifestResourceSpec { Value = manifest.Name }
            };
        }

        public static string GetResourceName(
            string registryName,
            string repositoryName,
            string manifestName)
        {
            var identity = $"{registryName}/{repositoryName}/{manifestName}";
            var hash = SHA256.HashData(Encoding.UTF8.GetBytes(identity));

            return $"manifest-{Convert.ToHexString(hash).ToLowerInvariant()[..32]}";
        }
    }

    public class ManifestResourceSpec
    {
        [JsonPropertyName("value")]
        [JsonRequired]
        public string Value { get; set; } = string.Empty;
    }
}
