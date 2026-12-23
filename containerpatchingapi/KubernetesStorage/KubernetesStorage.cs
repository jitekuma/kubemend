using k8s;
using k8s.Models;
using clustercontainerpatchingapi.Models;
using clustercontainerpatchingapi.Storage;

namespace clustercontainerpatchingapi.KubernetesStorage
{
    public class KubernetesStorage : IStorage
    {
        private readonly IKubernetes client;

        public KubernetesStorage(IKubernetes client)
        {
            this.client = client;
        }

        public IList<Registry> GetRegistries()
        {
            var registryList = client.CustomObjects.ListClusterCustomObject<RegistryResourceList>(
                "security.example.com",
                "v1",
                "registries");

            return registryList.Items
                .Select(registryResource => registryResource.ToRegistry())
                .ToList();
        }
        c
        public Registry GetRegistry(string name) => null!;
        public bool TryUpdateRegistry(Registry registry) => false;
        public bool TryDeleteRegistry(string name) => false;

        public IList<Repository> GetRepositories(string registryName) => new List<Repository>();
        public Repository GetRepository(string registryName, string name) => null!;
        public bool TryUpdateRepository(string registryName, Repository repository) => false;
        public bool TryDeleteRepository(string registryName, string name) => false;

        public IList<Manifest> GetManifests(string registryName, string repositoryName) => new List<Manifest>();
        public Manifest GetManifest(string registryName, string repositoryName, string name) => null!;
        public bool TryUpdateManifest(string registryName, string repositoryName, Manifest manifest) => false;
        public bool TryDeleteManifest(string registryName, string repositoryName, string name) => false;

        public IList<Tag> GetTags(string registryName, string repositoryName) => new List<Tag>();
        public Tag GetTag(string registryName, string repositoryName, string name) => null!;
        public bool TryUpdateTag(string registryName, string repositoryName, Tag tag) => false;
        public bool TryDeleteTag(string registryName, string repositoryName, string name) => false;
    }
}
