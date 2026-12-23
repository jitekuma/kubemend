using clustercontainerpatchingapi.Models;
using k8s.Models;
using Microsoft.Win32;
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
            return new Manifest { Digest = Spec.Digest };
        }

        public static ManifestResource FromManifest(
            string registryName,
            RepositoryResource repository,
            Manifest manifest)
        {
            return new ManifestResource
            {
                Metadata = new V1ObjectMeta
                {
                    OwnerReferences = new List<V1OwnerReference>() 
                    {
                        new V1OwnerReference() 
                        { 
                            Kind = repository.Kind,
                            ApiVersion = repository.ApiVersion,
                            Name = repository.Metadata.Name,
                            Uid = repository.Metadata.Uid 
                        }
                    },
                    Name = GetResourceName(registryName, repository.Spec.Name, manifest.Digest)
                },
                Spec = new ManifestResourceSpec { Digest = manifest.Digest }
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

    public class ManifestResourceList
    {
        [JsonPropertyName("items")]
        public List<ManifestResource> Items { get; set; } = new();
    }

    public class ManifestResourceSpec
    {
        [JsonPropertyName("digest")]
        [JsonRequired]
        public string Digest { get; set; } = string.Empty;
    }
}
