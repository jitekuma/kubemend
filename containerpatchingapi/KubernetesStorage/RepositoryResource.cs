using clustercontainerpatchingapi.Models;
using k8s.Models;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Serialization;

namespace clustercontainerpatchingapi.KubernetesStorage
{
    public class RepositoryResource
    {
        [JsonPropertyName("apiVersion")]
        public string ApiVersion { get; set; } = "security.example.com/v1";

        [JsonPropertyName("kind")]
        public string Kind { get; set; } = "Repository";

        [JsonPropertyName("metadata")]
        public V1ObjectMeta Metadata { get; set; } = new();

        [JsonPropertyName("spec")]
        public RepositoryResourceSpec Spec { get; set; } = new();

        public Repository ToRepository()
        {
            return new Repository { Name = Spec.Name };
        }

        public static RepositoryResource FromRepository(
            RegistryResource registry,
            Repository repository)
        {
            return new RepositoryResource
            {
                Metadata = new V1ObjectMeta
                {
                    Name = GetResourceName(registry.Metadata.Name, repository.Name),
                    OwnerReferences = new List<V1OwnerReference> 
                    { 
                        new V1OwnerReference 
                        {
                            Kind = registry.Kind,
                            ApiVersion = registry.ApiVersion,
                            Name = registry.Metadata.Name,
                            Uid = registry.Metadata.Uid
                        }
                    }
                },
                Spec = new RepositoryResourceSpec { Name = repository.Name }
            };
        }

        public static string GetResourceName(
            string registryName,
            string repositoryName)
        {
            var identity = $"{registryName}/{repositoryName}";
            var hash = SHA256.HashData(Encoding.UTF8.GetBytes(identity));

            return $"repo-{Convert.ToHexString(hash).ToLowerInvariant()[..32]}";
        }
    }

    public class RepositoryResourceList
    {
        [JsonPropertyName("items")]
        public List<RepositoryResource> Items { get; set; } = new();
    }

    public class RepositoryResourceSpec
    {
        [JsonPropertyName("name")]
        [JsonRequired]
        public string Name { get; set; } = string.Empty;
    }
}
