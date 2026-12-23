using clustercontainerpatchingapi.Models;

namespace clustercontainerpatchingapi.Storage
{
    public interface IStorage
    {
        // registry
        public IList<Registry> GetRegistries();
        public Registry GetRegistry(string name);
        public bool TryUpdateRegistry(Registry registry);
        public bool TryDeleteRegistry(string name);

        public Registry CreateRegistry(Registry registry);

        // repository
        public IList<Repository> GetRepositories(string registryName);
        public Repository GetRepository(string registryName, string name);
        public bool TryUpdateRepository(string registryName, Repository repository);

        public Repository CreateRepository(string registryName, Repository repository);

        public bool TryDeleteRepository(string registryName, string name);

        // manifest
        public IList<Manifest> GetManifests(string registryName, string repositoryName);
        public Manifest GetManifest(string registryName, string repositoryName, string name);
        public bool TryUpdateManifest(string registryName, string repositoryName, Manifest manifest);
        public bool TryDeleteManifest(string registryName, string repositoryName, string name);

        public Manifest CreateManifest(string registryName, string repositoryName, Manifest manifest);

        // tag
        public IList<Tag> GetTags(string registryName, string repositoryName);
        public Tag GetTag(string registryName, string repositoryName, string name);
        public bool TryUpdateTag(string registryName, string repositoryName, Tag tag);
        public bool TryDeleteTag(string registryName, string repositoryName, string name);

        public Tag CreateTag(string registryName, string repositoryName, Tag tag);
    }
}
