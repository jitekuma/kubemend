using clustercontainerpatchingapi.Models;
using clustercontainerpatchingapi.Storage;
using k8s;
using System.Reflection.Metadata;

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
        public Registry GetRegistry(string name)
        {
            return client.CustomObjects.GetClusterCustomObject<RegistryResource>(
                "security.example.com",
                "v1",
                "registries",
                name).ToRegistry();
        }
        public bool TryUpdateRegistry(Registry registry) => false;
        public bool TryDeleteRegistry(string name) => false;

        public Registry CreateRegistry(Registry registry)
        {
            var registrresource = RegistryResource.FromRegistry(registry);
            return client.CustomObjects.CreateClusterCustomObject<RegistryResource>(registrresource,
                "security.example.com",
                "v1",
                "registries").ToRegistry();
        }

        public IList<Repository> GetRepositories(string registryName)
        {
            var repositoryList = client.CustomObjects.ListClusterCustomObject<RepositoryResourceList>(
                "security.example.com",
                "v1",
                "repositories");

            return repositoryList.Items
                .Where(resource => resource.Metadata.Name ==
                    RepositoryResource.GetResourceName(registryName, resource.ToRepository().Name))
                .Select(resource => resource.ToRepository())
                .ToList();
        }
        public Repository GetRepository(string registryName, string name)
        {
            string reporesourcename = RepositoryResource.GetResourceName(registryName, name);
            return client.CustomObjects.GetClusterCustomObject<RepositoryResource>(
                "security.example.com",
                "v1",
                "repositories",
                reporesourcename).ToRepository();
        }
        public bool TryUpdateRepository(string registryName, Repository repository) => false;
        public bool TryDeleteRepository(string registryName, string name) => false;

        public Repository CreateRepository(string registryName, Repository repository)
        {
            var registry = client.CustomObjects.GetClusterCustomObject<RegistryResource>(
                "security.example.com",
                "v1",
                "registries",
                registryName);

            var repositoryresource = RepositoryResource.FromRepository(registry, repository);
            return client.CustomObjects.CreateClusterCustomObject<RepositoryResource>(repositoryresource,
                "security.example.com",
                "v1",
                "repositories").ToRepository();
        }

        public IList<Manifest> GetManifests(string registryName, string repositoryName)
        {
            var manifestList = client.CustomObjects.ListClusterCustomObject<ManifestResourceList>(
                "security.example.com",
                "v1",
                "manifests");

            return manifestList.Items
                .Where(resource => resource.Metadata.Name ==
                    ManifestResource.GetResourceName(registryName, repositoryName, resource.ToManifest().Digest))
                .Select(resource => resource.ToManifest())
                .ToList();
        }
        public Manifest GetManifest(string registryName, string repositoryName, string digest)
        {
            string manifestname = ManifestResource.GetResourceName(registryName, repositoryName, digest);
            return client.CustomObjects.GetClusterCustomObject<ManifestResource>(
                "security.example.com",
                "v1",
                "manifest",
                manifestname).ToManifest();
        }

        public Manifest CreateManifest(string registryName, string repositoryName, Manifest manifest)
        {
            string reponame = RepositoryResource.GetResourceName(registryName, repositoryName);
            var repositoryresource = client.CustomObjects.GetClusterCustomObject<RepositoryResource>(
                "security.example.com",
                "v1",
                "repositories",
                reponame);

            var manifestresource = ManifestResource.FromManifest(registryName, repositoryresource, manifest);
            return client.CustomObjects.CreateClusterCustomObject<ManifestResource>(manifestresource,
                "security.example.com",
                "v1",
                "manifests").ToManifest();
        }


        public bool TryUpdateManifest(string registryName, string repositoryName, Manifest manifest) => false;
        public bool TryDeleteManifest(string registryName, string repositoryName, string name) => false;

        public IList<Tag> GetTags(string registryName, string repositoryName)
        {
            var repositoryResourceName =
                RepositoryResource.GetResourceName(registryName, repositoryName);
            var tagList = client.CustomObjects.ListClusterCustomObject<TagResourceList>(
                "security.example.com",
                "v1",
                "tags");

            return tagList.Items
                .Where(resource => resource.Metadata.OwnerReferences?.Any(owner =>
                    owner.Name == repositoryResourceName) == true)
                .Select(resource => resource.ToTag())
                .ToList();
        }
        public Tag GetTag(string registryName, string repositoryName, string name)
        {
            string tagname = ManifestResource.GetResourceName(registryName, repositoryName, name);
            return client.CustomObjects.GetClusterCustomObject<TagResource>(
                "security.example.com",
                "v1",
                "manifest",
                tagname).ToTag();
        }

        public Tag CreateTag(string registryName, string repositoryName, Tag tag)
        {
            string reponame = RepositoryResource.GetResourceName(registryName, repositoryName);
            var repositoryresource = client.CustomObjects.GetClusterCustomObject<RepositoryResource>(
                "security.example.com",
                "v1",
                "repositories",
                reponame);

            var tagresource = TagResource.FromTag(registryName, repositoryresource, tag);
            return client.CustomObjects.CreateClusterCustomObject<TagResource>(tagresource,
                "security.example.com",
                "v1",
                "tags").ToTag();
        }

        public bool TryUpdateTag(string registryName, string repositoryName, Tag tag) => false;
        public bool TryDeleteTag(string registryName, string repositoryName, string name) => false;
    }
}
