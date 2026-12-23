using Microsoft.AspNetCore.Mvc;

namespace clustercontainerpatchingapi.Controllers
{

    [ApiController]
    [Route("apis/patching.example.com/v1")]
    public class DiscoveryController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new
            {
                apiVersion = "v1",
                kind = "APIResourceList",
                groupVersion = "patching.example.com/v1",
                resources = new[]
                {
                    new
                    {
                        name = "registries",
                        singularName = "registry",
                        namespaced = false,
                        kind = "Registry",
                        verbs = new[]
                        {
                            "get",
                            "list",
                            "create"
                        },
                        shortNames = new[] { "reg" }
                    },
                    new
                    {
                        name = "registries/repositories",
                        singularName = "repository",
                        namespaced = false,
                        kind = "Repository",
                        verbs = new[]
                        {
                            "get",
                            "list",
                            "create"
                        },
                        shortNames = new[] { "repo" }
                    },
                    new
                    {
                        name = "registries/repositories/manifests",
                        singularName = "manifest",
                        namespaced = false,
                        kind = "Manifest",
                        verbs = new[]
                        {
                            "get",
                            "list",
                            "create"
                        },
                        shortNames = new[] { "manifest" }
                    },
                    new
                    {
                        name = "registries/repositories/tags",
                        singularName = "tag",
                        namespaced = false,
                        kind = "Tag",
                        verbs = new[]
                        {
                            "get",
                            "list",
                            "create"
                        },
                        shortNames = new[] { "tag" }
                    }
                }
            });
        }
    }
}