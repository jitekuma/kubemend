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
            return new Repository { Name = Spec.Value };
        }

        public static RepositoryResource FromRepository(
            string registryName,
            Repository repository)
        {
            return new RepositoryResource
            {
                Metadata = new V1ObjectMeta
                {
                    Name = GetResourceName(registryName, repository.Name)
                },
                Spec = new RepositoryResourceSpec { Value = repository.Name }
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

    public class RepositoryResourceSpec
    {
        [JsonPropertyName("value")]
        [JsonRequired]
        public string Value { get; set; } = string.Empty;
    }
}
