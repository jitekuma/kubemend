using clustercontainerpatchingapi.Models;
using clustercontainerpatchingapi.Storage;
using Microsoft.AspNetCore.Mvc;

namespace clustercontainerpatchingapi.Controllers
{
    [ApiController]
    [Route("apis/patching.example.com/v1/registries/{registryName}/repositories/{repositoryName}/[controller]")]
    public class ManifestsController : ControllerBase
    {
        IStorage storage;
        public ManifestsController(IStorage storage) 
        {
            this.storage = storage;
        }

        [HttpGet]
        public ActionResult<List<Manifest>> List(string registryName, string repositoryName)
        {
            return Ok(storage.GetManifests(registryName, repositoryName));
        }

        [HttpGet("{digest}")]
        public ActionResult<Manifest> Get(string registryName, string repositoryName, string digest)
        {
            return Ok(storage.GetManifest(registryName, registryName, digest));
        }


        [HttpPut("{digest}")]
        public ActionResult<Manifest> Put(string registryName, string repositoryName, string digest)
        {
            Manifest manifest = new Manifest() { Digest = digest };
            return Ok(storage.CreateManifest(registryName, repositoryName, manifest));
        }
    }
}
