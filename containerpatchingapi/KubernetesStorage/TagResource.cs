using clustercontainerpatchingapi.Models;
using k8s.Models;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Serialization;

namespace clustercontainerpatchingapi.KubernetesStorage
{
    public class TagResource
    {
        [JsonPropertyName("apiVersion")]
        public string ApiVersion { get; set; } = "security.example.com/v1";

        [JsonPropertyName("kind")]
        public string Kind { get; set; } = "Tag";

        [JsonPropertyName("metadata")]
        public V1ObjectMeta Metadata { get; set; } = new();

        [JsonPropertyName("spec")]
        public TagResourceSpec Spec { get; set; } = new();

        public Tag ToTag()
        {
            return new Tag { Name = Spec.Value };
        }

        public static TagResource FromTag(
            RepositoryResource repositoryResource,
            Tag tag)
        {
            return new TagResource
            {
                Metadata = new V1ObjectMeta
                {
                    Name = GetResourceName(repositoryResource.Metadata.Name, tag.Name),
                    OwnerReferences = new List<V1OwnerReference>
                    {
                        new()
                        {
                            ApiVersion = repositoryResource.ApiVersion,
                            Kind = repositoryResource.Kind,
                            Name = repositoryResource.Metadata.Name,
                            Uid = repositoryResource.Metadata.Uid
                        }
                    }
                },
                Spec = new TagResourceSpec { Value = tag.Name }
            };
        }

        public static string GetResourceName(string repositoryName, string tagName)
        {
            var identity = $"{repositoryName}/{tagName}";
            var hash = SHA256.HashData(Encoding.UTF8.GetBytes(identity));

            return $"tag-{Convert.ToHexString(hash).ToLowerInvariant()[..32]}";
        }
    }

    public class TagResourceSpec
    {
        [JsonPropertyName("value")]
        [JsonRequired]
        public string Value { get; set; } = string.Empty;
    }
}
